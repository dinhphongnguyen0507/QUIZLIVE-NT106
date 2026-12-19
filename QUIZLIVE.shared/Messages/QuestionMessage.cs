using System.Collections.Generic;

namespace QUIZLIVE.shared.Messages
{
    public class QuestionMessage
    {
        public int RoomId { get; set; }
        public int QuestionId { get; set; }
        public int QuestionIndex { get; set; }
        public int TotalQuestions { get; set; }
        public string QuestionText { get; set; } = "";
        public string OptionA { get; set; } = "";
        public string OptionB { get; set; } = "";
        public string OptionC { get; set; } = "";
        public string OptionD { get; set; } = "";
        public int TimeLimitSeconds { get; set; }
        public bool EnableMysteryBox { get; set; }
        public List<string> EliminatedOptions { get; set; } = new();
        public bool DoublePointsActive { get; set; }
    }
}
