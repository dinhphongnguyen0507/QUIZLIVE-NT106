using System;
using System.Collections.Generic;
using System.Text;

namespace QUIZLIVE.shared.Auth
{
    public class AuthResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
        public int? HostId { get; set; }
        public string? FullName { get; set; }
    }
}
