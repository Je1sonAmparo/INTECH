using Aplicada1.Core;
using Microsoft.EntityFrameworkCore;
using INTECH.Context;
using INTECH.Models;
using System.Linq.Expressions;

namespace INTECH.Services;

public class EntradasService(
    IDbContextFactory<Contexto> contextFactory
    ) : IServiceResult<Entradas, int>
{
    public async Task<Result> Guardar(Entradas entrada)
    {
        if (!await Existe(entrada.EntradaId))
        {
            var inserto = await Insertar(entrada);
            return Result.Success(inserto);
        }

        var modifico = await Modificar(entrada);
        return Result.Success(modifico);
    }

    private async Task<bool> Existe(int entradaId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Entradas
            .AnyAsync(e => e.EntradaId == entradaId);
    }

    private async Task<bool> Insertar(Entradas entrada)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();

        if (entrada.EntradasDetalle.Any(detalle => detalle.Cantidad <= 0))
        {
            return false;
        }

        contexto.Entradas.Add(entrada);

        await AfectarArticulos(
            contexto,
            entrada.EntradasDetalle.ToArray(),
            TipoOperacion.Suma);

        return await contexto.SaveChangesAsync() > 0;
    }

    private async Task AfectarArticulos(
        Contexto contexto,
        EntradasDetalle[] detalles,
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

    private async Task<bool> Modificar(Entradas entrada)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();

        if (entrada.EntradasDetalle.Any(detalle => detalle.Cantidad <= 0))
        {
            return false;
        }

        var entradaExistente = await contexto.Entradas
            .Include(e => e.EntradasDetalle)
            .SingleOrDefaultAsync(e => e.EntradaId == entrada.EntradaId);
        if (entradaExistente == null)
        {
            return false;
        }

        await AfectarArticulos(
            contexto,
            entradaExistente.EntradasDetalle.ToArray(),
            TipoOperacion.Resta);
        await AfectarArticulos(
            contexto,
            entrada.EntradasDetalle.ToArray(),
            TipoOperacion.Suma);

        entradaExistente.ProveedorId = entrada.ProveedorId;
        entradaExistente.Fecha = entrada.Fecha;
        entradaExistente.Concepto = entrada.Concepto;
        entradaExistente.Total = entrada.Total;

        contexto.RemoveRange(entradaExistente.EntradasDetalle);
        foreach (var detalle in entrada.EntradasDetalle)
        {
            entradaExistente.EntradasDetalle.Add(new EntradasDetalle
            {
                EntradaId = entradaExistente.EntradaId,
                ArticuloId = detalle.ArticuloId,
                Cantidad = detalle.Cantidad,
                Costo = detalle.Costo
            });
        }

        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<Result<Entradas?>> Buscar(int entradaId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Entradas
            .Include(e => e.EntradasDetalle)
                .ThenInclude(detalle => detalle.Articulo)
            .FirstOrDefaultAsync(e => e.EntradaId == entradaId && !e.IsDeleted);
    }

    public async Task<Result<List<Entradas>>> GetList(Expression<Func<Entradas, bool>> criterio)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Entradas
            .Include(e => e.Proveedor)
            .Include(e => e.EntradasDetalle)
                .ThenInclude(detalle => detalle.Articulo)
            .Where(e => !e.IsDeleted)
            .Where(criterio)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Result> Eliminar(int entradaId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();

        var entrada = await contexto.Entradas
            .Include(e => e.EntradasDetalle)
            .FirstOrDefaultAsync(e => e.EntradaId == entradaId && !e.IsDeleted);
        if (entrada == null)
        {
            return Result.Success(false);
        }

        await AfectarArticulos(
            contexto,
            entrada.EntradasDetalle.ToArray(),
            TipoOperacion.Resta);
        entrada.IsDeleted = true;
        var eliminado = await contexto.SaveChangesAsync() > 0;
        return Result.Success(eliminado);
    }

    private enum TipoOperacion
    {
        Suma,
        Resta
    }
}
