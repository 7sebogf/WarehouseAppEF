using System;
using System.ComponentModel.DataAnnotations;

namespace WarehouseAppEF.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Login { get; set; } = "";

        [Required]
        [MaxLength(100)]
        public string Password { get; set; } = "";

        [Required]
        [MaxLength(200)]
        public string FullName { get; set; } = "";

        [MaxLength(50)]
        public string Role { get; set; } = "User";

        public int Points { get; set; }
        public bool IsSubscribedToAI { get; set; }

        [MaxLength(100)]
        public string Email { get; set; } = "";

        [MaxLength(50)]
        public string Phone { get; set; } = "";

        [MaxLength(10)]
        public string Gender { get; set; } = "";

        public DateTime? BirthDate { get; set; }
        public string Address { get; set; } = "";
        public string City { get; set; } = "";
        public DateTime RegistrationDate { get; set; } = DateTime.Now;
    }
}