using BLL.DTOs;
using BLL.Service;
using Microsoft.AspNetCore.Mvc;

namespace Applayer.Controllers
{
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly CategoryService service;

        public CategoryController(CategoryService categoryService)
        {
            service = categoryService;
        }

        [HttpGet]
        [Route("api/category")]
        public IActionResult AllCategories()
        {
            try
            {
                var data = service.Get();
                return Ok(data);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("api/categories/{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                var data = service.Get(id);
                return Ok(data);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("api/categories/add")]
        public IActionResult Add(CategoryDTOs category)
        {
            try
            {
                var res = service.Create(category);
                return Ok(res);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
