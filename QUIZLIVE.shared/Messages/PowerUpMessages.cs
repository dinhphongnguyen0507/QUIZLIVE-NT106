using System.Collections.Generic;

namespace QUIZLIVE.shared.Messages
{
    public static class PowerUpTypes
    {
        public const string FiftyFifty = "FIFTY_FIFTY";
        public const string DoublePoints = "DOUBLE_POINTS";
        public const string RandomBonus = "RANDOM_BONUS";
        public const string RandomPenalty = "RANDOM_PENALTY";
    }

    public class UsePowerUpRequest
    {
        public int RoomId { get; set; }
        public int QuestionId { get; set; }
        public int RoundNumber { get; set; }
        public string PowerUpType { get; set; } = "";
    }

    public class MysteryBoxRoundMessage
    {
        public int RoomId { get; set; }
        public int RoundNumber { get; set; }
        public int DurationSeconds { get; set; } = 10;
        public int NextQuestionIndex { get; set; }
        public int TotalQuestions { get; set; }
    }

    public class UsePowerUpResponse
    {
        public bool Success { get; set; }
        public string PowerUpType { get; set; } = "";
        public string Message { get; set; } = "";
        public List<string> EliminatedOptions { get; set; } = new();
        public int ScoreDelta { get; set; }
        public int TotalScore { get; set; }
    }
}
