using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp11.BackEnd
{
    public class UserService
    {
        private UserRepo _userrepo;
        public UserService()
        {
            _userrepo = new UserRepo();
        }
        public Users AuthenticatedUser(string username, string password)
        {
            Users user = _userrepo.GetUserByUsername(username);
            if (user == null)
            {
                return null;
            }
            if (password == user.password)
            {
                return user;
            }
            else
            {
                return null;
            }

        }

    }
}
