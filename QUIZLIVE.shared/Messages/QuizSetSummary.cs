using System;

namespace QUIZLIVE.shared.Messages
{
    public class QuizSetSummary
    {
        public int QuizSetId { get; set; }

        public string Title { get; set; } = "";

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}   