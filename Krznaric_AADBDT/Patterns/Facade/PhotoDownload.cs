namespace Krznaric_AADBDT.Patterns.Facade
{
    public class PhotoDownload
    {
        public bool Found { get; set; }

        public string? PhysicalPath { get; set; }

        public byte[]? Bytes { get; set; }

        public string FileName { get; set; } = string.Empty;

        public string ContentType { get; set; } = "application/octet-stream";
    }
}