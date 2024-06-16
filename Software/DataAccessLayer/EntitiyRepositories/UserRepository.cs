using DataAccessLayer.EntityRepositoryInterfaces;
using EntitiesLayer;
using System;
using System.Linq;

namespace DataAccessLayer.EntitiyRepositories
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        public UserRepository() : base(new DatabaseModel())
        {
        }


        /// <summary>
        /// <Author>Nino Lončar</Author>
        /// </summary>
        public override int Update(User entity)
        {
            var user = Entities.SingleOrDefault(u => u.Id == entity.Id);
            if (user != null)
            {
                user.Username = entity.Username;
                user.Password = entity.Password;
                user.OpenProfile = entity.OpenProfile;
            }
            return SaveChanges();
        }

        public IQueryable<User> GetUserByNameOrEmail(string usernameOrEmail)
        {
            var query = from user in Entities
                        where (user.Username == usernameOrEmail || user.Email == usernameOrEmail)
                        select user;
            return query;
        }

        /// <summary>
        /// <Author>Nino Lončar</Author>
        /// </summary>
        public IQueryable<User> GetUserByUsername(string username)
        {
            var query = from user in Entities
                        where user.Username == username
                        select user;
            return query;
        }

        public IQueryable<User> GetUserByEmail(string email)
        {
            var query = from user in Entities
                        where user.Email == email
                        select user;
            return query;
        }

        public int SetUsersSecretKeyByUserId(int userId, byte[] secretKey) 
        {
            var user = Context.Users.FirstOrDefault(u => u.Id == userId);
            if (user != null) {
                user.SecretKey = secretKey;
            }
            return SaveChanges();
        }

        public IQueryable<byte[]> GetUserSecretKeyByUserId(int userId)
        {
            var query = from user in Entities
                        where user.Id == userId
                        select user.SecretKey;
            return query;
        }
    }
}
