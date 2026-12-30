using Hotel_System.DTOs.DepartmentDTOs;
using Hotel_System.Models;
using Hotel_System.Repos.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Hotel_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class departmentsController : ControllerBase
    {
        private IGenericRepo<Department> departmentRepo;

        public departmentsController(IGenericRepo<Department> departmentRepo)
        {
            this.departmentRepo = departmentRepo;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateDepartmentDTO dto)
        {
            var department = new Department
            {
                Description = dto.Description,
                Name = dto.Name,
            };

            await departmentRepo.Add(department);
            await departmentRepo.SaveChanges();

            return Created();
        }
    }
}
