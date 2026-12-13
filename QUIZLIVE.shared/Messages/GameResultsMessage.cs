using System.Collections.Generic;

namespace QUIZLIVE.shared.Messages
{
    public class GameResultsMessage
    {
        public int RoomId { get; set; }
        public List<PlayerResult> Results { get; set; } = new();
    }
}
