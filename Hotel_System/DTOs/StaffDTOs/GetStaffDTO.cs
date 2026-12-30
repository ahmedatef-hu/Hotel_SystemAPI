using Hotel_System.Models;
using System.ComponentModel.DataAnnotations;

namespace Hotel_System.DTOs.StaffDTOs
{
    public class GetStaffDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string? Phone;

        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
    }
}
