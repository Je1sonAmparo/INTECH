using Aplicada1.Core;
using Microsoft.EntityFrameworkCore;
using INTECH.Context;
using INTECH.Models;
using System.Linq.Expressions;

namespace INTECH.Services;

public class CobrosService(
    IDbContextFactory<Contexto> contextFactory
    ) : IServiceResult<Cobros, int>
{

    public async Task<Result> Guardar(Cobros cobro)
    {
        if (!await Existe(cobro.CobroId))
        {
            var inserto = await Insertar(cobro);
            return Result.Success(inserto);
        }
        else
        {
            var modifico = await Modificar(cobro);
            return Result.Success(modifico);
        }
    }

    private async Task<bool> Existe(int cobroId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Cobros
            .AnyAsync(c => c.CobroId == cobroId);
    }

    public async Task<bool> ExisteCotizacion(int cotizacionId, int cobroId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Cobros
            .AnyAsync(c => !c.IsDeleted && c.CotizacionId == cotizacionId && c.CobroId != cobroId);
    }

    private async Task<bool> Insertar(Cobros cobro)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        contexto.Cobros.Add(cobro);
        return await contexto.SaveChangesAsync() > 0;
    }

    private async Task<bool> Modificar(Cobros cobro)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var cobroExistente = await contexto.Cobros
            .Include(c => c.CobrosDetalle)
            .SingleOrDefaultAsync(c => c.CobroId == cobro.CobroId && !c.IsDeleted);
        if (cobroExistente == null)
        {
            return false;
        }

        cobroExistente.CotizacionId = cobro.CotizacionId;
        cobroExistente.TipoComprobanteId = cobro.TipoComprobanteId;
        cobroExistente.Monto = cobro.Monto;
        cobroExistente.FechaFinalizacion = cobro.FechaFinalizacion;

        contexto.RemoveRange(cobroExistente.CobrosDetalle);
        foreach (var detalle in cobro.CobrosDetalle)
        {
            cobroExistente.CobrosDetalle.Add(new CobrosDetalle
            {
                CobroId = cobroExistente.CobroId,
                Fecha = detalle.Fecha,
                MetodoPagoId = detalle.MetodoPagoId,
                Monto = detalle.Monto
            });
        }

        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<Result<Cobros?>> Buscar(int cobroId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Cobros
            .Include(c => c.CobrosDetalle)
            .FirstOrDefaultAsync(c => c.CobroId == cobroId && !c.IsDeleted);
    }

    public async Task<Result<List<Cobros>>> GetList(Expression<Func<Cobros, bool>> criterio)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Cobros
            .Include(c => c.Cotizacion)
                .ThenInclude(cotizacion => cotizacion.Solicitud)
                    .ThenInclude(s => s.Cliente)
                        .ThenInclude(cliente => cliente.TelefonosClientes)
            .Include(c => c.Cotizacion)
                .ThenInclude(cotizacion => cotizacion.Solicitud)
                    .ThenInclude(s => s.EstadoSolicitud)
            .Include(c => c.Cotizacion)
                .ThenInclude(cotizacion => cotizacion.Solicitud)
                    .ThenInclude(s => s.SolicitudesDetalle)
                        .ThenInclude(detalle => detalle.Servicio)
            .Include(c => c.Cotizacion)
                .ThenInclude(cotizacion => cotizacion.CotizacionesServicios)
                    .ThenInclude(servicio => servicio.Servicio)
            .Include(c => c.Cotizacion)
                .ThenInclude(cotizacion => cotizacion.CotizacionesDetalle)
                    .ThenInclude(detalle => detalle.Articulo)
            .Include(c => c.TipoComprobante)
            .Include(c => c.CobrosDetalle)
                .ThenInclude(detalle => detalle.MetodoPago)
            .Where(c => !c.IsDeleted)
            .Where(criterio)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Result> Eliminar(int cobroId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var cobro = await contexto.Cobros
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CobroId == cobroId && !c.IsDeleted);
        if (cobro == null || cobro.FechaFinalizacion != null)
        {
            return Result.Success(false);
        }

        var eliminado = await contexto.Cobros
            .Where(c => c.CobroId == cobroId && !c.IsDeleted)
            .ExecuteUpdateAsync(c => c.SetProperty(cobroItem => cobroItem.IsDeleted, true)) > 0;
        return Result.Success(eliminado);
    }
}
