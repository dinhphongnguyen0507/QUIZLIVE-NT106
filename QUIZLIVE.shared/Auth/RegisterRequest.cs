using System;
using System.Collections.Generic;
using System.Text;

namespace QUIZLIVE.shared.Auth
{
    public class RegisterRequest
    {
        public string FullName { get; set; } = "";
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
    }
}
