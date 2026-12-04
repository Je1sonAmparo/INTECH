using Aplicada1.Core;
using Microsoft.EntityFrameworkCore;
using INTECH.Context;
using INTECH.Models;
using System.Linq.Expressions;

namespace INTECH.Services;

public class AgendasService(
    IDbContextFactory<Contexto> contextFactory
    ) : IServiceResult<Agendas, int>
{

    public async Task<Result> Guardar(Agendas agenda)
    {
        if (!await Existe(agenda.AgendaId))
        {
            var inserto = await Insertar(agenda);
            return Result.Success(inserto);
        }
        else
        {
            var modifico = await Modificar(agenda);
            return Result.Success(modifico);
        }
    }

    private async Task<bool> Existe(int agendaId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Agendas
            .AnyAsync(a => a.AgendaId == agendaId);
    }

    private async Task<bool> EsAgendaValida(Contexto contexto, Agendas agenda)
    {
        var esLevantamiento = agenda.SolicitudId != null;
        var esTrabajo = agenda.OrdenTrabajoId != null;
        if (esLevantamiento == esTrabajo)
        {
            return false;
        }

        if (!agenda.AgendasTecnicos.Any())
        {
            return false;
        }

        if (agenda.Fecha.DayOfWeek == DayOfWeek.Sunday)
        {
            return false;
        }

        if (agenda.HoraInicio < new TimeOnly(8, 0) || agenda.HoraFin > new TimeOnly(18, 0) || agenda.HoraFin <= agenda.HoraInicio)
        {
            return false;
        }

        if (esLevantamiento)
        {
            var solicitud = await contexto.Solicitudes
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.SolicitudId == agenda.SolicitudId && !s.IsDeleted);
            if (solicitud == null || solicitud.EstadoSolicitudId == 9 || solicitud.EstadoSolicitudId == 10)
            {
                return false;
            }

            if (agenda.AgendaId == 0 && solicitud.EstadoSolicitudId != 1 && solicitud.EstadoSolicitudId != 2 && solicitud.EstadoSolicitudId != 11)
            {
                return false;
            }
        }
        else
        {
            var orden = await contexto.OrdenesTrabajo
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.OrdenTrabajoId == agenda.OrdenTrabajoId && !o.IsDeleted);
            if (orden == null || orden.FechaRealizacion != null)
            {
                return false;
            }
        }

        if (agenda.Cancelada)
        {
            return true;
        }

        var tecnicosIds = agenda.AgendasTecnicos.Select(t => t.TecnicoId).ToList();
        var horarioOcupado = await contexto.Agendas
            .AnyAsync(a => !a.IsDeleted &&
                           !a.Cancelada &&
                           a.AgendaId != agenda.AgendaId &&
                           a.Fecha.Date == agenda.Fecha.Date &&
                           a.AgendasTecnicos.Any(t => tecnicosIds.Contains(t.TecnicoId)) &&
                           agenda.HoraInicio < a.HoraFin &&
                           agenda.HoraFin > a.HoraInicio);
        if (horarioOcupado)
        {
            return false;
        }

        return true;
    }

    private async Task<bool> Insertar(Agendas agenda)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        if (!await EsAgendaValida(contexto, agenda))
        {
            return false;
        }

        contexto.Agendas.Add(agenda);
        return await contexto.SaveChangesAsync() > 0;
    }

    private async Task<bool> Modificar(Agendas agenda)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var agendaExistente = await contexto.Agendas
            .Include(a => a.AgendasTecnicos)
            .SingleOrDefaultAsync(a => a.AgendaId == agenda.AgendaId && !a.IsDeleted);
        if (agendaExistente == null)
        {
            return false;
        }

        if (!await EsAgendaValida(contexto, agenda))
        {
            return false;
        }

        agendaExistente.SolicitudId = agenda.SolicitudId;
        agendaExistente.OrdenTrabajoId = agenda.OrdenTrabajoId;
        agendaExistente.Fecha = agenda.Fecha;
        agendaExistente.HoraInicio = agenda.HoraInicio;
        agendaExistente.HoraFin = agenda.HoraFin;
        agendaExistente.Cancelada = agenda.Cancelada;
        agendaExistente.MotivoCancelacion = agenda.MotivoCancelacion;

        contexto.RemoveRange(agendaExistente.AgendasTecnicos);
        foreach (var tecnico in agenda.AgendasTecnicos)
        {
            agendaExistente.AgendasTecnicos.Add(new AgendasTecnicos
            {
                AgendaId = agendaExistente.AgendaId,
                TecnicoId = tecnico.TecnicoId
            });
        }

        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<Result<Agendas?>> Buscar(int agendaId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Agendas
            .Include(a => a.Solicitud)
                .ThenInclude(s => s.Cliente)
            .Include(a => a.Solicitud)
                .ThenInclude(s => s.EstadoSolicitud)
            .Include(a => a.Solicitud)
                .ThenInclude(s => s.SolicitudesDetalle)
                    .ThenInclude(detalle => detalle.Servicio)
            .Include(a => a.OrdenTrabajo)
                .ThenInclude(o => o.Cotizacion)
                    .ThenInclude(c => c.Solicitud)
                        .ThenInclude(s => s.Cliente)
            .Include(a => a.OrdenTrabajo)
                .ThenInclude(o => o.Cotizacion)
                    .ThenInclude(c => c.Solicitud)
                        .ThenInclude(s => s.EstadoSolicitud)
            .Include(a => a.OrdenTrabajo)
                .ThenInclude(o => o.Cotizacion)
                    .ThenInclude(c => c.Solicitud)
                        .ThenInclude(s => s.SolicitudesDetalle)
                            .ThenInclude(detalle => detalle.Servicio)
            .Include(a => a.AgendasTecnicos)
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.AgendaId == agendaId && !a.IsDeleted);
    }

    public async Task<Result<List<Agendas>>> GetList(Expression<Func<Agendas, bool>> criterio)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Agendas
            .Include(a => a.Solicitud)
                .ThenInclude(s => s.Cliente)
            .Include(a => a.Solicitud)
                .ThenInclude(s => s.EstadoSolicitud)
            .Include(a => a.Solicitud)
                .ThenInclude(s => s.SolicitudesDetalle)
                    .ThenInclude(detalle => detalle.Servicio)
            .Include(a => a.OrdenTrabajo)
                .ThenInclude(o => o.Cotizacion)
                    .ThenInclude(c => c.Solicitud)
                        .ThenInclude(s => s.Cliente)
            .Include(a => a.OrdenTrabajo)
                .ThenInclude(o => o.Cotizacion)
                    .ThenInclude(c => c.Solicitud)
                        .ThenInclude(s => s.EstadoSolicitud)
            .Include(a => a.OrdenTrabajo)
                .ThenInclude(o => o.Cotizacion)
                    .ThenInclude(c => c.Solicitud)
                        .ThenInclude(s => s.SolicitudesDetalle)
                            .ThenInclude(detalle => detalle.Servicio)
            .Include(a => a.AgendasTecnicos)
            .Where(a => !a.IsDeleted)
            .Where(criterio)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Result> Eliminar(int agendaId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var agenda = await contexto.Agendas
            .Include(a => a.Solicitud)
            .Include(a => a.OrdenTrabajo)
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.AgendaId == agendaId && !a.IsDeleted);
        if (agenda == null)
        {
            return Result.Success(false);
        }

        if (agenda.Solicitud != null && (agenda.Solicitud.EstadoSolicitudId == 3 || agenda.Solicitud.EstadoSolicitudId == 9))
        {
            return Result.Success(false);
        }

        if (agenda.OrdenTrabajo != null && agenda.OrdenTrabajo.FechaRealizacion != null)
        {
            return Result.Success(false);
        }

        var eliminado = await contexto.Agendas
            .Where(a => a.AgendaId == agendaId && !a.IsDeleted)
            .ExecuteUpdateAsync(a => a.SetProperty(agendaItem => agendaItem.IsDeleted, true)) > 0;
        return Result.Success(eliminado);
    }
}
