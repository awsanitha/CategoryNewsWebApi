using BLL.DTOs;
using BLL.Service;
using Microsoft.AspNetCore.Mvc;
using System;

namespace Applayer.Controllers
{
    [ApiController]
    public class NewsController : ControllerBase
    {
        [HttpGet]
        [Route("api/news")]
        public IActionResult AllNews()
        {
            try
            {
                var data = NewsService.Get();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("api/news/{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                var data = NewsService.Get(id);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("api/news/add")]
        public IActionResult Add([FromBody] NewsDTOs news)
        {
            try
            {
                var res = NewsService.Create(news);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
