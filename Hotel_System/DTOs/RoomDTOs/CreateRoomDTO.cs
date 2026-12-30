using System.ComponentModel.DataAnnotations;

namespace Hotel_System.DTOs.RoomDTOs
{
    public class CreateRoomDTO
    {
        [Required]
        public string RoomNumber { get; set; }
        [Required, MaxLength(50)]
        public string Type { get; set; }

    }
}
