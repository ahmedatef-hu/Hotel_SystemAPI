using Hotel_System.DTOs.StaffDTOs;
using Hotel_System.Models;
using Hotel_System.Repos.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Hotel_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class staffController : ControllerBase
    {
        private IGenericRepo<Staff> staffRepo;
        private IGenericRepo<Department> departmentRepo;

        public staffController(
            IGenericRepo<Staff> staffRepo,
            IGenericRepo<Department> departmentRepo)
        {
            this.staffRepo = staffRepo;
            this.departmentRepo = departmentRepo;
        }

        [HttpPost]
        public async Task<IActionResult> CreateStaff(CreateStaffDTO dto)
        {
            var department = await departmentRepo.GetById(dto.DepartmentId);

            if(department == null)
            {
                return BadRequest("Department Not Found");
            }
            var staff = new Staff
            {
                Name = dto.Name,
                Phone = dto.Phone,
                Email = dto.Email,
                DepartmentId = dto.DepartmentId,
            };
            await staffRepo.Add(staff);
            await staffRepo.SaveChanges();

            return Created();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var staff = await staffRepo.GetById(id);

            if (staff == null)
            {
                return NotFound("Staff Not Found");
            }
            var department = await departmentRepo.GetById(staff.DepartmentId);

            var newStaff = new GetStaffDTO
            {
                DepartmentId = staff.DepartmentId,
                DepartmentName = department.Name,
                Name = staff.Name,
                Phone = staff.Phone,
                Email = staff.Email,
                Id = staff.Id
            };

            return Ok(newStaff);

            

        }
    }
}
