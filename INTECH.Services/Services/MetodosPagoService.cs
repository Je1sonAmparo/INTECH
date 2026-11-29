using Aplicada1.Core;
using Microsoft.EntityFrameworkCore;
using INTECH.Context;
using INTECH.Models;
using System.Linq.Expressions;

namespace INTECH.Services;

public class MetodosPagoService(
    IDbContextFactory<Contexto> contextFactory
    ) : IServiceResult<MetodosPago, int>
{

    public async Task<Result> Guardar(MetodosPago metodoPago)
    {
        if (!await Existe(metodoPago.MetodoPagoId))
        {
            var inserto = await Insertar(metodoPago);
            return Result.Success(inserto);
        }
        else
        {
            var modifico = await Modificar(metodoPago);
            return Result.Success(modifico);
        }
    }

    private async Task<bool> Existe(int metodoPagoId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.MetodosPago
            .AnyAsync(p => p.MetodoPagoId == metodoPagoId);
    }

    private async Task<bool> Insertar(MetodosPago metodoPago)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        contexto.MetodosPago.Add(metodoPago);
        return await contexto.SaveChangesAsync() > 0;
    }

    private async Task<bool> Modificar(MetodosPago metodoPago)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        contexto.Update(metodoPago);
        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<Result<MetodosPago?>> Buscar(int metodoPagoId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.MetodosPago
            .FirstOrDefaultAsync(p => p.MetodoPagoId == metodoPagoId);
    }

    public async Task<Result<List<MetodosPago>>> GetList(Expression<Func<MetodosPago, bool>> criterio)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.MetodosPago
            .Where(criterio)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Result> Eliminar(int metodoPagoId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var tieneCobrosDetalle = await contexto.CobrosDetalle
            .AnyAsync(d => d.MetodoPagoId == metodoPagoId);
        if (tieneCobrosDetalle)
        {
            return Result.Success(false);
        }

        var eliminado = await contexto.MetodosPago
            .Where(p => p.MetodoPagoId == metodoPagoId)
            .ExecuteDeleteAsync() > 0;
        return Result.Success(eliminado);
    }
}
