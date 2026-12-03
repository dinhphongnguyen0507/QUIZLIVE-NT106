using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace QUIZLIVE.shared.Messages
{
    public class NetworkMessage
    {
        public string Type { get; set; } = "";
        public string? RequestId { get; set; }
        public JsonElement Data { get; set; }
    }
}
