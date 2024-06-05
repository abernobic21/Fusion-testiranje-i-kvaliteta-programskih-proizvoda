using DataAccessLayer;
using DataAccessLayer.EntitiyRepositories;
using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Services
{
    public class UserService
    {
        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        public List<User> GetUsersByUsernameOrEmail(string usernameOrEmail)
        {
            using (var userRepository = new UserRepository())
            {
                return userRepository.GetUserByNameOrEmail(usernameOrEmail).ToList();
            }
        }

        /// <summary>
        /// <Author>Nino Lončar</Author>
        /// </summary>
        public User GetUserByUsername(string username)
        {
            using (var userRepository = new UserRepository())
            {
                return userRepository.GetUserByUsername(username).AsEnumerable().FirstOrDefault();
            }
        }

        public User GetUserByEmail(string email)
        {
            using (var userRepository = new UserRepository())
            {
                return userRepository.GetUserByEmail(email).AsEnumerable().FirstOrDefault();
            }
        }

        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        public int AddUser(User user)
        {
            using (var userRepository = new UserRepository())
            {
                return userRepository.Add(user);
            }
        }

        /// <summary>
        /// <Author>Nino Lončar</Author>
        /// </summary>
        public bool UpdateUser(User user)
        {
            bool isSuccessful;

            using ( var userRepository = new UserRepository())
            {
                int affectedRows = userRepository.Update(user);
                isSuccessful = affectedRows > 0;
             
            }

            return isSuccessful;
        }


    }
}
