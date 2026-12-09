using System.Security.Claims;
using core.Models;
using core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace core.Controllers
{
    /// <summary>
    /// נקודות הכניסה לחנות: התחברות (מנפיקה טוקן) ושתי נקודות מוגנות בדוגמה.
    /// <para>
    /// <b>הזרימה:</b> <see cref="Login"/> מחזיר טוקן → הלקוח שולח אותו בכל בקשה
    /// בכותרת <c>Authorization: Bearer {token}</c> → ה-middleware מאמת אותו →
    /// ה-policies של ההרשאה מחליטים אם הפעולה מותרת.
    /// </para>
    /// </summary>
    [ApiController]
    [Route("[controller]")]
    public class AuthController : ControllerBase
    {
        /// <summary>
        /// שם ה-claim של התפקיד (<c>type</c>). הערך: <c>Admin</c> או <c>Employee</c>.
        /// </summary>
        /// <remarks>
        /// <b>חשוב:</b> הקבוע הזה הוא <i>הקשר</i> בין ה-controller ל-policies
        /// ב-<c>Program.cs</c>. אם משנים אותו כאן — לשנות גם שם, אחרת ההרשאות
        /// יפסיקו לעבוד בשקט.
        /// </remarks>
        public const string RoleClaim = "type";

        /// <summary>שם ה-claim של רמת ההרשאה (<c>ClearanceLevel</c>): <c>"1"</c> או <c>"2"</c>.</summary>
        public const string ClearanceClaim = "ClearanceLevel";

        private readonly IUserService _users;
        private readonly IJwtTokenService _tokens;

        public AuthController(IUserService users, IJwtTokenService tokens)
        {
            _users = users;
            _tokens = tokens;
        }

        /// <summary>POST /Auth/Login — התחברות עם שם משתמש וסיסמה; מחזיר JWT.</summary>
        /// <param name="request">שם משתמש וסיסמה.</param>
        /// <returns>200 עם הטוקן, או 401 אם הפרטים שגויים.</returns>
        [HttpPost("[action]")]
        [ProducesResponseType(typeof(TokenResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public ActionResult<TokenResponse> Login([FromBody] LoginRequest request)
        {
            var user = _users.Authenticate(request.Username, request.Password);

            // 401 גם כשהשם לא קיים וגם כשהסיסמה שגויה — בלי לחשוף מה מהם
            if (user is null)
                return Unauthorized();

            var token = _tokens.CreateToken(BuildClaims(user));

            return Ok(new TokenResponse { Token = token });
        }

        /// <summary>
        /// GET /Auth/AccessStore — "כניסה לחנות" (מקביל ל-AccessPublicFiles בדמו).
        /// </summary>
        /// <remarks>נדרש טוקן ברמת הרשאה 1 <b>או</b> 2.</remarks>
        [HttpGet("[action]")]
        [Authorize(Policy = "ClearanceLevel1")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public ActionResult AccessStore() =>
            Ok(new { message = "Store accessed." });

        /// <summary>
        /// GET /Auth/AccessBackOffice — גישה למידע ניהולי (מקביל ל-AccessClassifiedFiles).
        /// </summary>
        /// <remarks>נדרש טוקן ברמת הרשאה 2 בלבד.</remarks>
        [HttpGet("[action]")]
        [Authorize(Policy = "ClearanceLevel2")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public ActionResult AccessBackOffice() =>
            Ok(new { message = "Back office accessed." });

        /// <summary>
        /// בונה את רשימת ה-claims שתכנס ל-Payload של הטוקן.
        /// </summary>
        /// <remarks>
        /// ה-claims נבנים <b>מהמשתמש המאומת</b> בלבד — לא מקלט הבקשה.
        /// זה מה שמונע זיוף הרשאה: הלקוח לא שולח את התפקיד או רמת ההרשאה.
        /// </remarks>
        internal static IEnumerable<Claim> BuildClaims(StoredUser user) => new List<Claim>
        {
            new(RoleClaim, user.Role),                            // type = Admin | Employee
            new(ClearanceClaim, user.ClearanceLevel.ToString()),  // ClearanceLevel = "1" | "2"
            new(ClaimTypes.NameIdentifier, user.Id),              // מזהה המשתמש
            new("name", user.Username)                            // שם לתצוגה
        };
    }
}
