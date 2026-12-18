namespace QUIZLIVE.shared.Messages
{
    public class ToggleLockRoomResponse
    {
        public bool Success { get; set; }
        public bool IsLocked { get; set; }
        public string Message { get; set; } = "";
    }
}
