using System;
using System.Collections.Generic;
using System.Text;

namespace QUIZLIVE.shared.BoCauHoi
{
    public class BoCauHoiQuiz
    {
        public List<ChiTietCauHoi> listCauHoi { get; set; }
    = new List<ChiTietCauHoi>();
        public int QuizId { get; set; }

        public string RoomName { get; set; } // Tên phòng 
        public string MaPin { get; set; }

        public string MoTa { get; set; }

        public int MaxPlayer { get; set; }

        public int CurrentPlayer { get; set; } = 0;

        public string state { get; set;  }

        public string SoNguoi =>
    MaxPlayer > 0
        ? $"{CurrentPlayer}/{MaxPlayer}"
        : "—";

        public string trangthaiState =>
            string.IsNullOrWhiteSpace(MaPin)
                ? "Đã lưu"
                : (MaxPlayer > 0 && CurrentPlayer >= MaxPlayer
                    ? "Đã đầy"
                    : "● Trống");

    }

    public class ChiTietCauHoi
    {
        public string CauHoi { get; set; } // chi tiet cau hoi
        public string OptionA { get; set; }
        public string OptionB { get; set; }
        public string OptionC { get; set; }
        public string OptionD { get; set; }
        public string DapAn { get; set; }
        public int TimeLimit { get; set; }
    }
}
