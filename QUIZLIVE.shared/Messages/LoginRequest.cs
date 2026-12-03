using System;
using System.Collections.Generic;
using System.Text;

namespace QUIZLIVE.shared.Messages
{
    public class LoginRequest
    {
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
    }
}
