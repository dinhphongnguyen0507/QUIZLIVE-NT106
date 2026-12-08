using QUIZLIVE.shared.BoCauHoi;

namespace QUIZLIVE.shared.Messages
{
    public class CreateQuizSetRequest
    {
        public string Title { get; set; } = "";

        public string? Description { get; set; }

        public List<ChiTietCauHoi> CauHoi { get; set; } = new();
    }
}