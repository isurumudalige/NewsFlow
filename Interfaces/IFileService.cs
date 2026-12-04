using NewsFlow.Models.ViewModels;

namespace NewsFlow.Interfaces
{
    public interface IFileService
    {
        Task<string> UploadFileToContainer(CreateArticleVM model);
        Task<string> UploadFileToContainer(IFormFile file);
    }
}
