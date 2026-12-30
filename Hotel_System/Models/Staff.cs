using System.ComponentModel.DataAnnotations;

namespace Hotel_System.Models
{
    public class Staff
    {
        public int Id { get; set; }
        [Required, MaxLength(100)]
        public string Name { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; }
        public string? Phone {  get; set; }

        public List<Guest> Guests { get; set; } = new List<Guest>();

        public Department Department { get; set; }
        public int DepartmentId { get; set; }
    }
}
