using System;
using System.Collections.Generic;
using System.Text;

namespace QUIZLIVE.shared.BoCauHoi
{
    public class BoCauHoiQuiz
    {
        public int QuizId { get; set; }

        public string RoomName { get; set; } // Tên phòng 
        public string MaPin { get; set; }
        
        public int MaxPlayer { get; set; }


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
