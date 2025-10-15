// Carl Dalebout
// CISS 201 Agile Software Development
// Sept. 29, 2025

using dropbox06;

public class Program
{
  static void Main()
  {
    //create two student instances
    Student student1 = new Student("Lynn", 97);
    Student student2 = new Student("Bob", 87);
    // display the student data
    Console.WriteLine(student1);
    Console.WriteLine(student2);
  }
}
