using System;
using CustomIdentitywithJwt.Entities;
using Microsoft.EntityFrameworkCore;

namespace CustomIdentitywithJwt.Context
{
	public class CustomIdentityDbContext :DbContext
	{
		public CustomIdentityDbContext(DbContextOptions<CustomIdentityDbContext> options) : base (options)
		{
		}



		public DbSet<UserEntity> Users { get; set; }

	}
}

