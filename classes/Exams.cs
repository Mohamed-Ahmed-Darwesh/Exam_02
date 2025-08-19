using Exam_2.question;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_2.classes
{
    #region Base_Exam_class
    public abstract class Exams
    {
        public Question[]? Questions;
        protected int TotalMarks;
        protected int ObtainedMarks;
        protected DateTime StartTime, EndTime;

        public abstract void CreateExam();

        protected int GetValidatedInput(string message, int min, int max)
        {
            int value;
            bool valid;
            do
            {
                Console.Write(message);
                valid = int.TryParse(Console.ReadLine(), out value);
            }
            while (!valid || value < min || value > max);

            return value;
        }

        protected string GetNonEmptyString(string message)
        {
            string? input;
            do
            {
                Console.Write(message);
                input = Console.ReadLine();
            }
            while (string.IsNullOrWhiteSpace(input));
            return input;
        }

        public virtual void ShowExam()
        {
            if (Questions == null || Questions.Length == 0)
            {
                Console.WriteLine("no exam created yet");
                return;
            }

            int[] UserAnswers = new int[Questions.Length];
            ObtainedMarks = 0;
            TotalMarks = 0;
            StartTime = DateTime.Now;

            for (int i = 0; i < Questions.Length; i++)
            {
                Question q = Questions[i];
                TotalMarks += q.Mark;

                Console.WriteLine($"\nQ{i + 1}: {q.Body}   (marks: {q.Mark})");

                for (int j = 0; j < q.Answers?.Length; j++)
                    Console.WriteLine($"{q.Answers[j].AnswerId}. {q.Answers[j].AnswerName}");

                UserAnswers[i] = GetValidatedInput("Your answer: ", 1, q.Answers?.Length ?? 1);

                if (UserAnswers[i] == q.RightAnswer)
                    ObtainedMarks += q.Mark;
            }

            EndTime = DateTime.Now;
            TimeSpan duration = EndTime - StartTime;

            Console.Clear();
            Console.WriteLine($"\nyour final grade is: {ObtainedMarks} out of {TotalMarks}");
            Console.WriteLine($"time taken: {duration.Minutes} minutes {duration.Seconds} seconds");

            for (int i = 0; i < Questions.Length; i++)
            {
                Question q = Questions[i];
                Console.WriteLine($"Q{i + 1}. {q.Body}");
                Console.WriteLine($"your answer   => {q.Answers?[UserAnswers[i] - 1].AnswerName}");
                Console.WriteLine($"correct answer => {q.Answers?[q.RightAnswer - 1].AnswerName}");
            }
        }
    }

    #endregion

    public class PracticalExam : Exams
    {
        public override void CreateExam()
        {
            int duration = GetValidatedInput("enter exam time (30–100): ", 30, 100);
            int numQuestions = GetValidatedInput("enter number of questions: ", 1, 50);

            Questions = new Question[numQuestions];

            for (int i = 0; i < numQuestions; i++)
            {
                string body = GetNonEmptyString("enter question body: ");
                int marks = GetValidatedInput("how many marks ", 1, 50);

                Answer[] answers = new Answer[3];
                for (int j = 0; j < 3; j++)
                    answers[j] = new Answer(j + 1, GetNonEmptyString($"Answer {j + 1}: "));

                int right = GetValidatedInput("which is the right answer (1–3) ", 1, 3);

                Questions[i] = new McqQuestion(body, marks, right, answers);
            }
        }
    }

    public class FinalExam : Exams
    {
        public override void CreateExam()
        {
            int duration = GetValidatedInput("enter exam time (30–180): ", 30, 180);
            int numQuestions = GetValidatedInput("enter number of questions: ", 1, 50);

            Questions = new Question[numQuestions];

            for (int i = 0; i < numQuestions; i++)
            {
                int type = GetValidatedInput("enter type (1:MCQ, 2:True/False): ", 1, 2);

                string body = GetNonEmptyString("enter question body: ");
                int marks = GetValidatedInput("how many marks ", 1, 50);

                if (type == 1)
                {
                    Answer[] answers = new Answer[3];
                    for (int j = 0; j < 3; j++)
                        answers[j] = new Answer(j + 1, GetNonEmptyString($"answer {j + 1}: "));
                    int right = GetValidatedInput("which is correct (1–3) ", 1, 3);
                    Questions[i] = new McqQuestion(body, marks, right, answers);
                }
                else
                {
                    int right = GetValidatedInput("correct answer (1:True, 2:False): ", 1, 2);
                    Questions[i] = new TrueOrFalseQuestion(body, marks, right);
                }
            }
        }
    }


}
