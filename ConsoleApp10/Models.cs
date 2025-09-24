using System;
using System.Collections.Generic;

namespace QuizApp
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public DateTime Birthdate { get; set; }
        public List<Result> Results { get; set; }
    }

    public class Quiz
    {
        public int Id { get; set; }
        public string QuizName { get; set; }
        public string CreatorUsername { get; set; }
        public List<Question> Questions { get; set; }
    }

    public class Question
    {
        public int Id { get; set; }
        public int QuizId { get; set; }
        public string QuestionText { get; set; }
        public string Option1 { get; set; }
        public string Option2 { get; set; }
        public string Option3 { get; set; }
        public int CorrectOption { get; set; }
        public Quiz Quiz { get; set; }
    }

    public class Result
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public int Score { get; set; }
        public DateTime Date { get; set; }
    }
}
