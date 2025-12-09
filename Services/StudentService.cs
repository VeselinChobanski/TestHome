

namespace Test2;

public class StudentService : IStudentService
{
    private List<Student> _list;

    public StudentService()
    {
        _list = new List<Student>();
    }
    private bool IsConrain(string name)
    {
        bool result = false;
        foreach (var item in _list)
        {
            if (item.Name == name)
            {
                return true;
            }
        }
        return result;
    }
    public void AddStudent(string name, double grade)
    {
        if (IsConrain(name) == true)
        {
            throw new ArgumentException("Have a studets with that name.");
        }

        if (string.IsNullOrEmpty(name))
        {
            throw new ArgumentException("White space or NULL");
        }

        if (grade < 2)
        {
            throw new Exception("Negative grade or <2");
        }
        _list.Add(new Student(_list.Count + 1, name, grade));
    }

    public List<Student> GetAllStudents()
    {
        return _list;
    }

    public double GetAverageGrade()
    {
        double sum = 0;
        foreach(Student student in _list)
        {
            sum += student.Grade;
        }
        if(sum == 0)
        {
            return 0;
        }
        return sum / _list.Count;
    }

    public Student GetBestStudent()
    {
        if (_list.Count == 0)
        {
            return null;
        }
        Student bestStudent = _list[0];

        foreach (var item in _list)
        {
            if (item.Grade > bestStudent.Grade)
            {
                bestStudent = item;
            }
        }
        return bestStudent;
    }

    public void PrintAll()
    {
        foreach(Student student in _list)
        {
            Console.WriteLine($"{student.Id} {student.Name} {student.Grade}");
        }
    }
}
