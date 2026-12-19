namespace QUIZLIVE.shared.Messages
{
    public class CreateRoomResponse
    {
        public bool Success { get; set; }

        public string Message { get; set; } = "";

        public int? RoomId { get; set; }

        public string? Pin { get; set; }

        public int QuestionCount { get; set; }
    }
}
