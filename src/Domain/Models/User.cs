using System;
using System.Collections.Generic;
using System.Text;

namespace SmaFlaCa_Domain.Models
{
    public class User
    {
        public string userName { get; set; }
        public string email { get; set; }
        public string password { get; set; }

        public User (string userName, string email, string password)
        {
            this.userName = userName;
            this.email = email;
            this.password = password;
        }
    }
}
