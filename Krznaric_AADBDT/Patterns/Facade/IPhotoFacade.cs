using Krznaric_AADBDT.Patterns.Command;

namespace Krznaric_AADBDT.Patterns.Facade
{
    public interface IPhotoFacade
    {
        void UploadPhoto(UploadPhotoCommand command);
        void EditPhoto(EditPhotoCommand command);
        void DeletePhoto(DeletePhotoCommand command);

        PhotoDownload DownloadOriginal(DownloadOriginalCommand command);
        PhotoDownload DownloadEdited(DownloadEditedCommand command);
        int CountPhotos(string userId);
    }
}