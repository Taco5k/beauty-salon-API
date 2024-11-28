using Microsoft.AspNetCore.SignalR;
using Stage.Core.Hubs;

namespace Stage.Core.Services;

public interface IMasterHubService
{
    Task SendTableUpdate(TableUpdateType updateType);
}
public class MasterHubService(IHubContext<MasterHub> _hub) : IMasterHubService
{
    public async Task SendTableUpdate(TableUpdateType updateType)
    {
        _ = Task.Run(async() => 
            _hub.Clients.All.SendAsync("TableUpdate", updateType));
    }
}

public enum TableUpdateType
{
    RESERVATION = 0
}