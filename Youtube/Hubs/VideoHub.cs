using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

public class VideoHub : Hub
{
    public async Task JoinRoom(string roomId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, roomId);
    }

    public async Task SyncVideo(string roomId, string videoId, double time)
    {
        await Clients.OthersInGroup(roomId).SendAsync("ReceiveVideoSync", videoId, time);
    }

    public async Task PlayPause(string roomId, bool isPlaying)
    {
        await Clients.OthersInGroup(roomId).SendAsync("ReceivePlayPause", isPlaying);
    }
}
