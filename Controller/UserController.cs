using Common.Entities;
using Common.Interfaces;

namespace Controller
{
    public class UserController : IUserController
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        public Task<List<User>> GetAllUsers()
        {
            return this._userService.GetAllUsersAsync();
        }
    }
}
