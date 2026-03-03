using BLL.DTOs;
using BLL.Service;
using Microsoft.AspNetCore.Mvc;

namespace Applayer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly CategoryService _service;
        
        public CategoryController(CategoryService service)
        {
            _service = service;
        }
        
        [HttpGet]
        public IActionResult AllCategories()
        {
            try
            {
                var data = _service.Get();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                var data = _service.Get(id);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        
        [HttpPost("add")]
        public IActionResult Add(CategoryDTOs category)
        {
            try
            {
                var res = _service.Create(category);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
