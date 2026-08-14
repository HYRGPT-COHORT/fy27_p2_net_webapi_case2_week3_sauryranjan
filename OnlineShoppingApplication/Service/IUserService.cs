using OnlineShoppingApplication.DTO;
namespace OnlineShoppingApplication.Service
{
    public interface IUserService
    {
        UserResponseDto Register(UserRegisterDto userDto);
        UserResponseDto Login(UserLoginDto userDto);
        
    }
}
