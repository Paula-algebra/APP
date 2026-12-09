using System;

namespace Krznaric_AADBDT.Models
{
    public class ActionLog
    {
        public int Id { get; set; }
        public string? UserId { get; set; }
        public AppUser? User { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Operation { get; set; } = string.Empty;
    }
}
