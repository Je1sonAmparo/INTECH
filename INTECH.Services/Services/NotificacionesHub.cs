using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace INTECH.Services;

[Authorize]
public class NotificacionesHub : Hub
{
}
