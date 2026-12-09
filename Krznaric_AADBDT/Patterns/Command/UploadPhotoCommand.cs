using Microsoft.AspNetCore.Http;

namespace Krznaric_AADBDT.Patterns.Command
{
    public class UploadPhotoCommand : ICommand
    {
        public IFormFile? Photo { get; }
        public string? Description { get; }
        public string? Hashtags { get; }
        public string ResizeOption { get; }
        public string FormatOption { get; }
        public string UserId { get; }

        public UploadPhotoCommand(
            IFormFile? photo,
            string? description,
            string? hashtags,
            string resizeOption,
            string formatOption,
            string userId
            )
        {
            Photo = photo;
            Description = description;
            Hashtags = hashtags;
            ResizeOption = resizeOption;
            FormatOption = formatOption;
            UserId = userId;
        }
        public void Execute()
        {
        }
    }
}