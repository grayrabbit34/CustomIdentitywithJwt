using System;
namespace CustomIdentitywithJwt.Entities
{
	public class UserEntity :BaseEntity
	{
		public string Email { get; set; }
		public string Password { get; set; }

		public UserType UserType { get; set; }

	}
	//seçenekler sabitse string olması halinde oluşabilecek hata ihtimalini ortadan kaldırmak için enum kullanıyoruz
	public enum UserType
	{
		User, Admin
	}
}

