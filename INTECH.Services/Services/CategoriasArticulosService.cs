using Aplicada1.Core;
using Microsoft.EntityFrameworkCore;
using INTECH.Context;
using INTECH.Models;
using System.Linq.Expressions;

namespace INTECH.Services;

public class CategoriasArticulosService(
    IDbContextFactory<Contexto> contextFactory
    ) : IServiceResult<CategoriasArticulos, int>
{

    public async Task<Result> Guardar(CategoriasArticulos categoriaArticulo)
    {
        if (!await Existe(categoriaArticulo.CategoriaArticuloId))
        {
            var inserto = await Insertar(categoriaArticulo);
            return Result.Success(inserto);
        }
        else
        {
            var modifico = await Modificar(categoriaArticulo);
            return Result.Success(modifico);
        }
    }

    private async Task<bool> Existe(int categoriaArticuloId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.CategoriasArticulos
            .AnyAsync(c => c.CategoriaArticuloId == categoriaArticuloId);
    }

    private async Task<bool> Insertar(CategoriasArticulos categoriaArticulo)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        contexto.CategoriasArticulos.Add(categoriaArticulo);
        return await contexto.SaveChangesAsync() > 0;
    }

    private async Task<bool> Modificar(CategoriasArticulos categoriaArticulo)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        contexto.Update(categoriaArticulo);
        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<Result<CategoriasArticulos?>> Buscar(int categoriaArticuloId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.CategoriasArticulos
            .FirstOrDefaultAsync(c => c.CategoriaArticuloId == categoriaArticuloId);
    }

    public async Task<Result<List<CategoriasArticulos>>> GetList(Expression<Func<CategoriasArticulos, bool>> criterio)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.CategoriasArticulos
            .Where(criterio)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Result> Eliminar(int categoriaArticuloId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var tieneArticulos = await contexto.Articulos
            .AnyAsync(a => a.CategoriaArticuloId == categoriaArticuloId && !a.IsDeleted);
        if (tieneArticulos)
        {
            return Result.Success(false);
        }

        var eliminado = await contexto.CategoriasArticulos
            .Where(c => c.CategoriaArticuloId == categoriaArticuloId)
            .ExecuteDeleteAsync() > 0;
        return Result.Success(eliminado);
    }
}
