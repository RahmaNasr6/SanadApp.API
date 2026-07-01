using FirebaseAdmin.Messaging;
using Sanad.BLL.Interfaces;

namespace Sanad.BLL.Services
{
    public class NotificationService : INotificationService
    {
        public async Task SendPostNotificationAsync(
            string title,
            string body,
            string postId)
        {
            var message = new Message
            {
                Topic = "all_users",

                Notification = new Notification
                {
                    Title = title,
                    Body = body
                },

                Data = new Dictionary<string, string>
                {
                    { "type", "post" },
                    { "postId", postId }
                }
            };

            try
            {
                var result = await FirebaseMessaging
                                .DefaultInstance
                                .SendAsync(message);

                Console.WriteLine(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine($"Firebase Error: {ex}");
            }
        }
    }
}