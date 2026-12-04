namespace INTECH.Components.Account
{
    internal sealed class SesionesAbiertas
    {
        private readonly object bloqueo = new object();
        private readonly Dictionary<string, int> pestanasAbiertas = new Dictionary<string, int>();
        private readonly Dictionary<string, DateTime> ultimaActividad = new Dictionary<string, DateTime>();

        public void AbrirPestana(string usuarioId)
        {
            lock (bloqueo)
            {
                if (pestanasAbiertas.ContainsKey(usuarioId))
                {
                    pestanasAbiertas[usuarioId] = pestanasAbiertas[usuarioId] + 1;
                }
                else
                {
                    pestanasAbiertas[usuarioId] = 1;
                }
                ultimaActividad[usuarioId] = DateTime.UtcNow;
            }
        }

        public void CerrarPestana(string usuarioId)
        {
            lock (bloqueo)
            {
                if (pestanasAbiertas.ContainsKey(usuarioId) && pestanasAbiertas[usuarioId] > 0)
                {
                    pestanasAbiertas[usuarioId] = pestanasAbiertas[usuarioId] - 1;
                }
                ultimaActividad[usuarioId] = DateTime.UtcNow;
            }
        }

        public void RegistrarActividad(string usuarioId)
        {
            lock (bloqueo)
            {
                ultimaActividad[usuarioId] = DateTime.UtcNow;
            }
        }

        public bool Expirada(string usuarioId, TimeSpan tiempo)
        {
            lock (bloqueo)
            {
                if (pestanasAbiertas.ContainsKey(usuarioId) && pestanasAbiertas[usuarioId] > 0)
                {
                    return false;
                }
                if (!ultimaActividad.ContainsKey(usuarioId))
                {
                    return false;
                }
                return DateTime.UtcNow - ultimaActividad[usuarioId] > tiempo;
            }
        }
    }
}
