using Hotel_System.DTOs.GuestDTOs;
using Hotel_System.DTOs.RoomDTOs;
using Hotel_System.DTOs.StaffDTOs;
using Hotel_System.Models;
using Hotel_System.Repos.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Hotel_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class guestsController : ControllerBase
    {               
        private IGuestRepo repo;

        public guestsController(IGuestRepo repo)
        {
            this.repo = repo;
        }

        [HttpPost]
        public async Task<IActionResult> CreateGuest(CreateGuestDTO dto)
        {
            var guestDto = new Guest
            {
                Email = dto.Email,
                Name = dto.Name,
            };

            await repo.AddWithRoom(guestDto, dto.StaffIDs, dto.Room);
            await repo.SaveChanges();

            return Created();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllGuests()
        {
            var guests = await repo.GetAllWithDetails();

            var guestsDTO = guests.Select(g => new GetGuestDTO
            {
                Id = g.Id,
                Name = g.Name,
                Email = g.Email,

                Staffs = g.Staffs.Select(s => new GetStaffDTO
                {
                    Id = s.Id,
                    Email = s.Email,
                    Name = s.Name,
                    Phone = s.Phone,
                    DepartmentId = s.DepartmentId,
                }).ToList(),

                Room = g.Room == null ? null : new GetRoomDTO
                {
                    Id = g.Room.Id,
                    RoomNumber = g.Room.RoomNumber,
                    Type = g.Room.Type,
                }

                
            });

            return Ok(guestsDTO);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateGuest(int id, CreateGuestDTO dto)
        {
            await repo.Update(id, dto);
            await repo.SaveChanges();

            return Ok(dto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var guest = await repo.GetById(id);
            if (guest == null)
            {
                return NotFound();
            }
            await repo.Delete(guest);
            await repo.SaveChanges();

            return NoContent();
        }
    }
}
