using BLL.DTOs;
using BLL.Service;
using Microsoft.AspNetCore.Mvc;

namespace Applayer.Controllers
{
    [ApiController]
    public class NewsController : ControllerBase
    {
        private readonly NewsService service;

        public NewsController(NewsService newsService)
        {
            service = newsService;
        }

        [HttpGet]
        [Route("api/news")]
        public IActionResult AllNews()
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
        [Route("api/news/{id}")]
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
        [Route("api/news/add")]
        public IActionResult Add(NewsDTOs news)
        {
            try
            {
                var res = service.Create(news);
                return Ok(res);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
