using QUIZLIVE.shared.BoCauHoi;
using System;
using System.Collections.Generic;
using System.Text;

namespace QUIZLIVE.shared.Messages
{
    public class AddQuestionsRequest
    {
        public int QuizSetId { get; set; }
        public List<ChiTietCauHoi> Questions { get; set; } = new();
    }
}
