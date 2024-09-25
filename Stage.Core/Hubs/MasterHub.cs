using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Stage.Core.Data;

namespace Stage.Core.Hubs;

[Authorize]
public class MasterHub : Hub
{
    private readonly MasterDbContext _context;

    public MasterHub(MasterDbContext context)
    {
        _context = context;
    }

    public override Task OnConnectedAsync()
    {
        return base.OnConnectedAsync();
    }
}