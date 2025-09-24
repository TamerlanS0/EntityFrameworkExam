using System;
using System.Collections.Generic;
using System.Globalization;

namespace QuizApp
{
    class Program
    {
        static IDataProvider dataProvider = new EFDataProvider();
        static User currentUser;

        static void Main()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("==== QUIZ APP ====");
                Console.WriteLine("1. Qeydiyyat");
                Console.WriteLine("2. Login");
                Console.WriteLine("3. Cixis");
                Console.Write("Secim edin: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": Register(); break;
                    case "2": if (Login()) UserMenu(); break;
                    case "3": return;
                    default: Console.WriteLine("Yanlis secim!"); break;
                }
            }
        }

        static void Register()
        {
            Console.Clear();
            Console.WriteLine("==== Qeydiyyat ====");
            Console.Write("Istifadeci adi: ");
            string username = Console.ReadLine();
            Console.Write("Sifre: ");
            string password = Console.ReadLine();

            DateTime birthdate;
            while (true)
            {
                Console.Write("Dogum tarixi (DD-MM-YYYY): ");
                string input = Console.ReadLine();
                if (DateTime.TryParseExact(input, "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out birthdate))
                    break;
                Console.WriteLine("Yanlis format! DD-MM-YYYY sekilinde yazin.");
            }

            dataProvider.RegisterUser(new User { Username = username, Password = password, Birthdate = birthdate });
            Console.WriteLine("Qeydiyyat ugurla tamamlandi!");
            Console.ReadKey();
        }

        static bool Login()
        {
            Console.Clear();
            Console.WriteLine("==== Login ====");
            Console.Write("Istifadeci adi: ");
            string username = Console.ReadLine();
            Console.Write("Sifre: ");
            string password = Console.ReadLine();

            currentUser = dataProvider.Login(username, password);
            if (currentUser == null)
            {
                Console.WriteLine("Yanlis melumat!");
                Console.ReadKey();
                return false;
            }
            Console.WriteLine($"Xos geldin, {currentUser.Username}!");
            Console.ReadKey();
            return true;
        }

        static void UserMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("==== Istifadeci Menyusu ====");
                Console.WriteLine("1. Quiz yarat");
                Console.WriteLine("2. Quiz sec ve baslat");
                Console.WriteLine("3. Neticelerim");
                Console.WriteLine("4. Ayarlar");
                Console.WriteLine("5. Cixis");
                Console.Write("Secim edin: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": CreateQuiz(); break;
                    case "2": SelectAndStartQuiz(); break;
                    case "3": ShowResults(); break;
                    case "4": Settings(); break;
                    case "5": return;
                    default: Console.WriteLine("Yanlis secim!"); break;
                }
            }
        }

        static void CreateQuiz()
        {
            Console.Clear();
            Console.Write("Quiz adi: ");
            string quizName = Console.ReadLine();
            List<Question> questions = new List<Question>();

            while (true)
            {
                Console.Write("Sual metni: ");
                string text = Console.ReadLine();

                string[] options = new string[3];
                for (int i = 0; i < 3; i++)
                {
                    Console.Write($"Variant {i + 1}: ");
                    options[i] = Console.ReadLine();
                }

                int correct;
                while (true)
                {
                    Console.Write("Dogru cavab (1-3): ");
                    string input = Console.ReadLine();
                    if (int.TryParse(input, out correct) && correct >= 1 && correct <= 3)
                        break;
                    Console.WriteLine("Yanlis secim! Reqem 1-3 arasinda olmalidir.");
                }

                questions.Add(new Question
                {
                    QuestionText = text,
                    Option1 = options[0],
                    Option2 = options[1],
                    Option3 = options[2],
                    CorrectOption = correct
                });

                Console.Write("Daha cox sual elave edilsin? (y/x): ");
                if (Console.ReadLine().ToLower() != "y")
                    break;
            }

            dataProvider.SaveQuiz(quizName, questions, currentUser.Username);
            Console.WriteLine("Quiz yadda saxlanildi!");
            Console.ReadKey();
        }

        static void SelectAndStartQuiz()
        {
            Console.Clear();
            Console.WriteLine("==== Movcud Quizler ====");
            Console.WriteLine("1. Math");
            Console.WriteLine("2. Other");

            var sqlQuizzes = GetUserQuizzes();
            int index = 3;
            foreach (var q in sqlQuizzes)
            {
                Console.WriteLine($"{index}. {q}");
                index++;
            }

            Console.Write("Secim edin: ");
            if (!int.TryParse(Console.ReadLine(), out int choice)) return;

            List<Question> questions = null;
            string quizName = "";

            if (choice == 1)
            {
                quizName = "Math";
                questions = GetMathQuestions();
            }
            else if (choice == 2)
            {
                quizName = "Other";
                questions = GetOtherQuestions();
            }
            else if (choice >= 3 && choice < 3 + sqlQuizzes.Count)
            {
                quizName = sqlQuizzes[choice - 3];
                questions = dataProvider.LoadQuiz(quizName);
            }

            if (questions != null)
                StartQuiz(quizName, questions);
        }

        static void StartQuiz(string quizName, List<Question> questions)
        {
            Console.Clear();
            Console.WriteLine($"==== {quizName} Quiz ====");
            int score = 0;

            foreach (var q in questions)
            {
                Console.WriteLine(q.QuestionText);
                Console.WriteLine($"1. {q.Option1}");
                Console.WriteLine($"2. {q.Option2}");
                Console.WriteLine($"3. {q.Option3}");

                int ans;
                while (true)
                {
                    Console.Write("Cavabiniz (1-3): ");
                    string input = Console.ReadLine();
                    if (int.TryParse(input, out ans) && ans >= 1 && ans <= 3)
                        break;
                    Console.WriteLine("Yanlis cavab! Reqem 1-3 arasinda olmalidir.");
                }

                if (ans == q.CorrectOption) score++;
            }

            Console.WriteLine($"Sizin neticeniz: {score}/{questions.Count}");
            dataProvider.SaveResult(new Result { Username = currentUser.Username, Score = score, Date = DateTime.Now });
            Console.ReadKey();
        }

        static void ShowResults()
        {
            Console.Clear();
            Console.WriteLine("==== Neticeler ====");
            var results = dataProvider.GetResults(currentUser.Username);
            foreach (var r in results)
            {
                Console.WriteLine($"{r.Date}: {r.Score} bal");
            }
            Console.ReadKey();
        }

        static void Settings()
        {
            Console.Clear();
            Console.WriteLine("==== Ayarlar ====");
            Console.Write("Yeni sifre: ");
            string newPass = Console.ReadLine();
            currentUser.Password = newPass;
            dataProvider.UpdateUser(currentUser);
            Console.WriteLine("Melumat yenilendi!");
            Console.ReadKey();
        }

        static List<string> GetUserQuizzes()
        {
            using var db = new QuizDbContext();
            return db.Quizzes.Select(q => q.QuizName).ToList();
        }

        static List<Question> GetMathQuestions()
        {
            return new List<Question>
            {
                new Question { QuestionText = "5 + 5 = ?", Option1 = "10", Option2 = "15", Option3 = "5", CorrectOption = 1 },
                new Question { QuestionText = "10 * 2 = ?", Option1 = "15", Option2 = "20", Option3 = "25", CorrectOption = 2 },
                new Question { QuestionText = "9 / 3 = ?", Option1 = "2", Option2 = "3", Option3 = "4", CorrectOption = 2 },
                new Question { QuestionText = "2^3 = ?", Option1 = "6", Option2 = "8", Option3 = "9", CorrectOption = 2 },
                new Question { QuestionText = "Kok altinda 49 = ?", Option1 = "6", Option2 = "7", Option3 = "8", CorrectOption = 2 },
                new Question { QuestionText = "100 - 45 = ?", Option1 = "55", Option2 = "65", Option3 = "45", CorrectOption = 1 },
                new Question { QuestionText = "7 * 7 = ?", Option1 = "49", Option2 = "42", Option3 = "56", CorrectOption = 1 },
                new Question { QuestionText = "81 / 9 = ?", Option1 = "8", Option2 = "9", Option3 = "7", CorrectOption = 2 },
                new Question { QuestionText = "3 + 4 * 2 = ?", Option1 = "11", Option2 = "14", Option3 = "10", CorrectOption = 1 },
                new Question { QuestionText = "10 % 3 = ?", Option1 = "1", Option2 = "2", Option3 = "3", CorrectOption = 2 },
                new Question { QuestionText = "0 ile vurulan istenilen eded = ?", Option1 = "0", Option2 = "1", Option3 = "Hemin eded", CorrectOption = 1 },
                new Question { QuestionText = "(3 + 2)^2 = ?", Option1 = "25", Option2 = "10", Option3 = "16", CorrectOption = 1 },
                new Question { QuestionText = "Bir kvadratin sahesi 36-dir. Terefi necedir?", Option1 = "6", Option2 = "5", Option3 = "7", CorrectOption = 1 },
                new Question { QuestionText = "Bir ededin 25%-i 10-dursa, 100%-i ne qederdir?", Option1 = "40", Option2 = "50", Option3 = "60", CorrectOption = 2 },
                new Question { QuestionText = "Ededi silsile: 2, 4, 6, ?, 10", Option1 = "8", Option2 = "7", Option3 = "5", CorrectOption = 1 },
                new Question { QuestionText = "Bir derece nece bucaq saniyesidir?", Option1 = "3600", Option2 = "60", Option3 = "600", CorrectOption = 1 },
                new Question { QuestionText = "Pi sayinin teqribi deyeri?", Option1 = "3.14", Option2 = "3.5", Option3 = "2.72", CorrectOption = 1 },
                new Question { QuestionText = "(12 + 8) / 5 = ?", Option1 = "4", Option2 = "5", Option3 = "6", CorrectOption = 2 },
                new Question { QuestionText = "Bir saat necedir saniyedir?", Option1 = "3600", Option2 = "600", Option3 = "1800", CorrectOption = 1 },
                new Question { QuestionText = "7 * (2 + 3) = ?", Option1 = "35", Option2 = "25", Option3 = "30", CorrectOption = 1 }
            };
        }

        static List<Question> GetOtherQuestions()
        {
            return new List<Question>
            {
                new Question { QuestionText = "Azerbaycanin paytaxti?", Option1 = "Gence", Option2 = "Baki", Option3 = "Sumqayit", CorrectOption = 2 },
                new Question { QuestionText = "Su hansi kimyevi formuladir?", Option1 = "H2O", Option2 = "CO2", Option3 = "O2", CorrectOption = 1 },
                new Question { QuestionText = "Dunya nece qiteye bolunur?", Option1 = "5", Option2 = "6", Option3 = "7", CorrectOption = 3 },
                new Question { QuestionText = "HTML ne uchundur?", Option1 = "Dizayn", Option2 = "Programlasdirma", Option3 = "Veb struktur", CorrectOption = 3 },
                new Question { QuestionText = "Ay hansi planetin peykidir?", Option1 = "Mars", Option2 = "Yer", Option3 = "Saturn", CorrectOption = 2 },
                new Question { QuestionText = "BMT ne demekdir?", Option1 = "Birlik Medeni Teshkilati", Option2 = "Birleshmis Milletler Teshkilati", Option3 = "Beynelxalq Mehkeme Teshkilati", CorrectOption = 2 },
                new Question { QuestionText = "Venesuelanin paytaxti?", Option1 = "Bogota", Option2 = "Karakas", Option3 = "Lima", CorrectOption = 2 },
                new Question { QuestionText = "Fotosintez zamani bitkiler ne istehsal edir?", Option1 = "Azot", Option2 = "Oksigen", Option3 = "Hidrogen", CorrectOption = 2 },
                new Question { QuestionText = "Atomun merkezinde ne yerlesir?", Option1 = "Elektron", Option2 = "Proton ve Neytron", Option3 = "Molekul", CorrectOption = 2 },
                new Question { QuestionText = "Google hansi shirkete aiddir?", Option1 = "Microsoft", Option2 = "Alphabet", Option3 = "Meta", CorrectOption = 2 },
                new Question { QuestionText = "Dunyanin en boyuk okeani?", Option1 = "Atlantik", Option2 = "Sakit", Option3 = "Hind", CorrectOption = 2 },
                new Question { QuestionText = "Ilk mobil telefon ne vaxt yaradilib?", Option1 = "1973", Option2 = "1980", Option3 = "1965", CorrectOption = 1 },
                new Question { QuestionText = "En cox danisilan dil?", Option1 = "Inglis", Option2 = "Cin dili", Option3 = "Ispan", CorrectOption = 2 },
                new Question { QuestionText = "Azerbaycan necenci ilde musteqil olub?", Option1 = "1991", Option2 = "1990", Option3 = "1992", CorrectOption = 1 },
                new Question { QuestionText = "Suni intellekt nedir?", Option1 = "Robot", Option2 = "Mashin oyrenmesi", Option3 = "Komputer proqramidir", CorrectOption = 2 },
                new Question { QuestionText = "Almaniyanin paytaxti?", Option1 = "Berlin", Option2 = "Frankfurt", Option3 = "Hamburq", CorrectOption = 1 },
                new Question { QuestionText = "DNA nedir?", Option1 = "Huceyre divari", Option2 = "Genetik material", Option3 = "Protein", CorrectOption = 2 },
                new Question { QuestionText = "Mars planetinin leqebi?", Option1 = "Qirmizi Planet", Option2 = "Yashil Planet", Option3 = "Goy Planet", CorrectOption = 1 },
                new Question { QuestionText = "Musiqide nota sayisi?", Option1 = "6", Option2 = "7", Option3 = "8", CorrectOption = 2 },
                new Question { QuestionText = "COVID-19 virusu ilk defe harada askarlandi?", Option1 = "Pekin", Option2 = "Vuhan", Option3 = "Shanxay", CorrectOption = 2 }
            };
        }
    }
}
