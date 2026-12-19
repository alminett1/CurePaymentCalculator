namespace CurePaymentCalculator.Services
{
    //Checks, saves and deletes the pay stub images
    public class ImageService
    {
        private readonly string _uploadsPath;

        private const long MaxFileSizeBytes = 2 * 1024 * 1024; //2MB

        //Constructor
        public ImageService(IWebHostEnvironment env)
        {
            //Ensure the uploads folder exists under wwwroot
            _uploadsPath = Path.Combine(env.WebRootPath, "uploads");
            Directory.CreateDirectory(_uploadsPath);
        }

        //Returns an error message, or null if the image is okay
        public string? Validate(IFormFile image)
        {
            //Validate the extension
            var extension = Path.GetExtension(image.FileName).ToLowerInvariant();
            if (extension != ".jpg" && extension != ".jpeg" && extension != ".png")
                return "Only .jpg and .png files are allowed.";

            //Validate the file size
            if (image.Length == 0) return "The file is empty.";
            if (image.Length >= MaxFileSizeBytes) return "File must be less than 2 MB.";

            return null;
        }

        //Saves the image under a unique name and returns that name
        public async Task<string> SaveAsync(IFormFile image)
        {
            var extension = Path.GetExtension(image.FileName).ToLowerInvariant();
            var fileName = $"{Guid.NewGuid():N}{extension}";

            using (var stream = new FileStream(Path.Combine(_uploadsPath, fileName), FileMode.Create))
            {
                await image.CopyToAsync(stream);
            }
            return fileName;
        }

        //Deletes an image that is no longer used
        public void Delete(string? fileName)
        {
            if (string.IsNullOrEmpty(fileName)) return;
            File.Delete(Path.Combine(_uploadsPath, Path.GetFileName(fileName)));
        }
    }
}
