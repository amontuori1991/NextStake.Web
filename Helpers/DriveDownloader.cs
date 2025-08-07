using System.Net.Http.Headers;

namespace NextStake.Web.Helpers
{
    public static class DriveDownloader
    {
        private static readonly string driveFileId = "1vI7Gztckm_8SXHaZpO1QkzYXqLgOO45O";
        private static readonly string downloadUrl = $"https://drive.google.com/uc?export=download&id={driveFileId}";
        private static readonly string versionFileName = "db_version.txt";

        public static async Task<bool> DownloadDbIfNotExistsAsync(string localDbPath)
        {
            var dbFolder = Path.GetDirectoryName(localDbPath)!;
            if (!Directory.Exists(dbFolder))
                Directory.CreateDirectory(dbFolder);

            var versionFilePath = Path.Combine(dbFolder, versionFileName);

            var remoteLastModified = await GetRemoteFileLastModifiedAsync();
            var localLastModified = File.Exists(versionFilePath) ? File.ReadAllText(versionFilePath) : "";

            if (!File.Exists(localDbPath))
            {
                Console.WriteLine("📦 Nessun database trovato, download in corso...");
                await DownloadFileAsync(localDbPath);
                File.WriteAllText(versionFilePath, remoteLastModified);
                return true;
            }
            else if (remoteLastModified != localLastModified)
            {
                Console.WriteLine("🔄 Database aggiornato rilevato su Drive. Download in corso...");
                await DownloadFileAsync(localDbPath);
                File.WriteAllText(versionFilePath, remoteLastModified);
                return true;
            }
            else
            {
                Console.WriteLine("✅ Database già presente in locale e aggiornato.");
                return false;
            }
        }


        private static async Task<string> GetRemoteFileLastModifiedAsync()
        {
            using var client = new HttpClient();
            var request = new HttpRequestMessage(HttpMethod.Head, downloadUrl);
            var response = await client.SendAsync(request);
            if (response.Content.Headers.TryGetValues("Last-Modified", out var values))
            {
                return values.First();
            }
            return DateTime.UtcNow.ToString();
        }

        private static async Task DownloadFileAsync(string destinationPath)
        {
            using var client = new HttpClient();
            using var response = await client.GetAsync(downloadUrl);
            response.EnsureSuccessStatusCode();

            await using var fs = new FileStream(destinationPath, FileMode.Create, FileAccess.Write, FileShare.None);
            await response.Content.CopyToAsync(fs);

            Console.WriteLine("✅ Download completato.");
        }
    }
}
