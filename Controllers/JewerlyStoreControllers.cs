
using Microsoft.AspNetCore.Mvc;
using core;
using core.Services;

namespace core.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class JewerlyStoreController : ControllerBase
    {
        private readonly IJewerlyStoreService _service;

        public JewerlyStoreController(IJewerlyStoreService service)
        {
            _service = service;
        }

        // GET - הצגת כל התכשיטים
        [HttpGet]
        public ActionResult<IEnumerable<JewerlyStore>> Get()
        {
            return Ok(_service.GetAll());
        }

        // GET - הצגת תכשיט לפי מזהה
        [HttpGet("{id:int}")]
        public ActionResult<JewerlyStore> GetById(int id)
        {
            var item = _service.GetById(id);

            if (item == null)
                return NotFound();

            return Ok(item);
        }

        // POST - הוספת תכשיט
        [HttpPost]
        public ActionResult<JewerlyStore> Post(JewerlyStore item)
        {
            var created = _service.Add(item);

            return CreatedAtAction(
                nameof(GetById),
                new { id = created.Id },
                created
            );
        }

        // PUT - עדכון תכשיט קיים
        [HttpPut("{id:int}")]
        public ActionResult<JewerlyStore> Put(
            int id,
            JewerlyStore updatedItem)
        {
            var item = _service.Update(id, updatedItem);

            if (item == null)
                return NotFound();

            return Ok(item);
        }

        // DELETE - מחיקת תכשיט
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var deleted = _service.Delete(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
