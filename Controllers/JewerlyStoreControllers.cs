using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using core;
using core.Services;

namespace core.Controllers
{
    /// <summary>
    /// API לניהול קטלוג התכשיטים.
    /// <para>כל הנקודות מוגנות בטוקן JWT ברמת הרשאה 1 (מכירה) או 2 (ניהול).</para>
    /// <para>
    /// <b>קודי תשובה:</b> 200 (קריאה תקינה), 201 (יצירה), 204 (מחיקה), 400 (קלט לא תקין),
    /// 401 (בלי טוקן), 403 (טוקן בלי הרשאה), 404 (לא קיים).
    /// </para>
    /// </summary>
    [ApiController]
    [Route("[controller]")]
    [Authorize(Policy = "ClearanceLevel1")]
    public class JewerlyStoreController : ControllerBase
    {
        private readonly IJewerlyStoreService _service;

        /// <summary>ה-controller מקבל את השירות בהזרקה — לא יוצר אותו בעצמו.</summary>
        public JewerlyStoreController(IJewerlyStoreService service)
        {
            _service = service;
        }

        /// <summary>GET /JewerlyStore — מחזיר את כל התכשיטים.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<JewerlyStore>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public ActionResult<IEnumerable<JewerlyStore>> Get()
        {
            return Ok(_service.GetAll());
        }

        /// <summary>GET /JewerlyStore/{id} — מחזיר תכשיט בודד לפי מזהה.</summary>
        /// <returns>200 עם התכשיט, או 404 אם המזהה לא קיים.</returns>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(JewerlyStore), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<JewerlyStore> GetById(int id)
        {
            var item = _service.GetById(id);

            if (item == null)
                return NotFound();

            return Ok(item);
        }

        /// <summary>POST /JewerlyStore — מוסיף תכשיט חדש.</summary>
        /// <returns>
        /// 201 Created עם התכשיט (כולל המזהה שהוקצה) וכותרת <c>Location</c>
        /// שמפנה ל-<see cref="GetById"/>, כדי שהלקוח יוכל לקרוא את המשאב החדש.
        /// </returns>
        [HttpPost]
        [ProducesResponseType(typeof(JewerlyStore), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<JewerlyStore> Post(JewerlyStore item)
        {
            var created = _service.Add(item);

            return CreatedAtAction(
                nameof(GetById),
                new { id = created.Id },
                created
            );
        }

        /// <summary>PUT /JewerlyStore/{id} — מעדכן מחיר ותיאור של תכשיט קיים.</summary>
        /// <returns>200 עם התכשיט המעודכן, או 404 אם המזהה לא קיים.</returns>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(JewerlyStore), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<JewerlyStore> Put(
            int id,
            JewerlyStore updatedItem)
        {
            var item = _service.Update(id, updatedItem);

            if (item == null)
                return NotFound();

            return Ok(item);
        }

        /// <summary>DELETE /JewerlyStore/{id} — מוחק תכשיט.</summary>
        /// <returns>204 No Content אם נמחק, או 404 אם המזהה לא קיים.</returns>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Delete(int id)
        {
            var deleted = _service.Delete(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
