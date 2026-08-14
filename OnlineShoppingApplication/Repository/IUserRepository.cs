using OnlineShoppingApplication.Models;
namespace OnlineShoppingApplication.Repository
{
    public interface IUserRepository
    {

        User GetUserByEmail(string email);
        User GetUserByEmailAndPassword(string email, string password);

        User AddUser(User user);
        

    }
}
