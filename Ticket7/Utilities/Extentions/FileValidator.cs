using Ticket7.Utilities.Enums;

namespace Ticket7.Utilities.Extentions
{
    public static class FileValidator
    {
        public static bool CheckFileType(this IFormFile file, string type)
        {
            if (file.ContentType.Contains(type))
            {
                return true;

            }
            return false;
        }
        public static bool CheckFileSize(this IFormFile file, FileSize fileSize, long size)
        {

            switch (fileSize)
            {
                case FileSize.KB:
                    return file.Length <= size * 1024;
                case FileSize.MB:
                    return file.Length <= size * 1024 * 1024;
                case FileSize.GB:
                    return file.Length <= size * 1024 * 1024 * 1024;

            }
            return false;
        }

        public static async Task<string> CreateFileAsync(this IFormFile file, params string[] roots)
        {
            string FileName = string.Concat(Guid.NewGuid().ToString(), file.FileName);
            string path = string.Empty;
            for (int i = 0; i < roots.Length; i++)
            {
                path = Path.Combine(path, roots[i]);
            }
            path = Path.Combine(path, FileName);
            using FileStream fileStream = new FileStream(path, FileMode.Create);

            await file.CopyToAsync(fileStream);
            return FileName;

        }

        public static void DeleteFile(this string FileName, params string[] roots)
        {
            string path = string.Empty;
            for (int i = 0; i < roots.Length; i++)
            {
                path = Path.Combine(path, roots[i]);
            }
            path = Path.Combine(path, FileName);
            File.Delete(path);

        }
    }
}
