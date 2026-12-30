using System.ComponentModel.DataAnnotations;

namespace Hotel_System.DTOs.RoomDTOs
{
    public class GetRoomDTO
    {
        public int Id { get; set; }
        public string RoomNumber { get; set; }
        public string Type { get; set; }
    }
}
