using Sanad.Core.DTOs.Ai;
using System.Diagnostics;
using System.Text.Json;

namespace Sanad.BLL.Services
{
    public class VideoMetadataService
    {
        private string GetFfprobePath()
        {
            string ffprobePath = "ffprobe";

            string localPath =
                Path.Combine(
                    AppContext.BaseDirectory,
                    "ffmpeg_Ai",
                    "ffprobe.exe");

            if (File.Exists(localPath))
                ffprobePath = localPath;

            return ffprobePath;
        }

        public async Task<VideoMetadataDto>
    GetVideoMetadataAsync(string videoPath)
        {
            string ffprobePath = GetFfprobePath();

            Console.WriteLine($"FFPROBE PATH = {ffprobePath}");
            Console.WriteLine($"VIDEO PATH = {videoPath}");

            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = ffprobePath,

                    Arguments =
                        $"-v quiet " +
                        $"-print_format json " +
                        $"-show_streams " +
                        $"-show_format " +
                        $"\"{videoPath}\"",

                    RedirectStandardOutput = true,
                    RedirectStandardError = true,

                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            process.Start();

            string json =
                await process.StandardOutput.ReadToEndAsync();

            string error =
                await process.StandardError.ReadToEndAsync();

            await process.WaitForExitAsync();

            Console.WriteLine($"EXIT CODE = {process.ExitCode}");
            Console.WriteLine($"STDERR = {error}");
            Console.WriteLine($"STDOUT = {json}");

            if (process.ExitCode != 0)
            {
                throw new Exception(
                    $"FFPROBE ERROR: {error}");
            }

            if (string.IsNullOrWhiteSpace(json))
            {
                throw new Exception(
                    "FFPROBE returned empty response");
            }

            using JsonDocument document =
                JsonDocument.Parse(json);

            double duration = 0;
            double fps = 0;

            if (document.RootElement.TryGetProperty(
                "format",
                out var formatElement))
            {
                if (formatElement.TryGetProperty(
                    "duration",
                    out var durationElement))
                {
                    double.TryParse(
                        durationElement.GetString(),
                        out duration);
                }
            }

            if (document.RootElement.TryGetProperty(
                "streams",
                out var streams))
            {
                foreach (var stream in streams.EnumerateArray())
                {
                    if (!stream.TryGetProperty(
                        "codec_type",
                        out var codecType))
                        continue;

                    if (codecType.GetString() != "video")
                        continue;

                    if (stream.TryGetProperty(
                        "avg_frame_rate",
                        out var fpsElement))
                    {
                        string value =
                            fpsElement.GetString() ?? "0/1";

                        string[] parts =
                            value.Split('/');

                        if (parts.Length == 2)
                        {
                            double numerator =
                                double.Parse(parts[0]);

                            double denominator =
                                double.Parse(parts[1]);

                            if (denominator != 0)
                            {
                                fps = numerator / denominator;
                            }
                        }
                    }

                    break;
                }
            }

            return new VideoMetadataDto
            {
                DurationSeconds = duration,
                Fps = fps
            };
        }
        //public async Task<VideoMetadataDto>
        //    GetVideoMetadataAsync(string videoPath)
        //{
        //    var process = new Process
        //    {
        //        StartInfo = new ProcessStartInfo
        //        {
        //            FileName = GetFfprobePath(),

        //            Arguments =
        //                $"-v quiet " +
        //                $"-print_format json " +
        //                $"-show_streams " +
        //                $"-show_format " +
        //                $"\"{videoPath}\"",

        //            RedirectStandardOutput = true,
        //            RedirectStandardError = true,

        //            UseShellExecute = false,
        //            CreateNoWindow = true
        //        }
        //    };

        //    process.Start();

        //    string json =
        //        await process.StandardOutput.ReadToEndAsync();

        //    string error =
        //        await process.StandardError.ReadToEndAsync();

        //    await process.WaitForExitAsync();

        //    if (string.IsNullOrWhiteSpace(json))
        //    {
        //        throw new Exception(
        //            $"تعذر قراءة بيانات الفيديو. {error}");
        //    }

        //    using JsonDocument document =
        //        JsonDocument.Parse(json);

        //    double duration = 0;
        //    double fps = 0;

        //    // Duration
        //    if (document.RootElement.TryGetProperty(
        //        "format",
        //        out var formatElement))
        //    {
        //        if (formatElement.TryGetProperty(
        //            "duration",
        //            out var durationElement))
        //        {
        //            double.TryParse(
        //                durationElement.GetString(),
        //                out duration);
        //        }
        //    }

        //    // FPS
        //    if (document.RootElement.TryGetProperty(
        //        "streams",
        //        out var streams))
        //    {
        //        foreach (var stream in streams.EnumerateArray())
        //        {
        //            if (!stream.TryGetProperty(
        //                "codec_type",
        //                out var codecType))
        //                continue;

        //            if (codecType.GetString() != "video")
        //                continue;

        //            if (stream.TryGetProperty(
        //                "avg_frame_rate",
        //                out var fpsElement))
        //            {
        //                string value =
        //                    fpsElement.GetString() ?? "0/1";

        //                string[] parts =
        //                    value.Split('/');

        //                if (parts.Length == 2)
        //                {
        //                    double numerator =
        //                        double.Parse(parts[0]);

        //                    double denominator =
        //                        double.Parse(parts[1]);

        //                    if (denominator != 0)
        //                    {
        //                        fps =
        //                            numerator /
        //                            denominator;
        //                    }
        //                }
        //            }

        //            break;
        //        }
        //    }

        //    return new VideoMetadataDto
        //    {
        //        DurationSeconds = duration,
        //        Fps = fps
        //    };
        //}
    }
}