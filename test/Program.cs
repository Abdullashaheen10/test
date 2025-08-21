using System;

namespace test
{

  
    public abstract class Question
    {
        public string Body { get; set; }
        public int Marks { get; set; }
        public string Header { get; set; }

        public Question(string body, int marks, string header)
        {
            Body = body;
            Marks = marks;
            Header = header;
        }

        public abstract void Display();
        public abstract bool CheckAnswer(string answer);
    }


    public class TrueFalseQuestion : Question
    {
        public bool Answer { get; set; }

        public TrueFalseQuestion(string body, int marks, string header, bool answer)
            : base(body, marks, header)
        {
            Answer = answer;
        }

        public override void Display()
        {
            Console.WriteLine($"{Header}: {Body} (True/False)");
        }

        public override bool CheckAnswer(string answer)
        {
            return bool.TryParse(answer, out bool userAnswer) && userAnswer == Answer;
        }
    }


    public class ChooseOneQuestion : Question
    {
        public string[] Options { get; set; }
        public string Answer { get; set; }

        public ChooseOneQuestion(string body, int marks, string header, string[] options, string answer)
            : base(body, marks, header)
        {
            Options = options;
            Answer = answer;
        }

        public override void Display()
        {
            Console.WriteLine($"{Header}: {Body}");
            for (int i = 0; i < Options.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {Options[i]}");
            }
        }

        public override bool CheckAnswer(string answer)
        {
            return answer.Equals(Answer, StringComparison.OrdinalIgnoreCase);
        }
    }


    public class QuestionList
    {
        private Question[] questions;
        private int count;

        public QuestionList(int size)
        {
            questions = new Question[size];
            count = 0;
        }

        public void Add(Question question)
        {
            if (count < questions.Length)
            {
                questions[count] = question;
                count++;
                LogQuestion(question);
            }
            else
            {
                Console.WriteLine("Cannot add more questions.");
            }
        }

        private void LogQuestion(Question question)
        {
            using (StreamWriter writer = new StreamWriter("questions_log.txt", true))
            {
                writer.WriteLine($"{question.Header}: {question.Body}");
            }
        }

        public Question[] GetQuestions()
        {
            return questions;
        }

        public int Count => count;
    }

    public abstract class Exam
    {
        public string Subject { get; set; }
        public int Time { get; set; }
        public int NumberOfQuestions { get; set; }

        public Exam(string subject, int time, int numberOfQuestions)
        {
            Subject = subject;
            Time = time;
            NumberOfQuestions = numberOfQuestions;
        }

        public abstract void ShowExam();
    }


    public class PracticeExam : Exam
    {
        public PracticeExam(string subject, int time, int numberOfQuestions)
            : base(subject, time, numberOfQuestions) { }

        public override void ShowExam()
        {
            Console.WriteLine($"Practice Exam in {Subject} for {Time} minutes.");
        }
    }


    public class FinalExam : Exam
    {
        public FinalExam(string subject, int time, int numberOfQuestions)
            : base(subject, time, numberOfQuestions) { }

        public override void ShowExam()
        {
            Console.WriteLine($"Final Exam in {Subject} for {Time} minutes.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            QuestionList questionList = new QuestionList(10);
            bool running = true;

            
            while (running)
            {
                Console.WriteLine("Select an option:");
                Console.WriteLine("1. Teacher: Create Exam");
                Console.WriteLine("2. Student: Take Exam");
                Console.WriteLine("3. Exit");
                Console.Write("Enter your choice: ");
                int choice = int.Parse(Console.ReadLine());

                if (choice == 1)
                {
                    CreateExam(questionList);
                }
                else if (choice == 2)
                {
                    TakeExam(questionList);
                }
                else if (choice == 3)
                {
                    running = false;
                }
                else
                {
                    Console.WriteLine("Invalid choice. Please try again.");
                }
            }
        }

        static void CreateExam(QuestionList questionList)
        {
            Console.Write("Enter the subject of the exam: ");
            string subject = Console.ReadLine();
            Console.Write("Enter the time for the exam (in minutes): ");
            int time = int.Parse(Console.ReadLine());

            bool addingQuestions = true;
            while (addingQuestions)
            {
                Console.WriteLine("Select question type:");
                Console.WriteLine("1. True/False");
                Console.WriteLine("2. Choose One");
                Console.WriteLine("3. Done Adding Questions");
                int questionType = int.Parse(Console.ReadLine());

                if (questionType == 1)
                {

                    Console.Write("Enter the question body: ");
                    string tfBody = Console.ReadLine();
                    Console.Write("Enter the marks: ");
                    int tfMarks = int.Parse(Console.ReadLine());
                    Console.Write("Enter the header: ");
                    string tfHeader = Console.ReadLine();
                    Console.Write("Enter the answer (true/false): ");
                    bool tfAnswer = bool.Parse(Console.ReadLine());
                    questionList.Add(new TrueFalseQuestion(tfBody, tfMarks, tfHeader, tfAnswer));
                }
                else if (questionType == 2)
                {
                
                    Console.Write("Enter the question body: ");
                    string coBody = Console.ReadLine();
                    Console.Write("Enter the marks: ");
                    int coMarks = int.Parse(Console.ReadLine());
                    Console.Write("Enter the header: ");
                    string coHeader = Console.ReadLine();
                    Console.Write("Enter the number of options: ");
                    int optionCount = int.Parse(Console.ReadLine());
                    string[] options = new string[optionCount];
                    for (int i = 0; i < optionCount; i++)
                    {
                        Console.Write($"Enter option {i + 1}: ");
                        options[i] = Console.ReadLine();
                    }
                    Console.Write("Enter the correct answer: ");
                    string coAnswer = Console.ReadLine();
                    questionList.Add(new ChooseOneQuestion(coBody, coMarks, coHeader, options, coAnswer));
                }
                else if (questionType == 3)
                {
                    addingQuestions = false;
                }
                else
                {
                    Console.WriteLine("Invalid choice. Please try again.");
                }
            }

            Console.WriteLine("Exam created successfully!");
        }

        static void TakeExam(QuestionList questionList)
        {
            if (questionList.Count == 0)
            {
                Console.WriteLine("No questions available. Please create an exam first.");
                return;
            }

            int totalScore = 0;
            int totalMarks = 0;

           
            Question[] questions = questionList.GetQuestions();
            for (int i = 0; i < questionList.Count; i++)
            {
                if (questions[i] != null)
                {
                    questions[i].Display();
                    Console.Write("Your answer: ");
                    string studentAnswer = Console.ReadLine();

                   
                    if (questions[i].CheckAnswer(studentAnswer))
                    {
                        totalScore += questions[i].Marks;
                    }
                    else if (!questions[i].CheckAnswer(studentAnswer))
                    {
                        Console.WriteLine("Wrong answer!");
                    }

                    totalMarks += questions[i].Marks;
                }
            }

            Console.WriteLine($"Your total score: {totalScore} out of {totalMarks}");
        }
    }
}

