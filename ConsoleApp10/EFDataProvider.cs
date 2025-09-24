using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace QuizApp
{
    public interface IDataProvider
    {
        void RegisterUser(User user);
        User Login(string username, string password);
        void SaveQuiz(string quizName, List<Question> questions, string creatorUsername);
        List<Question> LoadQuiz(string quizName);
        void SaveResult(Result result);
        List<Result> GetResults(string username);
        void UpdateUser(User user);
    }

    public class EFDataProvider : IDataProvider
    {
        public void RegisterUser(User user)
        {
            using var db = new QuizDbContext();
            db.Users.Add(user);
            db.SaveChanges();
        }

        public User Login(string username, string password)
        {
            using var db = new QuizDbContext();
            return db.Users.FirstOrDefault(u => u.Username == username && u.Password == password);
        }

        public void SaveQuiz(string quizName, List<Question> questions, string creatorUsername)
        {
            using var db = new QuizDbContext();
            var quiz = new Quiz { QuizName = quizName, CreatorUsername = creatorUsername, Questions = questions };
            db.Quizzes.Add(quiz);
            db.SaveChanges();
        }

        public List<Question> LoadQuiz(string quizName)
        {
            using var db = new QuizDbContext();
            var quiz = db.Quizzes.Include(q => q.Questions).FirstOrDefault(q => q.QuizName == quizName);
            return quiz?.Questions.ToList();
        }

        public void SaveResult(Result result)
        {
            using var db = new QuizDbContext();
            db.Results.Add(result);
            db.SaveChanges();
        }

        public List<Result> GetResults(string username)
        {
            using var db = new QuizDbContext();
            return db.Results.Where(r => r.Username == username).ToList();
        }

        public void UpdateUser(User user)
        {
            using var db = new QuizDbContext();
            db.Users.Update(user);
            db.SaveChanges();
        }
    }
}
