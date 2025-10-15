// Carl Dalebout
// CISS 201 Agile Software Development
// October. 6, 2025

namespace dropbox08
{
  internal abstract class Student
  {
    private string studentId;
    private string name;
    private int score;

    // properties
    public string StudentId
    {
      get {return studentId;}
      set {studentId = value;}
    }
    public string Name
    {
      get {return name;}
      set {name = value;}
    }
    public int Score
    {
      get {return score;}
      set {score = value;}
    }

    // constructor
    public Student(string studentId, string name, int score)
    {
      StudentId = studentId;
      Name = name;
      Score = score;
    }

    // method

    public abstract string GetLetterGrade();

    public override string ToString()
    {
      string str;
      str = $"Name: {Name} Score: {Score}";
      return str;
    }
  }
}
