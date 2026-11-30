using Aplicada1.Core;
using Microsoft.EntityFrameworkCore;
using INTECH.Context;
using INTECH.Models;
using System.Linq.Expressions;

namespace INTECH.Services;

public class CotizacionesService(
    IDbContextFactory<Contexto> contextFactory
    ) : IServiceResult<Cotizaciones, int>
{
    public async Task<Result> Guardar(Cotizaciones cotizacion)
    {
        if (!await Existe(cotizacion.CotizacionId))
        {
            var inserto = await Insertar(cotizacion);
            return Result.Success(inserto);
        }

        var modifico = await Modificar(cotizacion);
        return Result.Success(modifico);
    }

    private async Task<bool> Existe(int cotizacionId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Cotizaciones
            .AnyAsync(c => c.CotizacionId == cotizacionId);
    }

    public async Task<bool> ExisteSolicitud(int solicitudId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Cotizaciones
            .AnyAsync(c => c.SolicitudId == solicitudId && !c.IsDeleted);
    }

    private async Task<bool> Insertar(Cotizaciones cotizacion)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        contexto.Cotizaciones.Add(cotizacion);

        await AfectarArticulos(
            contexto,
            cotizacion.CotizacionesDetalle.ToArray(),
            TipoOperacion.Resta);

        return await contexto.SaveChangesAsync() > 0;
    }

    private async Task AfectarArticulos(
        Contexto contexto,
        CotizacionesDetalle[] detalles,
        TipoOperacion tipoOperacion)
    {
        foreach (var detalle in detalles)
        {
            var articulo = await contexto.Articulos
                .SingleAsync(articulo => articulo.ArticuloId == detalle.ArticuloId);
            if (tipoOperacion == TipoOperacion.Suma)
                articulo.Existencia += detalle.Cantidad;
            else
                articulo.Existencia -= detalle.Cantidad;
        }
    }

    private async Task<bool> Modificar(Cotizaciones cotizacion)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var cotizacionExistente = await contexto.Cotizaciones
            .Include(c => c.CotizacionesServicios)
            .Include(c => c.CotizacionesDetalle)
            .SingleOrDefaultAsync(c => c.CotizacionId == cotizacion.CotizacionId);
        if (cotizacionExistente == null)
        {
            return false;
        }

        if (cotizacionExistente.MotivoRechazo == "")
        {
            await AfectarArticulos(
                contexto,
                cotizacionExistente.CotizacionesDetalle.ToArray(),
                TipoOperacion.Suma);
        }
        if (cotizacion.MotivoRechazo == "")
        {
            await AfectarArticulos(
                contexto,
                cotizacion.CotizacionesDetalle.ToArray(),
                TipoOperacion.Resta);
        }

        cotizacionExistente.PorcentajeItbis = cotizacion.PorcentajeItbis;
        cotizacionExistente.Total = cotizacion.Total;
        cotizacionExistente.FechaEnvio = cotizacion.FechaEnvio;
        cotizacionExistente.FechaRespuesta = cotizacion.FechaRespuesta;
        cotizacionExistente.MotivoRechazo = cotizacion.MotivoRechazo;

        contexto.RemoveRange(cotizacionExistente.CotizacionesServicios);
        foreach (var servicio in cotizacion.CotizacionesServicios)
        {
            cotizacionExistente.CotizacionesServicios.Add(new CotizacionesServicios
            {
                CotizacionId = cotizacionExistente.CotizacionId,
                ServicioId = servicio.ServicioId,
                Precio = servicio.Precio
            });
        }

        contexto.RemoveRange(cotizacionExistente.CotizacionesDetalle);
        foreach (var detalle in cotizacion.CotizacionesDetalle)
        {
            cotizacionExistente.CotizacionesDetalle.Add(new CotizacionesDetalle
            {
                CotizacionId = cotizacionExistente.CotizacionId,
                ServicioId = detalle.ServicioId,
                ArticuloId = detalle.ArticuloId,
                Cantidad = detalle.Cantidad,
                Precio = detalle.Precio
            });
        }

        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<Result<Cotizaciones?>> Buscar(int cotizacionId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Cotizaciones
            .Include(c => c.CotizacionesServicios)
            .Include(c => c.CotizacionesDetalle)
                .ThenInclude(detalle => detalle.Articulo)
            .FirstOrDefaultAsync(c => c.CotizacionId == cotizacionId && !c.IsDeleted);
    }

    public async Task<Result<List<Cotizaciones>>> GetList(Expression<Func<Cotizaciones, bool>> criterio)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Cotizaciones
            .Include(c => c.Solicitud)
                .ThenInclude(s => s.Cliente)
                    .ThenInclude(cliente => cliente.TelefonosClientes)
            .Include(c => c.Solicitud)
                .ThenInclude(s => s.EstadoSolicitud)
            .Include(c => c.Solicitud)
                .ThenInclude(s => s.SolicitudesDetalle)
                    .ThenInclude(detalle => detalle.Servicio)
            .Include(c => c.Solicitud)
                .ThenInclude(s => s.Levantamientos)
            .Include(c => c.CotizacionesServicios)
                .ThenInclude(servicio => servicio.Servicio)
            .Include(c => c.CotizacionesDetalle)
                .ThenInclude(detalle => detalle.Articulo)
            .Where(c => !c.IsDeleted)
            .Where(criterio)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Result> Eliminar(int cotizacionId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();

        var cotizacion = await contexto.Cotizaciones
            .Include(c => c.Solicitud)
            .Include(c => c.CotizacionesDetalle)
            .FirstOrDefaultAsync(c => c.CotizacionId == cotizacionId && !c.IsDeleted);
        if (cotizacion == null)
        {
            return Result.Success(false);
        }

        var tieneOrden = await contexto.OrdenesTrabajo
            .AnyAsync(o => o.CotizacionId == cotizacion.CotizacionId && !o.IsDeleted);
        var tieneCobro = await contexto.Cobros
            .AnyAsync(c => c.CotizacionId == cotizacion.CotizacionId && !c.IsDeleted);
        if (tieneOrden || tieneCobro || cotizacion.Solicitud.EstadoSolicitudId == 9)
        {
            return Result.Success(false);
        }

        if (cotizacion.MotivoRechazo == "" && cotizacion.Solicitud.EstadoSolicitudId != 10 && !cotizacion.Solicitud.IsDeleted)
        {
            await AfectarArticulos(
                contexto,
                cotizacion.CotizacionesDetalle.ToArray(),
                TipoOperacion.Suma);
        }
        cotizacion.IsDeleted = true;
        cotizacion.Solicitud.EstadoSolicitudId = 3;
        var eliminado = await contexto.SaveChangesAsync() > 0;
        return Result.Success(eliminado);
    }

    public async Task<Result> DevolverArticulos(int solicitudId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var cotizaciones = await ListarCotizacionesConArticulos(contexto, solicitudId);
        foreach (var cotizacion in cotizaciones)
        {
            await AfectarArticulos(
                contexto,
                cotizacion.CotizacionesDetalle.ToArray(),
                TipoOperacion.Suma);
        }

        var devuelto = await contexto.SaveChangesAsync() >= 0;
        return Result.Success(devuelto);
    }

    public async Task<Result> DescontarArticulos(int solicitudId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var cotizaciones = await ListarCotizacionesConArticulos(contexto, solicitudId);
        foreach (var cotizacion in cotizaciones)
        {
            await AfectarArticulos(
                contexto,
                cotizacion.CotizacionesDetalle.ToArray(),
                TipoOperacion.Resta);
        }

        var descontado = await contexto.SaveChangesAsync() >= 0;
        return Result.Success(descontado);
    }

    private async Task<List<Cotizaciones>> ListarCotizacionesConArticulos(Contexto contexto, int solicitudId)
    {
        return await contexto.Cotizaciones
            .Include(c => c.CotizacionesDetalle)
            .Where(c => c.SolicitudId == solicitudId && !c.IsDeleted && c.MotivoRechazo == "")
            .Where(c => !c.OrdenesTrabajo.Any(o => !o.IsDeleted && o.FechaRealizacion != null))
            .ToListAsync();
    }

    private enum TipoOperacion
    {
        Suma,
        Resta
    }
}
