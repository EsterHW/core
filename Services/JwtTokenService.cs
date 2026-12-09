using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace core.Services;

/// <summary>
/// מימוש <see cref="IJwtTokenService"/>: בניית טוקן חתום, ופרמטרי אימות תואמים.
/// <para>
/// רשום ב-DI כ-<c>Singleton</c>: ההגדרות נקראות פעם אחת, והמפתח נטען פעם אחת.
/// אותו מופע משמש גם ליצירת טוקן וגם להגדרת אימותו — כך אין סיכוי "שתי אמיתות".
/// </para>
/// </summary>
public class JwtTokenService : IJwtTokenService
{
    private readonly JwtSettings _settings;

    /// <summary>המפתח הסימטרי, מוכן לחתימה/אימות.</summary>
    private readonly SymmetricSecurityKey _key;

    /// <summary>
    /// טוען את ההגדרות ובודק שהן תקינות.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// אם <c>Jwt:Key</c> חסר או קצר מ-32 תווים — כשל "fail-fast" בזמן עלייה,
    /// במקום כשל שקט בזמן בקשה.
    /// </exception>
    public JwtTokenService(IOptions<JwtSettings> settings)
    {
        _settings = settings.Value;

        if (string.IsNullOrWhiteSpace(_settings.Key) || _settings.Key.Length < 32)
        {
            throw new InvalidOperationException(
                "Jwt:Key must be configured and at least 32 characters long.");
        }

        _key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Key));
    }

    /// <inheritdoc/>
    /// <remarks>
    /// ה-claims הסטנדרטיים נקבעים כאן:
    /// <c>iss</c> = Issuer, <c>aud</c> = Audience,
    /// <c>exp</c> = <c>UtcNow + ExpiryDays</c>.
    /// תמיד <c>UtcNow</c> (ולא <c>Now</c>) — כדי לא להיות תלוי באזור הזמן של השרת.
    /// </remarks>
    public string CreateToken(IEnumerable<Claim> claims)
    {
        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddDays(_settings.ExpiryDays),
            signingCredentials: new SigningCredentials(_key, SecurityAlgorithms.HmacSha256));

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    /// <inheritdoc/>
    /// <remarks>
    /// <b>ClockSkew.Zero</b> — ברירת המחדל היא 5 דקות "חסד" אחרי <c>exp</c>.
    /// אפס מבטל זאת: טוקן שפג — נדחה מיד. מתאים למערכת אבטחה.
    /// </remarks>
    public TokenValidationParameters GetValidationParameters() => new()
    {
        ValidIssuer = _settings.Issuer,
        ValidAudience = _settings.Audience,
        IssuerSigningKey = _key,
        ClockSkew = TimeSpan.Zero,
        NameClaimType = "name"
    };
}
