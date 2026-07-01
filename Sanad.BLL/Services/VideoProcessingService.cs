using System.Diagnostics;

namespace Sanad.BLL.Services
{
    public class VideoProcessingService
    {
        private string GetFfmpegPath()
        {
            string ffmpegPath = "ffmpeg";

            string localPath =
                Path.Combine(
                    AppContext.BaseDirectory,
                    "ffmpeg_Ai",
                    "ffmpeg.exe");

            if (File.Exists(localPath))
            {
                ffmpegPath = localPath;
            }

            return ffmpegPath;
        }

        public async Task<string> ConvertMovToMp4Async(
            string inputPath)
        {
            string outputPath =
                Path.ChangeExtension(
                    inputPath,
                    ".mp4");

            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = GetFfmpegPath(),

                    Arguments =
                        $"-y -i \"{inputPath}\" " +
                        $"\"{outputPath}\"",

                    RedirectStandardError = true,
                    RedirectStandardOutput = true,

                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            process.Start();

            string error =
                await process.StandardError.ReadToEndAsync();

            await process.WaitForExitAsync();

            if (!File.Exists(outputPath))
            {
                throw new Exception(
                    $"فشل تحويل الفيديو من MOV إلى MP4. {error}");
            }

            return outputPath;
        }

        public async Task<string> ConvertTo30FpsAsync(
            string inputPath)
        {
            string outputPath =
                Path.Combine(
                    Path.GetDirectoryName(inputPath)!,
                    $"{Guid.NewGuid()}.mp4");

            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = GetFfmpegPath(),

                    Arguments =
                        $"-y -i \"{inputPath}\" -r 30 " +
                        $"\"{outputPath}\"",

                    RedirectStandardError = true,
                    RedirectStandardOutput = true,

                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            process.Start();

            string error =
                await process.StandardError.ReadToEndAsync();

            await process.WaitForExitAsync();

            if (!File.Exists(outputPath))
            {
                throw new Exception(
                    $"فشل تحويل عدد الإطارات إلى 30 إطار/ثانية. {error}");
            }

            return outputPath;
        }
    }
}