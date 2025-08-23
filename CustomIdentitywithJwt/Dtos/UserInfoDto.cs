using System;
using CustomIdentitywithJwt.Entities;

namespace CustomIdentitywithJwt.Dtos
{
	public class UserInfoDto
	{
		public int Id { get; set; }
		public string Email { get; set; }
		public UserType UserType { get; set; }
	}
}

