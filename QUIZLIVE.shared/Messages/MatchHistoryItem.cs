using System;

namespace QUIZLIVE.shared.Messages
{
    public class MatchHistoryItem
    {
        public int RoomId { get; set; }
        public string QuizTitle { get; set; } = "";
        public string Pin { get; set; } = "";
        public int PlayerCount { get; set; }
        public string WinnerName { get; set; } = "";
        public int TopScore { get; set; }
        public DateTime CompletedAt { get; set; }
    }
}
