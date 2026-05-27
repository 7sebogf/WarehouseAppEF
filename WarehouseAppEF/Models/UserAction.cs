using System;

namespace WarehouseAppEF.Models
{
    public class UserAction
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public string ActionType { get; set; } = "";
        public string Details { get; set; } = "";
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public virtual User User { get; set; }
    }
}