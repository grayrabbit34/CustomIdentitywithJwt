using System;
using CustomIdentitywithJwt.Dtos;
using CustomIdentitywithJwt.Types;

namespace CustomIdentitywithJwt.Services
{
	public interface IUserService
	{

		//asenchron tipte bir metot
		Task<ServiceMessage> AddUser(UserAddDto user);
		//service message diye bi class açarak bool + string geri döneceğim
		Task<ServiceMessage<UserInfoDto>> LoginUser(LoginUserDto user);


	}
}

