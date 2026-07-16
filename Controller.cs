using Microsoft.AspNetCore.Mvc;
using CatalogApi.Model;

namespace CatalogApi.Controllers
{
    [ApiController]
    [Route("/[Controller]")]
    public class MediaController(CatalogContext context) : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            try
            {
                return Ok(context.GetAll());
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                var item = context.GetById(id);
                return item != null ? Ok(item) : NotFound();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        public IActionResult Post(MediaItem newItem)
        {
            try
            {
                var created = context.Add(newItem.Title, newItem.Author, newItem.Year, newItem.Genre);
                return Ok(created);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}