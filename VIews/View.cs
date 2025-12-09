
namespace Test2;

public class View
{
    private Controller _controller;

    public View()
    {
        _controller = new Controller();
    }

    public void Run()
    {
        Console.WriteLine("student grade app");
        while (true)
        {
            Console.WriteLine("1 add");
            Console.WriteLine("2 list");
            Console.WriteLine("3 best");
            Console.WriteLine("4 exit");
            var input = Console.ReadLine();

            if (input == "1")
            {
                Console.WriteLine("name:");
                var name = Console.ReadLine();
                Console.WriteLine("grade:");
                var grade = double.Parse(Console.ReadLine());

                _controller.AddStudent(name, grade);
            }
            else if (input == "2")
            {
                _controller.PrintAll();
            }
            else if (input == "3")
            {
                Student student = _controller.GetBestStudent();
                Console.WriteLine($"{student.Id} {student.Name} {student.Grade}");
            }
            else if (input == "4")
            {
                return;
            }
        }
    }

}
