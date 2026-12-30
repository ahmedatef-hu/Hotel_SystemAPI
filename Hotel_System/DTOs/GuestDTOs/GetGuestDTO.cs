using Hotel_System.DTOs.RoomDTOs;
using Hotel_System.DTOs.StaffDTOs;
using Hotel_System.Models;
using System.ComponentModel.DataAnnotations;

namespace Hotel_System.DTOs.GuestDTOs
{
    public class GetGuestDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public List<GetStaffDTO> Staffs { get; set; } = new List<GetStaffDTO>();

        public GetRoomDTO? Room { get; set; }
    }
}
