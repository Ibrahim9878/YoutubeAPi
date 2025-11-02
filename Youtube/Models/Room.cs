namespace Youtube.Models
{
    public class Room
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string VideoId { get; set; }
        public string? Title { get; set; }

    }

}
