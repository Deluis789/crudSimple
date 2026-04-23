using CrudSimple.data;

namespace CrudSimple.repository;

public class UserRepository
{
    public static List<User> Users = new List<User>()
    {
        new User{Id = 1, Name = "Fernando", Email = "fernando@gmail.com"},
        new User{Id = 2, Name = "Maria", Email = "ema@gmail.com"},
    };
}
