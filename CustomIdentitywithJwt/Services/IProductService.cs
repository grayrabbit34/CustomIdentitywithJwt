using System;
using CustomIdentitywithJwt.Dtos;

namespace CustomIdentitywithJwt.Services
{
	public interface IProductService
	{
		void AddProduct(ProductAddDto product);
	}
}

