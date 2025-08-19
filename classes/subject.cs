using System;

namespace Exam_2.classes
{
    public class Subject
    {
        public int SubjectId { get; }
        public string SubjectName { get; }
        public Exams Exam { get; }

        public Subject(int id, string name)
        {
            SubjectId = id;
            SubjectName = name;

            int choice;
            bool Flag;
            do
            {
                Console.WriteLine("Choose exam type: 1. Final  2. Practical");
                Flag = int.TryParse(Console.ReadLine(), out choice);
            }
            while (!Flag || (choice != 1 && choice != 2));

            if (choice == 1)
                Exam = new FinalExam();
            else
                Exam = new PracticalExam();
        }

        public void CreateExam() => Exam.CreateExam();
        public void StartExam() => Exam.ShowExam();

        public override string ToString()
        {
            return $"Subject: {SubjectName} (ID: {SubjectId}), Exam Type: {Exam.GetType().Name}";
        }
    }
}
