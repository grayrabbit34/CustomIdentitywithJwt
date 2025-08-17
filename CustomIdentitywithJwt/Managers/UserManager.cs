using CustomIdentitywithJwt.Context;
using CustomIdentitywithJwt.Dtos;
using CustomIdentitywithJwt.Entities;
using CustomIdentitywithJwt.Services;
using CustomIdentitywithJwt.Types;

namespace CustomIdentitywithJwt.Managers
{
    public class UserManager : IUserService
	{
        private readonly CustomIdentityDbContext _context;

        public UserManager(CustomIdentityDbContext context)
        {
            _context = context;
        }

        public async Task<ServiceMessage> AddUser(UserAddDto user)
        {
            var userEntity = new UserEntity
            {
                Email = user.Email,
                Password = user.Password
            };
            _context.Users.Add(userEntity);
            _context.SaveChanges();

            return new ServiceMessage
            {
                IsSucceed = true,
                Message = "Kullanıcı kayde gerçekleşti."
            };
        }   
    }
}

