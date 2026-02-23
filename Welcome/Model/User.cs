using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Welcome.others;

namespace Welcome.Model
{
    public class User
    {
        private string _name;
        private string _password;
        private UserRolesEnum _role;
        private int id;
        private DateTime expires;
        
        public string Name { get { return _name; } set { _name = value; } }
        public string Password { get { return _password; } set { _password = value; } }
        public UserRolesEnum Role { get { return _role; } set { _role = value; } }
        public virtual int Id { get; set; }
        public DateTime Expires { get; set; }
    }
}
