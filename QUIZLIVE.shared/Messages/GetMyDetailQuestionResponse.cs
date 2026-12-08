using QUIZLIVE.shared.BoCauHoi;
using System;
using System.Collections.Generic;
using System.Text;

namespace QUIZLIVE.shared.Messages
{
    public class GetMyDetailQuestionResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
        public List<ChiTietCauHoi> Questions { get; set; } = new();
    }
}
