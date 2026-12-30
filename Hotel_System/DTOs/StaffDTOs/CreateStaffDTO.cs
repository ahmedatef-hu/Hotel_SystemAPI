using Hotel_System.Models;
using System.ComponentModel.DataAnnotations;

namespace Hotel_System.DTOs.StaffDTOs
{
    public class CreateStaffDTO
    {
        public string Name { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; }
        public string? Phone;

        public int DepartmentId { get; set; }
    }
}
