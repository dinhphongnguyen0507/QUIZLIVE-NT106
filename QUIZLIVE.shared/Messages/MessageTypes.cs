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
        public const string CreateQuizSetRequest =  "CREATE_QUIZ_SET_REQUEST";
        public const string CreateQuizSetResponse ="CREATE_QUIZ_SET_RESPONSE";
        public const string GetMyQuizSetsRequest ="GET_MY_QUIZ_SETS_REQUEST";
        public const string GetMyQuizSetsResponse ="GET_MY_QUIZ_SETS_RESPONSE";
        public const string GetMyDetailQuestionRequest = "GET_QUIZ_DETAILS_REQUEST";
        public const string GetMyDetailQuestionResponse = "GET_QUIZ_DETAILS_RESPONSE";
        public const string AddQuestionsRequest = "ADD_QUESTIONS_REQUEST";
        public const string AddQuestionsResponse = "ADD_QUESTIONS_RESPONSE";
        public const string CreateRoomRequest = "CREATE_ROOM_REQUEST";
        public const string CreateRoomResponse = "CREATE_ROOM_RESPONSE";
        public const string JoinRoomRequest = "JOIN_ROOM_REQUEST";
        public const string JoinRoomResponse = "JOIN_ROOM_RESPONSE";
        public const string LeaveRoomRequest = "LEAVE_ROOM_REQUEST";
        public const string LeaveRoomResponse = "LEAVE_ROOM_RESPONSE";
        public const string RoomPlayersUpdated = "ROOM_PLAYERS_UPDATED";
        public const string StartGameRequest = "START_GAME_REQUEST";
        public const string StartGameResponse = "START_GAME_RESPONSE";
        public const string GameStarted = "GAME_STARTED";
        public const string QuestionData = "QUESTION_DATA";
        public const string SubmitAnswerRequest = "SUBMIT_ANSWER_REQUEST";
        public const string SubmitAnswerResponse = "SUBMIT_ANSWER_RESPONSE";
        public const string GameFinished = "GAME_FINISHED";
        public const string GameResults = "GAME_RESULTS";
        public const string LeaderboardUpdated = "LEADERBOARD_UPDATED";
        public const string GetMatchHistoryRequest = "GET_MATCH_HISTORY_REQUEST";
        public const string GetMatchHistoryResponse = "GET_MATCH_HISTORY_RESPONSE";
        public const string GetMatchResultsRequest = "GET_MATCH_RESULTS_REQUEST";
        public const string GetMatchResultsResponse = "GET_MATCH_RESULTS_RESPONSE";
        public const string ToggleLockRoomRequest = "TOGGLE_LOCK_ROOM_REQUEST";
        public const string ToggleLockRoomResponse = "TOGGLE_LOCK_ROOM_RESPONSE";
        public const string KickPlayerRequest = "KICK_PLAYER_REQUEST";
        public const string KickPlayerResponse = "KICK_PLAYER_RESPONSE";
        public const string KickedFromRoom = "KICKED_FROM_ROOM";
        public const string UsePowerUpRequest = "USE_POWERUP_REQUEST";
        public const string UsePowerUpResponse = "USE_POWERUP_RESPONSE";
        public const string MysteryBoxRound = "MYSTERY_BOX_ROUND";

    }
}
