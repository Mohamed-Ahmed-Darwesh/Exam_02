using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace Exam_2.question
{
    public abstract class Question
    {
        public static readonly string? Header;
        public string? Body { get; set; }
        public Answer[]? Answers { get; set; }
        public int Mark { get; set; }
        public int RightAnswer { get; set; }
        protected Question(string? body, int mark, int rightAnswer)
        {
            if (body is not null)
            {
                Body = body;
                Mark = mark;
                RightAnswer = rightAnswer;
            }

        }

    }
    public class McqQuestion : Question
    {
        public static readonly new string? Header = "Mcq Question";
        public McqQuestion(string? body, int mark, int rightAnswer, Answer[] inputAnswers):base(body, mark,rightAnswer)
        {
            if (inputAnswers is not null)
            {
                
                Answers = new Answer[3];
                for (int i = 0; i < 3; i++)
                {
                    Answers[i] = inputAnswers[i];
                }
            }
        }
    }
    public class TrueOrFalseQuestion : Question
    {
         public static readonly new string? Header = "True | False Question";
        public TrueOrFalseQuestion(string? body,int mark , int rightAnswer):base(body,mark,rightAnswer)
        {
            Answers = new Answer[2];
            Answers[0] = new Answer(1, "True");
            Answers[1] = new Answer(2, "False");
        }
    }
}
