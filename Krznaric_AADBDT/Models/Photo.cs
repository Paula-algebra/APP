using System;

namespace Krznaric_AADBDT.Models
{
    public class Photo
    {
        public int Id { get; set; }
        public string Location { get; set; }
        public string? Description { get; set; }
        public string? Hashtags { get; set; }
        public string UserId { get; set; }
        public AppUser User { get; set; }
        public DateTime UploadDateTime { get; set; }
        public long SizeBytes { get; set; }
    }
}
