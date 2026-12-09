namespace Krznaric_AADBDT.Patterns.Command
{
    public class EditPhotoCommand : ICommand
    {
        public int PhotoId { get; }
        public string? Description { get; }
        public string? Hashtags { get; }
        public string UserId { get; }
        public bool IsAdmin { get; }

        public EditPhotoCommand(int photoId, string? description, string? hashtags, string userId, bool isAdmin)
        {
            PhotoId = photoId;
            Description = description;
            Hashtags = hashtags;
            UserId = userId;
            IsAdmin = isAdmin;
        }
        public void Execute()
        {
        }
    }
}