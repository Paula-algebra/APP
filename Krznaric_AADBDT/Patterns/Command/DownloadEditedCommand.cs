namespace Krznaric_AADBDT.Patterns.Command
{
    public class DownloadEditedCommand : ICommand
    {
        public int PhotoId { get; }
        public string ResizeOption { get; }
        public string FormatOption { get; }
        public string FilterOption { get; }
        public string? UserId { get; }

        public DownloadEditedCommand(
            int photoId,
            string resizeOption,
            string formatOption,
            string filterOption,
            string? userId)
        {
            PhotoId = photoId;
            ResizeOption = resizeOption;
            FormatOption = formatOption;
            FilterOption = filterOption;
            UserId = userId;
        }

        public void Execute()
        {
        }
    }
}