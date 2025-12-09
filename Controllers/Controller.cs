
namespace Test2;

public class Controller
{
    private StudentService _service;

	public Controller()
	{
		_service = new StudentService();
	}
    public void AddStudent(string name, double grade)
    {
		try
		{
			_service.AddStudent(name, grade);
		}
		catch (Exception ex)
		{
            Console.WriteLine(ex.Message);
		}
    }

    public List<Student> GetAllStudents()
	{
		return _service.GetAllStudents();
	}

    public double GetAverageGrade()
	{
		return _service.GetAverageGrade();
	}
    public Student GetBestStudent()
	{
		return _service.GetBestStudent();
	}
	public void PrintAll()
	{
		_service.PrintAll();
	}

}
