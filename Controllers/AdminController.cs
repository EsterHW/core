using core.Models;
using core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace core.Controllers
{
    /// <summary>
    /// פעולות מנהל החנות. כל ה-controller מוגן בתפקיד <c>Admin</c> — ברמת המחלקה,
    /// כך שגם פעולות שיתווספו בעתיד יהיו מוגנות אוטומטית.
    /// </summary>
    [ApiController]
    [Route("[controller]")]
    [Authorize(Policy = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IUserService _users;
        private readonly IJwtTokenService _tokens;

        public AdminController(IUserService users, IJwtTokenService tokens)
        {
            _users = users;
            _tokens = tokens;
        }

        /// <summary>
        /// POST /Admin/IssueBadge — הנפקת כרטיס כניסה לעובד
        /// (מקביל ל-GenerateBadge בדמו).
        /// </summary>
        /// <param name="employee">למי להנפיק (<c>id</c>) ובאיזו רמה (<c>1/2</c>).</param>
        /// <returns>200 עם טוקן חדש, 400 לרמה שגויה, או 404 למשתמש לא קיים.</returns>
        [HttpPost("[action]")]
        [ProducesResponseType(typeof(TokenResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<TokenResponse> IssueBadge([FromBody] Employee employee)
        {
            // רמה חוקית היא 1 או 2 בלבד — מונע הנפקת "דרגה 99" בטעות
            if (employee.ClearanceLevel is < 1 or > 2)
                return BadRequest(new { error = "ClearanceLevel must be 1 or 2." });

            var user = _users.GetById(employee.Id);
            if (user is null)
                return NotFound(new { error = "User not found." });

            // ← התיקון המרכזי לעומת הדמו:
            // ה-claims נבנים מהמשתמש המאומת, ולא מהקלט (employee). לכן מי שמתאים
            // להיות Admin לא יכול "להזמין" לעצמו טוקן בדרגה גבוהה יותר משלו.
            var claims = AuthController.BuildClaims(user);

            return Ok(new TokenResponse { Token = _tokens.CreateToken(claims) });
        }
    }
}
