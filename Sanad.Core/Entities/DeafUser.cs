using Khazen.Domain.Entities.UsersModule;

namespace Sanad.Core.Entities
{
    public class DeafUser
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public string? DisabilityLevel { get; set; }
    }
}
