using Aplicada1.Core;
using Microsoft.EntityFrameworkCore;
using INTECH.Context;
using INTECH.Models;
using System.Linq.Expressions;

namespace INTECH.Services;

public class ProveedoresService(
    IDbContextFactory<Contexto> contextFactory
    ) : IServiceResult<Proveedores, int>
{

    public async Task<Result> Guardar(Proveedores proveedor)
    {
        if (!await Existe(proveedor.ProveedorId))
        {
            var inserto = await Insertar(proveedor);
            return Result.Success(inserto);
        }
        else
        {
            var modifico = await Modificar(proveedor);
            return Result.Success(modifico);
        }
    }

    private async Task<bool> Existe(int proveedorId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Proveedores
            .AnyAsync(p => p.ProveedorId == proveedorId);
    }

    public async Task<bool> ExisteRncCedula(string rncCedula, int proveedorId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Proveedores
            .AnyAsync(p => p.RncCedula == rncCedula && p.ProveedorId != proveedorId && !p.IsDeleted);
    }

    public async Task<bool> ExisteEntrada(int proveedorId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Entradas
            .AnyAsync(e => e.ProveedorId == proveedorId && !e.IsDeleted);
    }

    private async Task<bool> Insertar(Proveedores proveedor)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        contexto.Proveedores.Add(proveedor);
        return await contexto.SaveChangesAsync() > 0;
    }

    private async Task<bool> Modificar(Proveedores proveedor)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        contexto.Update(proveedor);
        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<Result<Proveedores?>> Buscar(int proveedorId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Proveedores
            .FirstOrDefaultAsync(p => p.ProveedorId == proveedorId && !p.IsDeleted);
    }

    public async Task<Result<List<Proveedores>>> GetList(Expression<Func<Proveedores, bool>> criterio)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Proveedores
            .Where(p => !p.IsDeleted)
            .Where(criterio)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Result> Eliminar(int proveedorId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var tieneEntradas = await contexto.Entradas
            .AnyAsync(e => e.ProveedorId == proveedorId && !e.IsDeleted);
        if (tieneEntradas)
        {
            return Result.Success(false);
        }

        var eliminado = await contexto.Proveedores
            .Where(p => p.ProveedorId == proveedorId && !p.IsDeleted)
            .ExecuteUpdateAsync(p => p.SetProperty(proveedor => proveedor.IsDeleted, true)) > 0;
        return Result.Success(eliminado);
    }
}
