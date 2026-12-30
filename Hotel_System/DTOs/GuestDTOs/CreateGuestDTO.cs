using Hotel_System.DTOs.RoomDTOs;
using Hotel_System.Models;
using System.ComponentModel.DataAnnotations;

namespace Hotel_System.DTOs.GuestDTOs
{
    public class CreateGuestDTO
    {
        [Required, MaxLength(100)]
        public string Name { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; }
        public List<int> StaffIDs { get; set; } = new List<int>();

        public CreateRoomDTO? Room { get; set; }
    }
}
