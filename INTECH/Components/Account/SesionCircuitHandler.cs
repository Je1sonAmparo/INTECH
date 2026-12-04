using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.Circuits;
using System.Security.Claims;

namespace INTECH.Components.Account
{
    internal sealed class SesionCircuitHandler(
            SesionesAbiertas sesionesAbiertas,
            AuthenticationStateProvider authenticationStateProvider)
        : CircuitHandler
    {
        private string usuarioId = string.Empty;
        private bool conectado;

        public override async Task OnCircuitOpenedAsync(Circuit circuit, CancellationToken cancellationToken)
        {
            authenticationStateProvider.AuthenticationStateChanged += CambioAutenticacion;
            var authState = await authenticationStateProvider.GetAuthenticationStateAsync();
            usuarioId = authState.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        }

        public override Task OnConnectionUpAsync(Circuit circuit, CancellationToken cancellationToken)
        {
            if (usuarioId != "" && !conectado)
            {
                conectado = true;
                sesionesAbiertas.AbrirPestana(usuarioId);
            }
            return Task.CompletedTask;
        }

        public override Task OnConnectionDownAsync(Circuit circuit, CancellationToken cancellationToken)
        {
            CerrarPestana();
            return Task.CompletedTask;
        }

        public override Task OnCircuitClosedAsync(Circuit circuit, CancellationToken cancellationToken)
        {
            authenticationStateProvider.AuthenticationStateChanged -= CambioAutenticacion;
            CerrarPestana();
            return Task.CompletedTask;
        }

        private void CambioAutenticacion(Task<AuthenticationState> authStateTask)
        {
            if (!authStateTask.IsCompletedSuccessfully)
            {
                return;
            }

            var nuevoUsuarioId = authStateTask.Result.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            if (nuevoUsuarioId == usuarioId)
            {
                return;
            }

            var estabaConectado = conectado;
            CerrarPestana();
            usuarioId = nuevoUsuarioId;
            if (estabaConectado && usuarioId != "")
            {
                conectado = true;
                sesionesAbiertas.AbrirPestana(usuarioId);
            }
        }

        private void CerrarPestana()
        {
            if (conectado)
            {
                conectado = false;
                sesionesAbiertas.CerrarPestana(usuarioId);
            }
        }
    }
}
