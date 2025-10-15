// Carl Dalebout
// CISS 201 Agile Software Development
// October. 6, 2025

namespace dropbox08
{
  public class Program
  {
    static void Main()
    {
      List<Student> students = new List<Student>();
      Undergraduate ud1 = new Undergraduate("111", "Alex", 98);
      students.Add(ud1);
      Undergraduate ud2 = new Undergraduate("222", "Bob", 88);
      students.Add(ud2);
      Graduate g1 = new Graduate("333", "Chuck", 76);
      students.Add(g1);
      Graduate g2 = new Graduate("444", "Dan", 56);
      students.Add(g2);
      foreach(Student  student in students)
      {
        Console.WriteLine(student);
      }
    }
  }
}
