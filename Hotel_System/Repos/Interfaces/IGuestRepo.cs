using Hotel_System.DTOs.GuestDTOs;
using Hotel_System.DTOs.RoomDTOs;
using Hotel_System.Models;

namespace Hotel_System.Repos.Interfaces
{
    public interface IGuestRepo : IGenericRepo<Guest>
    {
        Task AddWithRoom(Guest guest, List<int> staffIDs, CreateRoomDTO? roomDTO);
        Task<List<Guest>> GetAllWithDetails();
        Task Update(int Id, CreateGuestDTO dto);
    }
}
