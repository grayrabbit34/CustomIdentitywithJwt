using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CustomIdentitywithJwt.Entities;
using Microsoft.IdentityModel.Tokens;

namespace CustomIdentitywithJwt.Jwt
{

	//nesneye göre metod değişkenlik göstermiyorsa matematik işlemleri (toplama çıkarma gibi) o zaman statik metot kullanıyoruz
	public static class JwtHelper
	{
		public static string GenerateJwt(JwtInfo jwtInfo)
		{
			var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtInfo.SecretKey));

			var credientals = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);
			var claims = new[]
			{
				new Claim("Id",jwtInfo.Id.ToString()),
				new Claim("Email", jwtInfo.Email),
				new Claim("UserType", jwtInfo.UserType.ToString()),
                new Claim(ClaimTypes.Role, jwtInfo.UserType.ToString())

            };

			var expireTime = DateTime.Now.AddMinutes(jwtInfo.ExpireMinutes);

			var tokenDescriptor = new JwtSecurityToken(jwtInfo.Issuer, jwtInfo.Audience, claims, null, expireTime, credientals);

			var token = new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);

			return token; 
		}
	}
}

