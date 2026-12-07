using System;
using System.Collections.Generic;
using System.Text;

namespace QUIZLIVE.shared.Messages
{
    public static class MessageTypes
    {
        public const string RegisterRequest = "REGISTER_REQUEST";
        public const string RegisterResponse = "REGISTER_RESPONSE";
        public const string LoginRequest = "LOGIN_REQUEST";
        public const string LoginResponse = "LOGIN_RESPONSE";
        public const string Error = "ERROR";
        public const string CreateQuizSetRequest =
            "CREATE_QUIZ_SET_REQUEST";

        public const string CreateQuizSetResponse =
            "CREATE_QUIZ_SET_RESPONSE";
        public const string GetMyQuizSetsRequest =
    "GET_MY_QUIZ_SETS_REQUEST";

        public const string GetMyQuizSetsResponse =
            "GET_MY_QUIZ_SETS_RESPONSE";

    }
}
