using System;
namespace MyApplication
{
    class Student
    {
        private string name = "Sheeeran";

        private void print()
        {
            Console.WriteLine("Hello from student class");
        }

        class Program
        {
            static void Main(string[] args)
            {
                Student student1 = new Student();
                Console.WriteLine("Name : " + student1.name);
                student1.print();
                Console.ReadLine();
            }
        }
    }
}
