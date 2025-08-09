using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace session_OOP_05_C
{
    internal class BasicAuthenticationService: IAuthenticationService
    {
        private string storedUsername = "admin";
        private string storedPassword = "12345678";
        private string storedRole = "manager";
        public bool AuthenticateUser(string username, string password)
        {
            return username == storedUsername && password == storedPassword;
        }
        public bool AuthorizeUser(string username, string role)
        {
            return username == storedUsername && role == storedRole;
        }

    }
    
    
}
