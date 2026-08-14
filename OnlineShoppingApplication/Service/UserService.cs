using Microsoft.Identity.Client;
using OnlineShoppingApplication.DTO;
using OnlineShoppingApplication.Models;
using OnlineShoppingApplication.Repository;

namespace OnlineShoppingApplication.Service
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public UserResponseDto Register(UserRegisterDto userDto)
        {
            User existingUser = _userRepository.GetUserByEmail(userDto.Email);
            if (existingUser != null)
            {
                throw new Exception("User with this email already exists.");
            }

            User user = new User
            {
                Name = userDto.Name,
                Email = userDto.Email,
                Password = userDto.Password,
                Mobile = userDto.Mobile
            };

            

            User savedUser = _userRepository.AddUser(user);

            
            return new UserResponseDto 
            {
                UserId = savedUser.UserId,
                Email = savedUser.Email, 
                Name = savedUser.Name,
                Mobile = savedUser.Mobile
            };
        }


        public UserResponseDto Login(UserLoginDto loginDto)
        {
            User user = _userRepository.GetUserByEmailAndPassword(
                loginDto.Email,
                loginDto.Password);

            if (user == null)
            {
                throw new Exception("Invalid email or password.");
            }
            return new UserResponseDto
            {
                UserId = user.UserId,
                Email = user.Email,
                Name = user.Name,
                Mobile = user.Mobile
            };
        }
    }
}
