using static BoookingSystemLibrary.Enums.Enums;

namespace BoookingSystemLibrary.Models.AuditLog
{
    public class AuditLog : BaseEntity.BaseEntity
    {
        public  int UserId { get; set; }
        public AuditingAction ActionType { get; set; }
        public string EntityName { get; set; }
        public int EntityId { get; set; }
        public DateTime PerformedAt { get; set; }
        public string? Details { get; set; }
        public User.User? User { get; set; }
    }
}