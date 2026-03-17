using BLL.DTOs;
using BLL.Service;
using Microsoft.AspNetCore.Mvc;

namespace Applayer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NewsController : ControllerBase
    {
        private readonly NewsService _service;

        public NewsController(NewsService service)
        {
            _service = service;
        }

        [HttpGet]
        [Route("/api/news")]
        public IActionResult AllNews()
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

        [HttpGet]
        [Route("/api/news/{id}")]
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

        [HttpPost]
        [Route("/api/news/add")]
        public IActionResult Add(NewsDTOs news)
        {
            try
            {
                var res = _service.Create(news);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
