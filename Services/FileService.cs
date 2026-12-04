using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using NewsFlow.Interfaces;
using NewsFlow.Models.ViewModels;

namespace NewsFlow.Services
{
    public class FileService : IFileService
    {
        private readonly IConfiguration _configuration;

        public FileService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<string> UploadFileToContainer(CreateArticleVM model)
        {
            // If no new image uploaded, return existing URL
            if (model.Image == null)
                return model.ImageUrl;

            string connectionString = _configuration["AzureStorage:ConnectionString"];
            string containerName = _configuration["AzureStorage:ContainerName"];

            BlobServiceClient blobServiceClient = new BlobServiceClient(connectionString);
            BlobContainerClient containerClient = blobServiceClient
                .GetBlobContainerClient(containerName);

            //create the container if it does not exist
            await containerClient.CreateIfNotExistsAsync();

            //adding fixed extention based on contenttype 
            string extension = model.Image.ContentType switch
            {
                "image/jpeg" => ".jpg",
                "image/png" => ".png",
                "image/gif" => ".gif",
                "image/avif" => ".avif",
                _ => Path.GetExtension(model.Image.FileName)
            };

            //string fileName = Guid.NewGuid().ToString() + Path.GetExtension(model.Image.FileName);
            //this ensures the blob name is always valid
            string fileName = Guid.NewGuid().ToString() + extension;


            BlobClient blobClient = containerClient.GetBlobClient(fileName);


            using (var stream = model.Image.OpenReadStream())
            {
                await blobClient.UploadAsync(stream, new BlobHttpHeaders
                {
                    ContentType = model.Image.ContentType
                });
            }


            //model.Url = blobClient.Uri.ToString();
            return blobClient.Uri.ToString();
        }



        public async Task<string> UploadFileToContainer(IFormFile file)
        {
            if (file == null)
                return null;

            string connectionString = _configuration["AzureStorage:ConnectionString"];
            string containerName = _configuration["AzureStorage:ContainerName"];

            BlobServiceClient blobServiceClient = new BlobServiceClient(connectionString);
            BlobContainerClient containerClient = blobServiceClient.GetBlobContainerClient(containerName);

            await containerClient.CreateIfNotExistsAsync();

            string extension = file.ContentType switch
            {
                "image/jpeg" => ".jpg",
                "image/png" => ".png",
                "image/gif" => ".gif",
                "image/avif" => ".avif",
                _ => Path.GetExtension(file.FileName)
            };

            string fileName = Guid.NewGuid().ToString() + extension;

            BlobClient blobClient = containerClient.GetBlobClient(fileName);

            using (var stream = file.OpenReadStream())
            {
                await blobClient.UploadAsync(stream, new BlobHttpHeaders
                {
                    ContentType = file.ContentType
                });
            }

            return blobClient.Uri.ToString();
        }

    }
}
