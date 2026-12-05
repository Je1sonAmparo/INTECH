using Aplicada1.Core;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using INTECH.Context;
using INTECH.Data;
using INTECH.Models;
using System.Globalization;
using System.Linq.Expressions;

namespace INTECH.Services;

public class NotificacionesService(
    IDbContextFactory<Contexto> contextFactory,
    IHubContext<NotificacionesHub> hubContext,
    UserManager<ApplicationUser> userManager
    ) : IServiceResult<Notificaciones, int>
{

    public async Task<Result> Guardar(Notificaciones notificacion)
    {
        if (!await Existe(notificacion.NotificacionId))
        {
            var inserto = await Insertar(notificacion);
            return Result.Success(inserto);
        }
        else
        {
            var modifico = await Modificar(notificacion);
            return Result.Success(modifico);
        }
    }

    private async Task<bool> Existe(int notificacionId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Notificaciones
            .AnyAsync(n => n.NotificacionId == notificacionId);
    }

    private async Task<bool> Insertar(Notificaciones notificacion)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        contexto.Notificaciones.Add(notificacion);
        return await contexto.SaveChangesAsync() > 0;
    }

    private async Task<bool> Modificar(Notificaciones notificacion)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        contexto.Update(notificacion);
        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<Result<Notificaciones?>> Buscar(int notificacionId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Notificaciones
            .FirstOrDefaultAsync(n => n.NotificacionId == notificacionId);
    }

    public async Task<Result<List<Notificaciones>>> GetList(Expression<Func<Notificaciones, bool>> criterio)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Notificaciones
            .Where(criterio)
            .OrderByDescending(n => n.Fecha)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Result> Eliminar(int notificacionId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var eliminado = await contexto.Notificaciones
            .Where(n => n.NotificacionId == notificacionId)
            .ExecuteDeleteAsync() > 0;
        return Result.Success(eliminado);
    }

    public async Task<Result> MarcarTodasLeidas(string usuarioId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var marcadas = await contexto.Notificaciones
            .Where(n => n.UsuarioId == usuarioId && !n.Leida)
            .ExecuteUpdateAsync(n => n.SetProperty(x => x.Leida, true)) > 0;
        return Result.Success(marcadas);
    }

    public async Task<Result> EnviarARol(string rol, string mensaje, string url)
    {
        var usuarios = await userManager.GetUsersInRoleAsync(rol);
        var usuariosIds = usuarios
            .Where(u => !u.Inactivo && !u.IsDeleted)
            .Select(u => u.Id)
            .ToList();
        return await EnviarAUsuarios(usuariosIds, mensaje, url);
    }

    public async Task<Result> EnviarAUsuarios(List<string> usuariosIds, string mensaje, string url)
    {
        usuariosIds = usuariosIds.Distinct().ToList();
        if (usuariosIds.Count == 0)
        {
            return Result.Success(false);
        }

        await using var contexto = await contextFactory.CreateDbContextAsync();
        foreach (var usuarioId in usuariosIds)
        {
            contexto.Notificaciones.Add(new Notificaciones
            {
                UsuarioId = usuarioId,
                Mensaje = mensaje,
                Url = url
            });
        }
        var enviado = await contexto.SaveChangesAsync() > 0;

        await hubContext.Clients.Users(usuariosIds).SendAsync("NotificacionRecibida", mensaje, url);
        return Result.Success(enviado);
    }

    public string DescribirHorario(DateTime fecha, TimeOnly? horaInicio, TimeOnly? horaFin)
    {
        var cultura = new CultureInfo("es-DO");
        return "el " + fecha.ToString("dddd d 'de' MMMM", cultura) + ", de " +
            horaInicio?.ToString("h:mm tt", cultura) + " a " + horaFin?.ToString("h:mm tt", cultura);
    }

    public string NombreCorto(string nombre)
    {
        var partes = nombre.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (partes.Length >= 4)
        {
            return partes[0] + " " + partes[2];
        }
        if (partes.Length >= 2)
        {
            return partes[0] + " " + partes[1];
        }
        return nombre;
    }
}
