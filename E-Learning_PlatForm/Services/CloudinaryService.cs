//using CloudinaryDotNet;
//using CloudinaryDotNet.Actions;

//namespace E_Learning_PlatForm.Services
//{
//    public class CloudinaryService
//    {
//        private readonly Cloudinary _cloudinary;

//        public CloudinaryService()
//        {
//            Account account = new Account(
//                "dned7bdkb",
//                "824685397695976",
//                "RYRZeNtdd6fPqoWnphxghoAyWaU"
//            );

//            _cloudinary = new Cloudinary(account);
//        }

//        public async Task<string> UploadImageAsync(IFormFile file)
//        {
//            await using var stream = file.OpenReadStream();
//            var uploadParams = new ImageUploadParams
//            {
//                File = new FileDescription(file.FileName, stream),
//                Folder = "elearning/profile_images"
//            };

//            var uploadResult = await _cloudinary.UploadAsync(uploadParams);
//            return uploadResult.SecureUrl.ToString(); // ده اللي تحفظيه في الداتا بيز
//        }
//    }
//}
