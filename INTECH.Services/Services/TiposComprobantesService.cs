using Aplicada1.Core;
using Microsoft.EntityFrameworkCore;
using INTECH.Context;
using INTECH.Models;
using System.Linq.Expressions;

namespace INTECH.Services;

public class TiposComprobantesService(
    IDbContextFactory<Contexto> contextFactory
    ) : IServiceResult<TiposComprobantes, int>
{

    public async Task<Result> Guardar(TiposComprobantes tipoComprobante)
    {
        if (!await Existe(tipoComprobante.TipoComprobanteId))
        {
            var inserto = await Insertar(tipoComprobante);
            return Result.Success(inserto);
        }
        else
        {
            var modifico = await Modificar(tipoComprobante);
            return Result.Success(modifico);
        }
    }

    private async Task<bool> Existe(int tipoComprobanteId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.TiposComprobantes
            .AnyAsync(p => p.TipoComprobanteId == tipoComprobanteId);
    }

    private async Task<bool> Insertar(TiposComprobantes tipoComprobante)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        contexto.TiposComprobantes.Add(tipoComprobante);
        return await contexto.SaveChangesAsync() > 0;
    }

    private async Task<bool> Modificar(TiposComprobantes tipoComprobante)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        contexto.Update(tipoComprobante);
        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<Result<TiposComprobantes?>> Buscar(int tipoComprobanteId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.TiposComprobantes
            .FirstOrDefaultAsync(p => p.TipoComprobanteId == tipoComprobanteId);
    }

    public async Task<Result<List<TiposComprobantes>>> GetList(Expression<Func<TiposComprobantes, bool>> criterio)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.TiposComprobantes
            .Where(criterio)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Result> Eliminar(int tipoComprobanteId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var tieneCobros = await contexto.Cobros
            .AnyAsync(c => c.TipoComprobanteId == tipoComprobanteId);
        if (tieneCobros)
        {
            return Result.Success(false);
        }

        var eliminado = await contexto.TiposComprobantes
            .Where(p => p.TipoComprobanteId == tipoComprobanteId)
            .ExecuteDeleteAsync() > 0;
        return Result.Success(eliminado);
    }
}
