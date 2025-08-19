using Exam_2.classes;
using System;

class Program
{
    static void Main()
    {
        bool Flag;
        int SubId, StartExam;
        string? SubName;
        do
        {
            Console.Write("Subject Id: ");
            Flag = int.TryParse(Console.ReadLine(), out SubId);
        }
        while (!Flag || SubId < 1);
        do
        {
            Console.WriteLine("Subject Name: ");
            SubName = Console.ReadLine();
        }
        while (SubName is null || SubName.Length < 2);

        Subject subject = new Subject(SubId, SubName);
        Console.WriteLine($"\n{subject}");
        subject.CreateExam();
        Console.Clear();
        do
        {
            Console.Write("Do you want to start the exam ? ");
            Console.WriteLine("1.Yes");
            Console.WriteLine("2.No");
            Flag = int.TryParse(Console.ReadLine(), out StartExam);
        }
        while (!Flag || (StartExam != 2 && StartExam != 1));

        if (StartExam == 1)
        {
            subject.StartExam();
        }


    }
}
