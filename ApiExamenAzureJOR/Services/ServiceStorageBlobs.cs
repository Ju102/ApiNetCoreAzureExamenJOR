using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;

namespace ApiExamenAzureJOR.Services
{
    public class ServiceStorageBlobs
    {
        private BlobServiceClient client;
        private string accountKey;

        public ServiceStorageBlobs(BlobServiceClient client, string accountKey)
        {
            this.client = client;
            this.accountKey = accountKey;
        }

        public async Task<Stream> GetBlobStreamAsync(string blobName)
        {
            BlobContainerClient containerClient = this.client.GetBlobContainerClient("usuarios");
            BlobClient blobClient = containerClient.GetBlobClient(blobName);
            BlobDownloadInfo response = await blobClient.DownloadAsync();
            return response.Content;
        }

        public string GetBlobSasUri(string blobName)
        {
            BlobContainerClient containerClient = this.client.GetBlobContainerClient("usuarios");
            BlobClient blobClient = containerClient.GetBlobClient(blobName);

            BlobSasBuilder sasBuilder = new BlobSasBuilder()
            {
                BlobContainerName = "usuarios",
                BlobName = blobName,
                Resource = "b",
                ExpiresOn = DateTimeOffset.UtcNow.AddHours(1)
            };

            sasBuilder.SetPermissions(BlobSasPermissions.Read);

            var sasUri = blobClient.GenerateSasUri(sasBuilder);
            return sasUri.ToString();
        }

        public async Task UploadBlobAsync(string blobName, Stream stream)
        {
            BlobContainerClient containerClient = this.client.GetBlobContainerClient("usuarios");

            await containerClient.UploadBlobAsync(blobName, stream);
        }
    }
}
