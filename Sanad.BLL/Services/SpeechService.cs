using Google.Cloud.Speech.V1;
using NAudio.Wave;
using Sanad.BLL.Interfaces;
using System.Diagnostics;

namespace Sanad.BLL.Services
{
    public class SpeechService : ISpeechService
    {
        // 🔹 تحويل WAV / MP3 إلى WAV Linear16 16kHz Mono
        private MemoryStream ConvertToWavLinear16(Stream inputStream, string fileName)
        {
            var outputStream = new MemoryStream();
            WaveStream reader;

            var ext = Path.GetExtension(fileName).ToLower();

            if (ext == ".mp3")
                reader = new Mp3FileReader(inputStream);
            else if (ext == ".wav")
                reader = new WaveFileReader(inputStream);
            else
                throw new InvalidDataException(
                    "Invalid audio format after conversion. Expected WAV or MP3."
                );

            var targetFormat = new WaveFormat(16000, 1);

            using (reader)
            using (var conversionStream = new WaveFormatConversionStream(targetFormat, reader))
            {
                WaveFileWriter.WriteWavFileToStream(outputStream, conversionStream);
            }

            outputStream.Position = 0;
            return outputStream;
        }

        // 🔥 m4a → wav (Dynamic FFmpeg Path)
        private string ConvertM4AToWav(string inputPath)
        {
            var outputPath = Path.ChangeExtension(inputPath, ".wav");

            var ffmpegPath = "ffmpeg"; // PATH
            var localFfmpeg = Path.Combine(AppContext.BaseDirectory, "ffmpeg", "ffmpeg.exe");

            if (File.Exists(localFfmpeg))
                ffmpegPath = localFfmpeg;

            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = ffmpegPath,
                    Arguments = $"-y -i \"{inputPath}\" -ac 1 -ar 16000 \"{outputPath}\"",
                    RedirectStandardError = true,
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            process.Start();
            string error = process.StandardError.ReadToEnd();
            process.WaitForExit();

            if (!File.Exists(outputPath))
                throw new InvalidDataException($"FFmpeg failed: {error}");

            return outputPath;
        }

        public string RecognizeSpeechFromStream(Stream audioStream, string fileName)
        {
            var ext = Path.GetExtension(fileName).ToLower();

            if (ext != ".m4a" && ext != ".mp3" && ext != ".wav")
                throw new InvalidDataException(
                    "Unsupported audio format. Only m4a, mp3, wav allowed."
                );

            // 🗂️ حفظ الملف مؤقتًا
            var tempInputPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ext);

            using (var fs = new FileStream(tempInputPath, FileMode.Create))
                audioStream.CopyTo(fs);

            string wavPath = tempInputPath;

            try
            {
                if (ext == ".m4a")
                    wavPath = ConvertM4AToWav(tempInputPath);

                using var wavFileStream = File.OpenRead(wavPath);
                var linear16Stream = ConvertToWavLinear16(wavFileStream, wavPath);

                var speechClient = SpeechClient.Create();

                var config = new RecognitionConfig
                {
                    Encoding = RecognitionConfig.Types.AudioEncoding.Linear16,
                    SampleRateHertz = 16000,
                    LanguageCode = "ar-EG",
                    EnableAutomaticPunctuation = true,
                    UseEnhanced = true,
                    Model = "latest_long" // أفضل للجمل الطويلة
                };

                var audio = RecognitionAudio.FromBytes(linear16Stream.ToArray());
                var response = speechClient.Recognize(config, audio);

                // ✅ جمع كل النتائج بدل أول واحدة فقط
                var fullText = string.Join(" ",
                    response.Results
                        .SelectMany(r => r.Alternatives)
                        .Select(a => a.Transcript)
                );

                // 🧾 Optional: Logging طول الصوت
                Debug.WriteLine($"Audio file: {fileName}, Transcript length: {fullText.Length}");

                return fullText;
            }
            finally
            {
                // 🧹 Cleanup مضمون
                if (File.Exists(tempInputPath))
                    File.Delete(tempInputPath);

                if (wavPath != tempInputPath && File.Exists(wavPath))
                    File.Delete(wavPath);
            }
        }
    }
}

//using Google.Cloud.Speech.V1;
//using NAudio.Wave;
//using Sanad.BLL.Interfaces;
//using System.Diagnostics;

//namespace Sanad.BLL.Services
//{
//    public class SpeechService : ISpeechService
//    {
//        // 🔹 تحويل WAV / MP3 إلى WAV Linear16 16kHz Mono
//        private MemoryStream ConvertToWavLinear16(Stream inputStream, string fileName)
//        {
//            var outputStream = new MemoryStream();
//            WaveStream reader;

//            var ext = Path.GetExtension(fileName).ToLower();

//            if (ext == ".mp3")
//            {
//                reader = new Mp3FileReader(inputStream);
//            }
//            else if (ext == ".wav")
//            {
//                reader = new WaveFileReader(inputStream);
//            }
//            else
//            {
//                throw new InvalidDataException(
//                    "Invalid audio format after conversion. Expected WAV or MP3."
//                );
//            }

//            var targetFormat = new WaveFormat(16000, 1);

//            using (reader)
//            using (var conversionStream = new WaveFormatConversionStream(targetFormat, reader))
//            {
//                WaveFileWriter.WriteWavFileToStream(outputStream, conversionStream);
//            }

//            outputStream.Position = 0;
//            return outputStream;
//        }

//        // 🔥 m4a → wav (Dynamic FFmpeg Path)
//        private string ConvertM4AToWav(string inputPath)
//        {
//            var outputPath = Path.ChangeExtension(inputPath, ".wav");

//            // 🔹 1) لو FFmpeg في PATH
//            var ffmpegPath = "ffmpeg";

//            // 🔹 2) fallback: ffmpeg داخل المشروع
//            var localFfmpeg = Path.Combine(
//                AppContext.BaseDirectory,
//                "ffmpeg",
//                "ffmpeg.exe"
//            );

//            if (File.Exists(localFfmpeg))
//                ffmpegPath = localFfmpeg;

//            var process = new Process
//            {
//                StartInfo = new ProcessStartInfo
//                {
//                    FileName = ffmpegPath,
//                    Arguments = $"-y -i \"{inputPath}\" -ac 1 -ar 16000 \"{outputPath}\"",
//                    RedirectStandardError = true,
//                    RedirectStandardOutput = true,
//                    UseShellExecute = false,
//                    CreateNoWindow = true
//                }
//            };

//            process.Start();
//            string error = process.StandardError.ReadToEnd();
//            process.WaitForExit();

//            if (!File.Exists(outputPath))
//                throw new InvalidDataException($"FFmpeg failed: {error}");

//            return outputPath;
//        }

//        public string RecognizeSpeechFromStream(Stream audioStream, string fileName)
//        {
//            var ext = Path.GetExtension(fileName).ToLower();

//            if (ext != ".m4a" && ext != ".mp3" && ext != ".wav")
//                throw new InvalidDataException(
//                    "Unsupported audio format. Only m4a, mp3, wav allowed."
//                );

//            // 🗂️ حفظ الملف مؤقتًا
//            var tempInputPath = Path.Combine(
//                Path.GetTempPath(),
//                Guid.NewGuid() + ext
//            );

//            using (var fs = new FileStream(tempInputPath, FileMode.Create))
//            {
//                audioStream.CopyTo(fs);
//            }

//            string wavPath = tempInputPath;

//            try
//            {
//                // 🔥 لو m4a نحوله الأول
//                if (ext == ".m4a")
//                {
//                    wavPath = ConvertM4AToWav(tempInputPath);
//                }

//                using var wavFileStream = File.OpenRead(wavPath);
//                var linear16Stream = ConvertToWavLinear16(wavFileStream, wavPath);

//                var speechClient = SpeechClient.Create();

//                var config = new RecognitionConfig
//                {
//                    Encoding = RecognitionConfig.Types.AudioEncoding.Linear16,
//                    SampleRateHertz = 16000,
//                    LanguageCode = "ar-EG",
//                    EnableAutomaticPunctuation = true
//                };

//                var audio = RecognitionAudio.FromBytes(linear16Stream.ToArray());
//                var response = speechClient.Recognize(config, audio);

//                return string.Join(" ",
//                    response.Results
//                        .SelectMany(r => r.Alternatives)
//                        .Select(a => a.Transcript)
//                );
//            }
//            finally
//            {
//                // 🧹 Cleanup مضمون
//                if (File.Exists(tempInputPath))
//                    File.Delete(tempInputPath);

//                if (wavPath != tempInputPath && File.Exists(wavPath))
//                    File.Delete(wavPath);
//            }
//        }
//    }
//}



//using Google.Cloud.Speech.V1;
//using Sanad.BLL.Interfaces;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using NAudio.Wave;

//namespace Sanad.BLL.Services
//{
//    public class SpeechService : ISpeechService
//    {
//        // تحويل أي MP3/WAV لـ WAV Linear16 Mono 16kHz
//        private MemoryStream ConvertToWavLinear16(Stream inputStream, string fileName)
//        {
//            var outputStream = new MemoryStream();
//            WaveStream reader;

//            var ext = Path.GetExtension(fileName).ToLower();
//            if (ext == ".mp3")
//            {
//                reader = new Mp3FileReader(inputStream);
//            }
//            else if (ext == ".wav")
//            {
//                reader = new WaveFileReader(inputStream);
//            }
//            else
//            {
//                throw new InvalidDataException("Unsupported audio format. Only MP3 or WAV allowed.");
//            }

//            // تحويل للصيغة المطلوبة: 16kHz Mono Linear16
//            var resampler = new WaveFormat(16000, 1);
//            using (reader)
//            using (var conversionStream = new WaveFormatConversionStream(resampler, reader))
//            {
//                WaveFileWriter.WriteWavFileToStream(outputStream, conversionStream);
//            }

//            outputStream.Position = 0;
//            return outputStream;
//        }

//        public string RecognizeSpeechFromStream(Stream audioStream, string fileName)
//        {
//            // 1️⃣ تحويل أي MP3/WAV لـ WAV Linear16
//            var wavStream = ConvertToWavLinear16(audioStream, fileName);

//            // 2️⃣ إنشاء Google Speech Client
//            var speechClient = SpeechClient.Create();

//            var config = new RecognitionConfig
//            {
//                Encoding = RecognitionConfig.Types.AudioEncoding.Linear16,
//                SampleRateHertz = 16000,
//                LanguageCode = "ar-EG",
//                EnableAutomaticPunctuation = true,
//                Model = "latest_long",
//                UseEnhanced = true
//            };

//            // 3️⃣ انسخ الـ WAV Stream على MemoryStream عشان Google
//            using var ms = new MemoryStream();
//            wavStream.CopyTo(ms);
//            ms.Position = 0;

//            var audio = RecognitionAudio.FromBytes(ms.ToArray());

//            // 4️⃣ استدعاء Google Speech
//            var response = speechClient.Recognize(config, audio);

//            return string.Join(" ",
//                response.Results
//                    .SelectMany(r => r.Alternatives)
//                    .Select(a => a.Transcript)
//            );
//        }
//    }
//}
