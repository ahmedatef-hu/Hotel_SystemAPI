using System.ComponentModel.DataAnnotations;

namespace Hotel_System.Models
{
    public class Guest
    {
        public int Id { get; set; }
        [Required, MaxLength(100)]
        public string Name { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; }
        public List<Staff> Staffs { get; set; } = new List<Staff>();

        public Room? Room { get; set; }
    }
}
