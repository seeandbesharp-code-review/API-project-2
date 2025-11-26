using System.Text.Json;
using UserModel;
using Repository;
using Model;
namespace Services
{


    public class UserServices : IUserServices
    {
        private readonly IUserRepository _userRepository;
        
        public UserServices(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        
        public IEnumerable<User> GetUsers()
        {
            return _userRepository.GetUsers();
        }
        
        public User? GetUserById(int id)
        {
            return _userRepository.GetUserById(id);
        }

        public User AddNewUser(User user)
        {
            PasswordService passwordService = new PasswordService();
            PassWord passwordResult = passwordService.GetStrengthByPassword(user.Password);
            user.Password.Strength = passwordResult.Strength;
            if (passwordResult.Strength >= 2)
            {
                return _userRepository.AddNewUser(user);
            }
            return null;
        }

        public User? Login(User value)
        {
            return _userRepository.Login(value);
        }
        public User UpdateUser(int id, User value)
        {
            PasswordService passwordService = new PasswordService();
            PassWord passwordResult = passwordService.GetStrengthByPassword(value.Password);
            value.Password.Strength = passwordResult.Strength;
            if (passwordResult.Strength >= 2)
            {
                return _userRepository.UpdateUser(id, value);
            }
            return null;
        }
        public void Delete(int id)
        {
            _userRepository.Delete(id);
        }

    }
}
