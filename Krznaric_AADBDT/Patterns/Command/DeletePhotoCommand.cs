namespace Krznaric_AADBDT.Patterns.Command
{
    public class DeletePhotoCommand : ICommand
    {
        public int PhotoId { get; }
        public string UserId { get; }
        public bool IsAdmin { get; }

        public DeletePhotoCommand(int photoId, string userId, bool isAdmin)
        {
            PhotoId = photoId;
            UserId = userId;
            IsAdmin = isAdmin;
        }
        public void Execute()
        {
        }
    }
}