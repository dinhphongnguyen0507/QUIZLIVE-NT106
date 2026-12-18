namespace QUIZLIVE.shared.Messages
{
    public class ToggleLockRoomRequest
    {
        public int RoomId { get; set; }
        public bool IsLocked { get; set; }
    }
}
