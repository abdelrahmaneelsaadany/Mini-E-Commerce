using Mini_E_Commerce.DTO;
using Mini_E_Commerce.Repository;

namespace Mini_E_Commerce.Service
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
        {
            var usersFromDB = await _userRepository.GetAllUsersAsync();
            if (!usersFromDB.Any()) throw new Exception("There Is No Users Found ");

            return usersFromDB.Select(x => new UserDto
            {
                Id = x.Id,
                FullName = x.FullName,
                Email = x.Email,
                RegisterTime = x.CreatedAt,
                Role = x.Role,
            }).ToList();

        }
        public async Task<UserDto> GetUserByIdAsync(int id)
        {
            var userFromDB = await _userRepository.GetUserByIdAsync(id);
            if (userFromDB is null) throw new Exception($"This user with this {id} Not Found.");
            return new UserDto
            {
                Id = userFromDB.Id,
                FullName = userFromDB.FullName,
                Email = userFromDB.Email,
                RegisterTime = userFromDB.CreatedAt,
                Role = userFromDB.Role,
            };
        }
        public async Task<UserDto> UpdateUserAsync(int id, UpdateUserDto dto)
        {
            var userFromDB = await _userRepository.GetUserByIdAsync(id);
            if (userFromDB is null) throw new Exception($"This user with this {id} Not Found.");

            userFromDB.FullName = dto.FullName;
            userFromDB.Email = dto.Email;
            await _userRepository.UpdateUserAsync(userFromDB);

            return new UserDto
            {
                Id = userFromDB.Id,
                FullName = userFromDB.FullName,
                Email = userFromDB.Email,
                RegisterTime = userFromDB.CreatedAt,
                Role = userFromDB.Role,
            };
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            var userFromDB = await _userRepository.GetUserByIdAsync(id);
            if (userFromDB is null) throw new Exception($"This user with this {id} Not Found.");

            await _userRepository.DeleteUserAsync(id);
            return true;
        }
    }
}
