using BusinessLogicLayer.Services;
using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer
{
    public class UserDataValidator
    {

        /// <summary>
        /// <Author>Nino Lončar</Author>
        /// </summary>
        public bool CheckUsernameAvailability(string username) { 
        
            UserService userService = new UserService();
            var user = userService.GetUserByUsername(username);
            return user == null;
        }

        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        public bool CheckEmailAvailability(string email)
            {
            UserService userService = new UserService();
            var user = userService.GetUserByEmail(email);
            return user == null;
        }

    }
}
