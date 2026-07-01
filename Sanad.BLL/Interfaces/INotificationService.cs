using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sanad.BLL.Interfaces
{
    public interface INotificationService
    {
        Task SendPostNotificationAsync(
            string title,
            string body,
            string postId);
    }
}
