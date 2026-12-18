namespace QUIZLIVE.shared.Messages
{
    public class KickPlayerRequest
    {
        public int RoomId { get; set; }
        public string PlayerName { get; set; } = "";
    }
}
