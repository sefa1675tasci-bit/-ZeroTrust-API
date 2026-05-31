using Microsoft.AspNetCore.SignalR;

namespace ZeroTrustAPI.Hubs
{
    public class SecurityHub : Hub
    {
        public async Task JoinSecurityRoom()
        {
            await Clients.Caller.SendAsync("Connected",
                "Guvenlik merkezine baglandiniz.");
        }

        public async Task LeaveSecurityRoom()
        {
            await Clients.Caller.SendAsync("Disconnected",
                "Guvenlik merkezinden ayrildiniz.");
        }
    }
}