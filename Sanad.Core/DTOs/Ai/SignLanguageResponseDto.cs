using System.Text.Json.Serialization;

namespace Sanad.Core.DTOs.Ai
{
    public class SignLanguageResponseDto
    {
        [JsonPropertyName("sentence")]
        public string Sentence { get; set; } = string.Empty;

        [JsonPropertyName("words")]
        public List<string> Words { get; set; } = new();

        [JsonPropertyName("text_direction")]
        public string TextDirection { get; set; } = string.Empty;

        [JsonPropertyName("language")]
        public string Language { get; set; } = string.Empty;

        [JsonPropertyName("n_frames")]
        public int TotalFrames { get; set; }

        [JsonPropertyName("n_valid_pose_frames")]
        public int ValidPoseFrames { get; set; }
    }
}
