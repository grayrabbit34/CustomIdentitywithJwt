using System;
using CustomIdentitywithJwt.Dtos;

namespace CustomIdentitywithJwt.Services
{
	public interface IUserServiceV2
	{
		void AddUser(UserAddDto user);

		void DeleteUser(int id);
		 
	}
}

