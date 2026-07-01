using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sanad.BLL.Interfaces
{
    public interface ITextToSpeechService
    {
        Task<(bool success, string message, string? audioUrl)> ConvertAsync(string text);
    }
}
