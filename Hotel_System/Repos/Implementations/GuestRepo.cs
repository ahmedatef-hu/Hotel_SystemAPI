using Hotel_System.Data;
using Hotel_System.DTOs.GuestDTOs;
using Hotel_System.DTOs.RoomDTOs;
using Hotel_System.Models;
using Hotel_System.Repos.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Hotel_System.Repos.Implementations
{
    public class GuestRepo : GenericRepo<Guest>, IGuestRepo
    {
        private AppDBContext context;
        public GuestRepo(AppDBContext context) : base(context)
        {
            this.context = context;
        }

        public async Task AddWithRoom(Guest guest, List<int> staffIDs, CreateRoomDTO? roomDTO)
        {
            var IDs = staffIDs.Distinct().ToList();
            var staffs = await context.Staffs
                .Where(c => IDs.Contains(c.Id))
                .ToListAsync();

            if(staffs.Count() != IDs.Count())
                throw new Exception("Invalid Staff IDs.");

            if(roomDTO != null)
            {
                bool existRoom = await context.Rooms
                    .AnyAsync(r => r.RoomNumber == roomDTO.RoomNumber);

                if(existRoom)
                    throw new Exception("Room number already exists.");

                guest.Room = new Room
                {
                    RoomNumber = roomDTO.RoomNumber,
                    Type = roomDTO.Type,
                };
            }

            await context.Guests.AddAsync(guest);
            await context.SaveChangesAsync();
        }

        public async Task<List<Guest>> GetAllWithDetails()
        {
            return await context.Guests
                .Include(c => c.Staffs)
                .Include(c => c.Room)
                .ToListAsync();
        }

        public async Task Update(int Id, CreateGuestDTO dto)
        {
            var guest = await context.Guests
                .Include(c => c.Room)
                .Include(c => c.Staffs)
                .FirstOrDefaultAsync(c => c.Id == Id);

            if (guest == null)
                throw new Exception("Guest Not Found");

            var IDs = dto.StaffIDs.Distinct().ToList();
            var staff = await context.Staffs
                .Where(c => IDs.Contains(c.Id))
                .ToListAsync();
            guest.Name = dto.Name;
            guest.Email = dto.Email;
            guest.Staffs = staff;


            if (dto.Room != null)
            {
                bool existRoom = await context.Rooms
                    .AnyAsync(r => r.RoomNumber == dto.Room.RoomNumber);

                if (existRoom)
                    throw new Exception("Room number already exists.");

                if(guest.Room == null)
                {
                    guest.Room = new Room
                    {
                        RoomNumber = dto.Room.RoomNumber,
                        Type = dto.Room.Type,
                    };
                }
                else
                {
                    guest.Room.Type = dto.Room.Type;
                    guest.Room.RoomNumber = dto.Room.RoomNumber;
                }
            }

            context.Guests.Update(guest);
            await context.SaveChangesAsync();


            }

    }
}
