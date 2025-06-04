using ExpenseTrackerAPI.DTO;
using ExpenseTrackerAPI.IRepositories;
using ExpenseTrackerAPI.IServices;
using ExpenseTrackerAPI.Models;

namespace ExpenseTrackerAPI.Services
{
    public class UserServices : IUserServices
    {
        private readonly IUserRepository _userRepository;

        public UserServices(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public IEnumerable<UserDTO> GetAll()
        {
            var users = _userRepository.GetAll();

            return users.Select(user => new UserDTO
            {
                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                Created = user.Created,
                Updated = user.Updated
            });
        }

        public UserDTO? GetById(Guid id)
        {
            var user = _userRepository.GetById(id);

            if (user == null) throw new Exception("User not found");

            return new UserDTO
            {
                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                Created = user.Created,
                Updated = user.Updated
            };
        }

        public UserDTO? Create(UserCreateDTO userDTO)
        {
            var hashedPassword = PasswordHasher.HashPassword(userDTO.Password);
            var user = new User
            {
                UserName = userDTO.UserName,
                Email = userDTO.Email,
                Password = hashedPassword
            };

            var isSuccess = _userRepository.Create(user);
            if (!isSuccess) throw new Exception("Failed to create user.");

            var createdUser = _userRepository.GetById(user.Id);
            if (createdUser == null) throw new Exception("Created user is not found.");

            return new UserDTO
            {
                Id = createdUser.Id,
                UserName = createdUser.UserName,
                Email = createdUser.Email,
                Created = createdUser.Created,
                Updated = createdUser.Updated
            };
        }

        public UserDTO? Update(UserUpdateDTO userDTO)
        {
            var user = _userRepository.GetById(userDTO.Id);
            if (user == null) throw new Exception("User not found");

            if (!string.IsNullOrEmpty(userDTO.UserName)) user.UserName = userDTO.UserName;
            if (!string.IsNullOrEmpty(userDTO.Email)) user.Email = userDTO.Email;
            if (!string.IsNullOrEmpty(userDTO.Password))
            {
                var hashedPassword = PasswordHasher.HashPassword(userDTO.Password);
                user.Password = hashedPassword;
            }

            user.Updated = DateTime.Now;

            var isSuccess = _userRepository.Update(user);
            if (!isSuccess) throw new Exception("Failed to update user.");

            var updatedUser = _userRepository.GetById(user.Id);
            if (updatedUser == null) throw new Exception("Updated user is not found.");

            return new UserDTO
            {
                Id = updatedUser.Id,
                UserName = updatedUser.UserName,
                Email = updatedUser.Email,
                Created = updatedUser.Created,
                Updated = updatedUser.Updated
            };
        }

        public void Delete(Guid id)
        {
            var user = _userRepository.GetById(id);
            if (user == null) throw new Exception("User not found");

            _userRepository.Delete(user);
        }

        public IEnumerable<UserDTO> GetPaginated(int currentPage, int itemsPerPage)
        {
            var users = _userRepository.GetPaginated(currentPage, itemsPerPage);

            return users.Select(user => new UserDTO
            {
                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                Created = user.Created,
                Updated = user.Updated
            });
        }

        public int GetTotalPages(int itemsPerPage)
        {
            return _userRepository.GetTotalPages(itemsPerPage);
        }
    }
}
