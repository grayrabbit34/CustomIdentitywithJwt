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

		public DbSet<ProductEntity> Products { get; set; }

	}
}

/*
 * 
 * 
"eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJJZCI6IjEiLCJFbWFpbCI6ImJ1cmFrQGV4YW1wbGUuY29tIiwiVXNlclR5cGUiOiJVc2VyIiwiaHR0cDovL3NjaGVtYXMubWljcm9zb2Z0LmNvbS93cy8yMDA4LzA2L2lkZW50aXR5L2NsYWltcy9yb2xlIjoiVXNlciIsImV4cCI6MTc1NTk1NjEzMywiaXNzIjoiQ29ob3J0OUN1c3RvbUlkZW50aXR5IiwiYXVkIjoiaHR0cHM6Ly9sb2NhbGhvc3Q6NTAwMSJ9.XXDUhUCld2qNe3ltSQR4cXjdYPi0DsgVkvZF36gahX4"

*/