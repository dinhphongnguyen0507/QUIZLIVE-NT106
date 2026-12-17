using System.Collections.Generic;

namespace QUIZLIVE.shared.Messages
{
    public class GetMatchResultsResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
        public int RoomId { get; set; }
        public string QuizTitle { get; set; } = "";
        public string Pin { get; set; } = "";
        public List<PlayerResult> Results { get; set; } = new();
    }
}
