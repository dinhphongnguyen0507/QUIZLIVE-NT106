using System;
using System.Collections.Generic;
using System.Text;

namespace QUIZLIVE.server.Models
{
    public class HostAccount
    {
        public int HostId { get; set; }
        public string Username { get; set; } = "";
        public string FullName { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string PasswordSalt { get; set; } = "";
    }
}
