namespace QUIZLIVE.shared.Messages
{
    public class StartGameRequest
    {
        public int RoomId { get; set; }
        public int TimeLimitSeconds { get; set; } = 10;
        public bool ShuffleQuestions { get; set; } = false;
        public bool EnableMysteryBox { get; set; } = false;
    }
}
