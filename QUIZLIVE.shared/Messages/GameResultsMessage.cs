using System.Collections.Generic;

namespace QUIZLIVE.shared.Messages
{
    public class GameResultsMessage
    {
        public int RoomId { get; set; }
        public List<PlayerResult> Results { get; set; } = new();
        public int QuestionIndex { get; set; }
        public int TotalQuestions { get; set; }
        public string CurrentQuestionText { get; set; } = "";
        public int TimeLimitSeconds { get; set; }
        public int RemainingSeconds { get; set; }
        public int AnsweredCount { get; set; }
        public int TotalPlayers { get; set; }
        public bool IsMysteryBoxRound { get; set; }
        public int MysteryRoundNumber { get; set; }
    }
}
