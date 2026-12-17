using System.Collections.Generic;

namespace QUIZLIVE.shared.Messages
{
    public class GetMatchHistoryResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
        public List<MatchHistoryItem> Matches { get; set; } = new();
    }
}
