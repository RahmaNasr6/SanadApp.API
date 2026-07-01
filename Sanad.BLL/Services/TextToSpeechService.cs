using Google.Cloud.TextToSpeech.V1;
using Microsoft.AspNetCore.Hosting;
using Sanad.BLL.Interfaces;
using Sanad.Core.Entities;
using Sanad.DAL.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sanad.BLL.Services
{
    public class TextToSpeechService : ITextToSpeechService
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public TextToSpeechService(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<(bool success, string message, string? audioUrl)> ConvertAsync(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return (false, "النص فارغ", null);

            Environment.SetEnvironmentVariable(
                "GOOGLE_APPLICATION_CREDENTIALS",
                Path.Combine(_env.ContentRootPath, "google-speech-key.json")
            );

            var client = TextToSpeechClient.Create();

            var response = await client.SynthesizeSpeechAsync(
                new SynthesisInput { Text = text },
                new VoiceSelectionParams
                {
                    LanguageCode = "ar-XA",
                    SsmlGender = SsmlVoiceGender.Female
                },
                new AudioConfig { AudioEncoding = AudioEncoding.Mp3 }
            );

            var fileName = $"{Guid.NewGuid()}.mp3";
            var folderPath = Path.Combine(_env.WebRootPath, "audios");

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var filePath = Path.Combine(folderPath, fileName);
            await File.WriteAllBytesAsync(filePath, response.AudioContent.ToByteArray());

            var audio = new TextToSpeechAudio
            {
                Text = text,
                AudioUrl = $"/audios/{fileName}"
            };

            _context.TextToSpeechAudios.Add(audio);
            await _context.SaveChangesAsync();

            return (true, "تم تحويل النص إلى صوت بنجاح", audio.AudioUrl);
        }
    }
}
