using BLL.DTOs;
using BLL.Service;
using Microsoft.AspNetCore.Mvc;
using System;

namespace Applayer.Controllers
{
    [ApiController]
    public class CategoryController : ControllerBase
    {
        [HttpGet]
        [Route("api/category")]
        public IActionResult AllCategories()
        {
            try
            {
                var data = CategoryService.Get();
                return Ok(data);
            }
            catch (Exception ex)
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
                var data = CategoryService.Get(id);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("api/categories/add")]
        public IActionResult Add([FromBody] CategoryDTOs category)
        {
            try
            {
                var res = CategoryService.Create(category);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
