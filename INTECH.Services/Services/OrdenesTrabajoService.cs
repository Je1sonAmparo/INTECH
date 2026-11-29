using Aplicada1.Core;
using Microsoft.EntityFrameworkCore;
using INTECH.Context;
using INTECH.Models;
using System.Linq.Expressions;

namespace INTECH.Services;

public class OrdenesTrabajoService(
    IDbContextFactory<Contexto> contextFactory
    ) : IServiceResult<OrdenesTrabajo, int>
{

    public async Task<Result> Guardar(OrdenesTrabajo ordenTrabajo)
    {
        if (!await Existe(ordenTrabajo.OrdenTrabajoId))
        {
            var inserto = await Insertar(ordenTrabajo);
            return Result.Success(inserto);
        }
        else
        {
            var modifico = await Modificar(ordenTrabajo);
            return Result.Success(modifico);
        }
    }

    private async Task<bool> Existe(int ordenTrabajoId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.OrdenesTrabajo
            .AnyAsync(o => o.OrdenTrabajoId == ordenTrabajoId);
    }

    public async Task<bool> ExisteCotizacion(int cotizacionId, int ordenTrabajoId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.OrdenesTrabajo
            .AnyAsync(o => !o.IsDeleted && o.CotizacionId == cotizacionId && o.OrdenTrabajoId != ordenTrabajoId);
    }

    private async Task<bool> Insertar(OrdenesTrabajo ordenTrabajo)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        contexto.OrdenesTrabajo.Add(ordenTrabajo);
        return await contexto.SaveChangesAsync() > 0;
    }

    private async Task<bool> Modificar(OrdenesTrabajo ordenTrabajo)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var ordenExistente = await contexto.OrdenesTrabajo
            .Include(o => o.OrdenesTrabajoTecnicos)
            .Include(o => o.OrdenesTrabajoDetalle)
                .ThenInclude(d => d.FotosOrdenesTrabajo)
            .SingleOrDefaultAsync(o => o.OrdenTrabajoId == ordenTrabajo.OrdenTrabajoId && !o.IsDeleted);
        if (ordenExistente == null)
        {
            return false;
        }

        ordenExistente.CotizacionId = ordenTrabajo.CotizacionId;
        ordenExistente.Fecha = ordenTrabajo.Fecha;
        ordenExistente.HoraInicio = ordenTrabajo.HoraInicio;
        ordenExistente.HoraFin = ordenTrabajo.HoraFin;
        ordenExistente.FechaRealizacion = ordenTrabajo.FechaRealizacion;
        ordenExistente.Observaciones = ordenTrabajo.Observaciones;

        contexto.RemoveRange(ordenExistente.OrdenesTrabajoTecnicos);
        foreach (var tecnico in ordenTrabajo.OrdenesTrabajoTecnicos)
        {
            ordenExistente.OrdenesTrabajoTecnicos.Add(new OrdenesTrabajoTecnicos
            {
                OrdenTrabajoId = ordenExistente.OrdenTrabajoId,
                TecnicoId = tecnico.TecnicoId
            });
        }

        foreach (var detalleExistente in ordenExistente.OrdenesTrabajoDetalle)
        {
            contexto.RemoveRange(detalleExistente.FotosOrdenesTrabajo);
        }
        contexto.RemoveRange(ordenExistente.OrdenesTrabajoDetalle);

        foreach (var detalle in ordenTrabajo.OrdenesTrabajoDetalle)
        {
            var nuevoDetalle = new OrdenesTrabajoDetalle
            {
                OrdenTrabajoId = ordenExistente.OrdenTrabajoId,
                ServicioId = detalle.ServicioId
            };

            foreach (var foto in detalle.FotosOrdenesTrabajo)
            {
                nuevoDetalle.FotosOrdenesTrabajo.Add(new FotosOrdenesTrabajo
                {
                    NombreArchivo = foto.NombreArchivo,
                    TipoContenido = foto.TipoContenido,
                    Contenido = foto.Contenido
                });
            }

            ordenExistente.OrdenesTrabajoDetalle.Add(nuevoDetalle);
        }

        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<Result<OrdenesTrabajo?>> Buscar(int ordenTrabajoId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.OrdenesTrabajo
            .Include(o => o.OrdenesTrabajoTecnicos)
            .Include(o => o.OrdenesTrabajoDetalle)
                .ThenInclude(detalle => detalle.Servicio)
            .Include(o => o.OrdenesTrabajoDetalle)
                .ThenInclude(detalle => detalle.FotosOrdenesTrabajo)
            .FirstOrDefaultAsync(o => o.OrdenTrabajoId == ordenTrabajoId && !o.IsDeleted);
    }

    public async Task<Result<List<OrdenesTrabajo>>> GetList(Expression<Func<OrdenesTrabajo, bool>> criterio)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.OrdenesTrabajo
            .Include(o => o.Cotizacion)
                .ThenInclude(c => c.Solicitud)
                    .ThenInclude(s => s.Cliente)
            .Include(o => o.Cotizacion)
                .ThenInclude(c => c.Solicitud)
                    .ThenInclude(s => s.EstadoSolicitud)
            .Include(o => o.Cotizacion)
                .ThenInclude(c => c.Solicitud)
                    .ThenInclude(s => s.SolicitudesDetalle)
                        .ThenInclude(detalle => detalle.Servicio)
            .Include(o => o.Cotizacion)
                .ThenInclude(c => c.Solicitud)
                    .ThenInclude(s => s.Levantamientos)
            .Include(o => o.Cotizacion)
                .ThenInclude(c => c.CotizacionesDetalle)
                    .ThenInclude(detalle => detalle.Articulo)
            .Include(o => o.OrdenesTrabajoTecnicos)
            .Where(o => !o.IsDeleted)
            .Where(criterio)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Result> Eliminar(int ordenTrabajoId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var orden = await contexto.OrdenesTrabajo
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.OrdenTrabajoId == ordenTrabajoId && !o.IsDeleted);
        if (orden == null || orden.FechaRealizacion != null)
        {
            return Result.Success(false);
        }

        var eliminado = await contexto.OrdenesTrabajo
            .Where(o => o.OrdenTrabajoId == ordenTrabajoId && !o.IsDeleted)
            .ExecuteUpdateAsync(o => o.SetProperty(ordenItem => ordenItem.IsDeleted, true)) > 0;
        return Result.Success(eliminado);
    }
}
