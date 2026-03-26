using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace DSW03A.BusinessLogic
{
    public class SessionContext
    {
        // These fields store the active session
        private static bool isLoggedIn = false;
        private static string username = "";
        private static string role = "";

        // Save session details after successful login
        public static void SetSession(string username, string role)
        {
            SessionContext.isLoggedIn = true;
            SessionContext.username = username;
            SessionContext.role = role;
        }

        // Clear the session during logout
        public static void ClearSession()
        {
            isLoggedIn = false;
            username = "";
            role = "";
        }

        // Return login status
        public static bool GetIsLoggedIn()
        {
            return isLoggedIn;
        }

        // Return username of current logged-in user
        public static string GetUsername()
        {
            return username;
        }

        // Return role of current logged-in user
        public static string GetRole()
        {
            return role;
        }
    }
}