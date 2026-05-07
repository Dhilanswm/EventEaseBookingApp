// Code Attribution
// Usage: Uploading and deleting blobs in Azure Blob Storage (Azurite emulator)
// Author: Microsoft
// Link: https://learn.microsoft.com/en-us/azure/storage/blobs/storage-quickstart-blobs-dotnet
// Date Accessed: May 2026

using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

namespace EventEaseBookingApp.Services
{
    public class BlobStorageService
    {
        private readonly BlobContainerClient _containerClient;

        public BlobStorageService(string connectionString, string containerName)
        {
            var blobServiceClient = new BlobServiceClient(connectionString);
            _containerClient = blobServiceClient.GetBlobContainerClient(containerName);
            _containerClient.CreateIfNotExists(PublicAccessType.Blob);
        }

        public async Task<string> UploadFileAsync(IFormFile file, string fileName = null)
        {
            if (file == null || file.Length == 0) return null;

            fileName ??= Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var blobClient = _containerClient.GetBlobClient(fileName);

            await using var stream = file.OpenReadStream();
            await blobClient.UploadAsync(stream, new BlobHttpHeaders { ContentType = file.ContentType });

            return blobClient.Uri.ToString();
        }

        public async Task DeleteFileAsync(string blobUri)
        {
            if (string.IsNullOrEmpty(blobUri)) return;

            var uri = new Uri(blobUri);
            var blobName = uri.Segments.Last();
            var blobClient = _containerClient.GetBlobClient(blobName);
            await blobClient.DeleteIfExistsAsync();
        }
    }
}