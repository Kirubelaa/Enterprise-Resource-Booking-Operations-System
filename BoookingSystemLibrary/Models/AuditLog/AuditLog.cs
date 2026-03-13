namespace BoookingSystemLibrary.Models.AuditLog
{
    public class AuditLog
    {
        public int UserId { get; set; }
        public string ActionType { get; set; }
        public string EntityName { get; set; }
        public int EntityId { get; set; }
        public DateTime Timestamp { get; set; }
        public string Details { get; set; }
        public User.User User { get; set; }
    }
}