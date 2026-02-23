using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Welcome.Model;
using WelcomeExtended.Data;

namespace WelcomeExtended.Helpers
{
    internal static class UserHelper
    {
        public static string ToUserString(this User user)
        {
            return $"Name -> {user.Name}\nRole -> {user.Role}\nId -> {user.Id}\nExpires -> {user.Expires}\n";
        }
        public static bool ValidateCredentials(this UserData user, string name, string password)
        {
            if (string.IsNullOrEmpty(name))
                throw new Exception($"The name cannot be empty");
            if (string.IsNullOrEmpty(password))
                throw new Exception($"The password cannot be empty");
            return user.ValidateUser(name, password);
        }
        public static User GetUser(this UserData user, string name, string password)
        {
           return user.GetUser(name, password);
        }
    }
}
