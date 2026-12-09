namespace Krznaric_AADBDT.Patterns.Command
{
    public class DownloadOriginalCommand : ICommand
    {
        public int PhotoId { get; }
        public string? UserId { get; }

        public DownloadOriginalCommand(int photoId, string? userId)
        {
            PhotoId = photoId;
            UserId = userId;
        }

        public void Execute()
        {
        }
    }
}