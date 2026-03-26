using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace DSW03A1.DataAccess
{
    public class User
    {
        private string username;
        private string password;
        private string role;

        public User(string username, string password, string role)
        {
            this.username = username;
            this.password = password;
            this.role = role;
        }

        public string GetUsername()
        {
            return username;
        }

        public string GetPassword()
        {
            return password;
        }

        public string GetRole()
        {
            return role;
        }
    }
}
