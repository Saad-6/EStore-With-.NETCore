using EStore.Models;

namespace EStore.Interfaces;

public interface IFileHandler
{
    /// <summary>
    /// Saves an uploaded file to a specified directory and subdirectory.
    /// </summary>
    /// <param name="file">The IFormFile representing the uploaded file.</param>
    /// <param name="directory">The base directory (e.g., "StaticFiles").</param>
    /// <param name="subDirectory">The subdirectory within the base directory (e.g., "images/pages").</param>
    /// <returns>A Response object indicating success/failure and the relative URL of the saved file if successful.</returns>
    Task<Response> SaveFileAsync(IFormFile file, string directory, string subDirectory);

    /// <summary>
    /// Deletes a file from the specified path within the application's "StaticFiles" directory.
    /// </summary>
    /// <param name="filePath">The relative path of the file to delete (e.g., "images/pages/myimage.png").</param>
    /// <returns>A Response object indicating success/failure of the deletion.</returns>
    Response DeleteFile(string filePath);
}