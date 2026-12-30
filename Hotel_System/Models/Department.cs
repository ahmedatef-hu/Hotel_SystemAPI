using System.ComponentModel.DataAnnotations;

namespace Hotel_System.Models
{
    public class Department
    {
        public int Id { get; set; }
        [Required, MaxLength(50)]
        public string Name { get; set; }
        public string? Description { get; set; }
        public List<Staff> Staffs { get; set; } = new List<Staff>();

    }
}
