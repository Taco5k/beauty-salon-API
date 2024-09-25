using Stage.Core.Helpers;
using Stage.Core.Exceptions;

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
                throw new ErrResponseExceptionInternalErr("Failed to upload file");
            }
        }

        return fileNames;
    }
}