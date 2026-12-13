namespace QUIZLIVE.shared.Messages
{
    public class SubmitAnswerRequest
    {
        public int RoomId { get; set; }

        public int QuestionId { get; set; }

        public string SelectedOption { get; set; } = "";
    }
}