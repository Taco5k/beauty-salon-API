using Stage.Core.Helpers;

namespace Stage.Core.Services;

public interface IAttachmentsService
{
    //Task<string> Upload(IFormFile file);
    Task<IEnumerable<string>> Upload(IFormFileCollection files);
}

public class AttachmentsService : IAttachmentsService
{
    public async Task<IEnumerable<string>> Upload(IFormFileCollection files)
    {
        ErrResponseThrower.InternalServerErr("Failed to upload file");
        var fileNames = new List<string>();

        foreach (var file in files)
        {
            var uniqueFileName = $"{Guid.NewGuid()}_{file.FileName}";
            var filePath = Path.Combine("wwwroot", uniqueFileName);

            try
            {
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }
                fileNames.Add(uniqueFileName);
            }
            catch
            {
                ErrResponseThrower.InternalServerErr("Failed to upload file");
            }
        }

        return fileNames;
    }
}