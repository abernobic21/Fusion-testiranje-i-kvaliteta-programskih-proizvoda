using EntitiesLayer;
using System.Linq;

namespace DataAccessLayer.EntityRepositoryInterfaces
{
    public interface IUserRepository
    {
        int Add(User entity);
        IQueryable<User> GetUserByEmail(string email);
        IQueryable<User> GetUserByNameOrEmail(string usernameOrEmail);
        IQueryable<User> GetUserByUsername(string username);
        int SetUsersSecretKeyByUserId(int userId, byte[] secretKey);
        IQueryable<byte[]> GetUserSecretKeyByUserId(int userId);
        int Update(User entity);
    }
}