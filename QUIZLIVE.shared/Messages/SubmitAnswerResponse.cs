namespace QUIZLIVE.shared.Messages
{
    public class SubmitAnswerResponse
    {
        public bool Success { get; set; }

        public bool IsCorrect { get; set; }

        public int PointsAwarded { get; set; }

        public int TotalScore { get; set; }

        public string CorrectOption { get; set; } = "";

        public string Message { get; set; } = "";

        public bool DoublePointsApplied { get; set; }
    }
}