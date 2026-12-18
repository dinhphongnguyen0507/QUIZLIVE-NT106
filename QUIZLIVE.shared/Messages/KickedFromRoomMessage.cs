namespace QUIZLIVE.shared.Messages
{
    public class KickedFromRoomMessage
    {
        public int RoomId { get; set; }
        public string Reason { get; set; } = "";
    }
}
