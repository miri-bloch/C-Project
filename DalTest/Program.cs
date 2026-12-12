using System.Reflection;
using Dal;
using DalFacade.DalApi;
using DalFacade.DO;
using Tools;
using System.Reflection;
using DalApi;
namespace DalTest
{
    internal class Program
    {
        private static IDal s_dal = Factory.Get;

        public static void Main(string[] args)
        {

            Initialization.Initialize();
            try
            {
                MainMenu();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                //כתיבה ללו

            }
        }




        public static void MainMenu()
        {
            int choice;
            do
            {
                choice = PrintMainMenu();
                switch (choice)
                {
                    case 1:
                        PrintSubMenu("Answer");
                        break;
                    case 2:
                        PrintSubMenu("Question");
                        break;
                    case 3:
                        PrintSubMenu("Student");
                        break;
                    case 4:
                        PrintSubMenu("Test");
                        break;
                    case 5:
                        PrintSubMenu("QuestionForStudent");
                        break;
                     case 6:
                         Tools.LogManager.CleanOldLogs();
                        break;
                    case 0:
                        Console.WriteLine("Exiting...");
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            } while (choice != 0);
        }


        public static int PrintMainMenu()
        {
            Console.WriteLine("Main Menu:\n");
            Console.WriteLine("to answer press 1 \n ");
            Console.WriteLine("to qeustion press 2\n ");
            Console.WriteLine("to student press 3 \n ");
            Console.WriteLine("to test press 4 \n ");
            Console.WriteLine("to qeustion to student press 5 \n ");
            Console.WriteLine("6  clear log folder ");
            Console.WriteLine("exit 0\n");
            return Convert.ToInt32(Console.ReadLine());

        }


        private static void read<T>(ICrud<T> crud)
        {
            try
            {
                Console.WriteLine("Enter the ID of the item you want to read:");
                int id = int.Parse(Console.ReadLine()!);
                T? item = crud.Read(id);

                if (item != null)
                    Console.WriteLine($"The chosen item: {item.ToString()}");
            }
            catch (Exception ex) { }

        }


        private static void readAll<T>(ICrud<T> crud)
        {
            try
            {
                List<T> items = crud.ReadAll();
                if (items.Count > 0)
                    Console.WriteLine($"The chosen items: {string.Join(", ", items.Select(x => x.ToString()))}");
            }
            catch (Exception ex) { }
        }


        private static void delete<T>(ICrud<T> crud)
        {
            try
            {
                Console.WriteLine("Enter the ID of the item you want to delete:");
                int id = int.Parse(Console.ReadLine()!);
                crud.Delete(id);
                Console.WriteLine($"The item with ID {id} has been deleted");
            }
            catch (Exception ex) { }
        }




        private static void create<T>(ICrud<T> crud, Func<T> getDetails)
        {
            try
            {
                int id = crud.Create(getDetails());
                Console.WriteLine($"Item created successfully with ID: {id}");
            }
            catch (Exception ex)
            {
            }
        }



        private static void update<T>(ICrud<T> crud, Func<T> getDetails)
        {
            try
            {
                crud.Update(getDetails());
                Console.WriteLine("Item updated successfully");
            }
            catch (Exception ex)
            {

            }
        }





        public static void SubMenu(string item, int choice)
        {
            switch (choice)
            {
                case 1:
                    switch (item)
                    {
                        case "Answer":
                            CreateAnswer();
                            break;
                        case "Question":
                            CreateQuestion();
                            break;
                        case "Student":
                            CreateStudent();
                            break;
                        case "Test":
                            CreateTest();
                            break;
                        case "QuestionForStudent":
                            CreateQuestionForStudent();
                            break;
                        default:
                            throw new ArgumentException($"Unknown item: {item}");
                            break;
                    }
                    break;
                case 2:
                    switch (item)
                    {
                        case "Answer":
                            Read(s_dal.Answers);
                            break;
                        case "Question":
                            Read(s_dal.Questions);
                            break;
                        case "Student":
                            Read(s_dal.Students);
                            break;
                        case "Test":
                            Read(s_dal.Tests);
                            break;
                        case "QuestionForStudent":
                            Read(s_dal.StudentQuestions);
                            break;
                        default:
                            throw new ArgumentException($"Unknown item: {item}");
                            break;
                    }
                    break;

                case 3:
                    switch (item)
                    {
                        case "Answer":
                            readAll(s_dal.Answers);
                            break;
                        case "Question":
                            readAll(s_dal.Questions);
                            break;
                        case "Student":
                            readAll(s_dal.Students);
                            break;
                        case "Test":
                            readAll(s_dal.Tests);
                            break;
                        case "QuestionForStudent":
                            readAll(s_dal.StudentQuestions);
                            break;
                        default:
                            throw new ArgumentException($"Unknown item: {item}");
                            break;
                    }
                    break;
                case 4:
                    switch (item)
                    {
                        case "Answer":
                            UpdateAnswer();
                            break;
                        case "Question":
                            UpdateQuestion();
                            break;
                        case "Student":
                            UpdateStudent();
                            break;
                        case "Test":
                            UpdateTest();
                            break;
                        case "QuestionForStudent":
                            UpdateQuestionForStudent();
                            break;
                        default:
                            throw new ArgumentException($"Unknown item: {item}");
                            break;
                    }
                    break;
                case 5:
                    switch (item)
                    {
                        case "Answer":
                            delete(s_dal.Answers);
                            break;
                        case "Question":
                            delete(s_dal.Questions);
                            break;
                        case "Student":
                            delete(s_dal.Students);
                            break;
                        case "Test":
                            delete(s_dal.Tests);
                            break;
                        case "QuestionForStudent":
                            delete(s_dal.StudentQuestions);
                            break;
                        default:
                            throw new ArgumentException($"Unknown item: {item}");
                            break;
                    }
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }




        public static void PrintSubMenu(string item)
        {
            int choice;
            switch (item)
            {
                case "Answer":

                    Console.WriteLine("Answer Submenu:\n");

                    Console.WriteLine("1. Create Answer");

                    Console.WriteLine("2. Get Answer by ID");

                    Console.WriteLine("3. Get All Answers");

                    Console.WriteLine("4. Update Answer");

                    Console.WriteLine("5. Delete Answer");



                    break;
                case "Question":
                    Console.WriteLine("Question Submenu:\n");
                    Console.WriteLine("1. Create Question");

                    Console.WriteLine("2. Get Question by ID");

                    Console.WriteLine("3. Get All Questions");

                    Console.WriteLine("4. Update Question");

                    Console.WriteLine("5. Delete Question");

                    break;
                case "Student":
                    Console.WriteLine("Student Submenu:\n");
                    Console.WriteLine("1. Create Student");

                    Console.WriteLine("2. Get Student by ID");

                    Console.WriteLine("3. Get All Students");

                    Console.WriteLine("4. Update Student");

                    Console.WriteLine("5. Delete Student");

                    break;
                case "Test":
                    Console.WriteLine("Test Submenu:\n");
                    Console.WriteLine("1. Create Test");

                    Console.WriteLine("2. Get Test by ID");

                    Console.WriteLine("3. Get All Tests");

                    Console.WriteLine("4. Update Test");

                    Console.WriteLine("5. Delete Test");

                    break;
                case "QuestionForStudent":
                    Console.WriteLine("QuestionForStudent Submenu:\n");
                    Console.WriteLine("1. Create QuestionForStudent");

                    Console.WriteLine("2. Get QuestionForStudent by IDs");

                    Console.WriteLine("3. Get All QuestionForStudents");

                    Console.WriteLine("4. Update QuestionForStudent");

                    Console.WriteLine("5. Delete QuestionForStudent");

                    break;
                default:
                    throw new ArgumentException($"Unknown item: {item}");
            }

            choice = int.TryParse(Console.ReadLine(), out int result) ? result : -1;
            SubMenu(item, choice);
        }



        private static void Read<T>(ICrud<T> crud)
        {
            int id = ReadInt("Enter the ID of the item you want to read:");
            T? item = crud.Read(id);
            Console.WriteLine(item is null ? "Item not found." : item.ToString());
        }

        private static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int value))
                    return value;

                Console.WriteLine("Invalid integer. Please try again.");
            }
        }

        private static TEnum ReadEnum<TEnum>(string prompt) where TEnum : struct, Enum
        {
            while (true)
            {
                Console.Write(prompt);
                if (Enum.TryParse(Console.ReadLine(), true, out TEnum value) && Enum.IsDefined(value))
                    return value;

                Console.WriteLine("Invalid value. Please try again.");
            }
        }

        private static void CreateAnswer()
        {
            int questionId = ReadInt("Enter Question ID: ");
            Console.Write("Enter Answer Content: ");
            string content = Console.ReadLine() ?? string.Empty;
            create(s_dal.Answers, () => new Answer(0, questionId, content));
        }

        private static void CreateQuestion()
        {
            ExamTopicQuestion topic = ReadEnum<ExamTopicQuestion>("Enter Topic (MATH, ENGLISH, TECHNOLOGY): ");
            Console.Write("Enter Question Content: ");
            string content = Console.ReadLine() ?? string.Empty;
            int correctAnswerId = ReadInt("Enter Correct Answer ID: ");
            create(s_dal.Questions, () => new Question(0, topic, content, correctAnswerId));
        }

        private static void CreateStudent()
        {
            Console.Write("Enter Student Name: ");
            string name = Console.ReadLine() ?? string.Empty;
            int testId = ReadInt("Enter Test ID: ");
            int score = ReadInt("Enter Score: ");
            create(s_dal.Students, () => new Student(0, name, testId, score));
        }

        private static void CreateTest()
        {
            ExamTopicTest topic = ReadEnum<ExamTopicTest>("Enter Topic (MATH, ENGLISH, GEOGRAPHY, GRAMMAR, TECHNOLOGY): ");
            DateTime date;
            while (true)
            {
                Console.Write("Enter Date: ");
                if (DateTime.TryParse(Console.ReadLine(), out date))
                    break;
                Console.WriteLine("Invalid date. Please try again.");
            }
            int numberOfQuestions = ReadInt("Enter Number Of Questions: ");
            create(s_dal.Tests, () => new Test(0, topic, date, numberOfQuestions));
        }

        private static void CreateQuestionForStudent()
        {
            int studentId = ReadInt("Enter Student ID: ");
            int testId = ReadInt("Enter Test ID: ");
            int questionId = ReadInt("Enter Question ID: ");
            int examineeAnswerId = ReadInt("Enter Examinee Answer ID: ");
            create(s_dal.StudentQuestions, () => new StudentQuestion(0, studentId, testId, questionId, examineeAnswerId));
        }

        private static void UpdateAnswer()
        {
            int id = ReadInt("Enter Answer ID: ");
            int questionId = ReadInt("Enter Question ID: ");
            Console.Write("Enter Answer Content: ");
            string content = Console.ReadLine() ?? string.Empty;
            update(s_dal.Answers, () => new Answer(id, questionId, content));
        }

        private static void UpdateQuestion()
        {
            int id = ReadInt("Enter Question ID: ");
            ExamTopicQuestion topic = ReadEnum<ExamTopicQuestion>("Enter Topic (MATH, ENGLISH, TECHNOLOGY): ");
            Console.Write("Enter Question Content: ");
            string content = Console.ReadLine() ?? string.Empty;
            int correctAnswerId = ReadInt("Enter Correct Answer ID: ");
            update(s_dal.Questions, () => new Question(id, topic, content, correctAnswerId));
        }

        private static void UpdateStudent()
        {
            int id = ReadInt("Enter Student ID: ");
            Console.Write("Enter Student Name: ");
            string name = Console.ReadLine() ?? string.Empty;
            int testId = ReadInt("Enter Test ID: ");
            int score = ReadInt("Enter Score: ");
            update(s_dal.Students, () => new Student(id, name, testId, score));
        }

        private static void UpdateTest()
        {
            int id = ReadInt("Enter Test ID: ");
            ExamTopicTest topic = ReadEnum<ExamTopicTest>("Enter Topic (MATH, ENGLISH, GEOGRAPHY, GRAMMAR, TECHNOLOGY): ");
            DateTime date;
            while (true)
            {
                Console.Write("Enter Date: ");
                if (DateTime.TryParse(Console.ReadLine(), out date))
                    break;
                Console.WriteLine("Invalid date. Please try again.");
            }
            int numberOfQuestions = ReadInt("Enter Number Of Questions: ");
            update(s_dal.Tests, () => new Test(id, topic, date, numberOfQuestions));
        }

        private static void UpdateQuestionForStudent()
        {
            int id = ReadInt("Enter StudentQuestion ID: ");
            int studentId = ReadInt("Enter Student ID: ");
            int testId = ReadInt("Enter Test ID: ");
            int questionId = ReadInt("Enter Question ID: ");
            int examineeAnswerId = ReadInt("Enter Examinee Answer ID: ");
            update(s_dal.StudentQuestions, () => new StudentQuestion(id, studentId, testId, questionId, examineeAnswerId));
        }

        private static void GetAnswer()
        {
            Console.Write("Enter Answer ID: ");
            int id = Convert.ToInt32(Console.ReadLine());
            var answer = s_dal.Answers.Read(id);
            Console.WriteLine(answer is null ? "Answer not found." : answer.ToString());
        }

        private static void GetQuestion()
        {
            Console.Write("Enter Question ID: ");
            int id = Convert.ToInt32(Console.ReadLine());
            var question = s_dal.Questions.Read(id);
            Console.WriteLine(question is null ? "Question not found." : question.ToString());
        }

        private static void GetStudent()
        {
            Console.Write("Enter Student ID: ");
            int id = Convert.ToInt32(Console.ReadLine());
            var student = s_dal.Students.Read(id);
            Console.WriteLine(student is null ? "Student not found." : student.ToString());
        }

        private static void GetTest()
        {
            Console.Write("Enter Test ID: ");
            int id = Convert.ToInt32(Console.ReadLine());
            var test = s_dal.Tests.Read(id);
            Console.WriteLine(test is null ? "Test not found." : test.ToString());
        }

        private static void GetQuestionForStudent()
        {
            Console.Write("Enter StudentQuestion ID: ");
            int id = Convert.ToInt32(Console.ReadLine());
            var studentQuestion = s_dal.StudentQuestions.Read(id);
            Console.WriteLine(studentQuestion is null ? "StudentQuestion not found." : studentQuestion.ToString());
        }


    }
}