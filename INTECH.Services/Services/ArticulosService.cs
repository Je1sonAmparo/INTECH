using Aplicada1.Core;
using Microsoft.EntityFrameworkCore;
using INTECH.Context;
using INTECH.Models;
using System.Linq.Expressions;

namespace INTECH.Services;

public class ArticulosService(
    IDbContextFactory<Contexto> contextFactory
    ) : IServiceResult<Articulos, int>
{

    public async Task<Result> Guardar(Articulos articulo)
    {
        if (!await Existe(articulo.ArticuloId))
        {
            var inserto = await Insertar(articulo);
            return Result.Success(inserto);
        }
        else
        {
            var modifico = await Modificar(articulo);
            return Result.Success(modifico);
        }
    }

    private async Task<bool> Existe(int articuloId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Articulos
            .AnyAsync(a => a.ArticuloId == articuloId);
    }

    public async Task<bool> ExisteNombre(string nombre, int articuloId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Articulos
            .AnyAsync(a => a.Nombre == nombre && a.ArticuloId != articuloId && !a.IsDeleted);
    }

    public async Task<bool> ExisteEntrada(int articuloId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.EntradasDetalle
            .AnyAsync(d => d.ArticuloId == articuloId && !d.Entrada.IsDeleted);
    }

    public async Task<bool> ExisteCotizacion(int articuloId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.CotizacionesDetalle
            .AnyAsync(d => d.ArticuloId == articuloId && !d.Cotizacion.IsDeleted);
    }

    private async Task<bool> Insertar(Articulos articulo)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        contexto.Articulos.Add(articulo);
        return await contexto.SaveChangesAsync() > 0;
    }

    private async Task<bool> Modificar(Articulos articulo)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        contexto.Update(articulo);
        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<Result<Articulos?>> Buscar(int articuloId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Articulos
            .FirstOrDefaultAsync(a => a.ArticuloId == articuloId && !a.IsDeleted);
    }

    public async Task<Result<List<Articulos>>> GetList(Expression<Func<Articulos, bool>> criterio)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Articulos
            .Include(a => a.CategoriaArticulo)
            .Where(a => !a.IsDeleted)
            .Where(criterio)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Result> Eliminar(int articuloId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var tieneEntradas = await contexto.EntradasDetalle
            .AnyAsync(d => d.ArticuloId == articuloId && !d.Entrada.IsDeleted);
        if (tieneEntradas)
        {
            return Result.Success(false);
        }

        var eliminado = await contexto.Articulos
            .Where(a => a.ArticuloId == articuloId && !a.IsDeleted)
            .ExecuteUpdateAsync(a => a.SetProperty(articulo => articulo.IsDeleted, true)) > 0;
        return Result.Success(eliminado);
    }
}
