using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Youtube.Models;
using System.Collections.Generic;

[ApiController]
[Route("api/[controller]")]
public class RoomController : ControllerBase
{
    private static List<Room> Rooms = new List<Room>();

    [HttpGet]
    public IActionResult GetRooms()
    {
        return Ok(Rooms);
    }

    [HttpPost]
    public IActionResult CreateRoom([FromBody] Room newRoom)
    {
        if (newRoom == null || string.IsNullOrEmpty(newRoom.VideoId))
            return BadRequest("Video ID lazımdır");

        newRoom.Id = Guid.NewGuid().ToString();
        Rooms.Add(newRoom);
        return Ok(newRoom);
    }

}


