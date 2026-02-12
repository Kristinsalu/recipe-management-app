using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.Services.Interfaces;
using SixLabors.ImageSharp;

namespace backend.Services;
public class ImageService : IImageService
{
    public async Task<string> SaveAsWebpAsync(string directory, IFormFile file, string fileName)
    {
        if (!Directory.Exists(directory)) {
            try {
                Directory.CreateDirectory(directory);
            }
            catch (Exception ex) {
                return $"An error occured while trying to create the directory: {ex.Message}";
            }
        }

        var filePath = Path.Combine(directory, fileName + ".webp");

        try {
            using(var stream = new FileStream(filePath, FileMode.Create)){
                await file.CopyToAsync(stream);
            };
            using (Image image = Image.Load(filePath)){
                image.SaveAsWebp(filePath); 
            }
            return "Success";
        }
        catch (Exception ex)
        {
            return $"An error occured while trying to save image in webp format: {ex.Message}";
        }
    }
}
