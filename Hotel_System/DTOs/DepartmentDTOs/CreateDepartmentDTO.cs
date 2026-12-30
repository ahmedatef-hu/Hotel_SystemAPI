using System.ComponentModel.DataAnnotations;

namespace Hotel_System.DTOs.DepartmentDTOs
{
    public class CreateDepartmentDTO
    {
        [Required, MaxLength(50)]
        public string Name { get; set; }
        public string? Description { get; set; }
    }
}
