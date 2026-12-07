namespace QUIZLIVE.shared.Messages
{
    public class CreateQuizSetResponse
    {
        public bool Success { get; set; }

        public string Message { get; set; } = "";

        public int? QuizSetId { get; set; }
    }
}