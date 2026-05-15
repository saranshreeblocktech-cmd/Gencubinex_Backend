using Amazon;
using Amazon.S3;
using Amazon.S3.Transfer;

namespace Gencubinex.Services
{
    public class S3Service
    {
        private readonly IConfiguration _config;
        private readonly AmazonS3Client _client;

        public S3Service(IConfiguration config)
        {
            _config = config;

            var accessKey = _config["AWS:AccessKey"];
            var secretKey = _config["AWS:SecretKey"];
            var region = RegionEndpoint.GetBySystemName(_config["AWS:Region"]);

            _client = new AmazonS3Client(accessKey, secretKey, region);
        }

       
        public async Task<string> UploadFileAsync(IFormFile file, string folder)
        {
            try
            {
                if (file == null)
                    return null;

                string bucketName = _config["AWS:BucketName"];

                // Use actual filename
                string fileName = Path.GetFileName(file.FileName);

                string key = $"{folder}/{fileName}";

                using var stream = file.OpenReadStream();

                var uploadRequest = new TransferUtilityUploadRequest
                {
                    InputStream = stream,
                    BucketName = bucketName,
                    Key = key,
                    ContentType = file.ContentType
                };

                var transferUtility = new TransferUtility(_client);

                await transferUtility.UploadAsync(uploadRequest);

                string url = $"https://{bucketName}.s3.ap-south-1.amazonaws.com/{key}";

                return url;
            }
            catch (Exception ex)
            {
                throw new Exception("S3 Upload Failed: " + ex.Message);
            }
        }
    }
}