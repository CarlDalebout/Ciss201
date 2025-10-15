// Carl Dalebout
// CISS 201 Agile Software Development
// Sept. 29, 2025


using System;

namespace dropbox06
{
  public class Student
  {
    private string name_;
    private int score_;

    public Student(string name, int score)
    {
      Name = name;
      Score = score;
    }

    public string Name
    {
      get { return name_; }
      set { name_ = value; }
    }

    public int Score
    {
      get { return score_; }
      set { score_ = value; } 
    }

    public char GetLetterGrade()
    {
      char letterGrade;

      if (Score >= 90)
      {
        letterGrade = 'A';
      }
      else if (Score >= 80)
      {
        letterGrade = 'B';
      }
      else if (Score >= 70)
      {
        letterGrade = 'C';
      }
      else if (Score >= 60)
      {
        letterGrade = 'D';
      }
      else
      {
        letterGrade = 'F';
      }

      return letterGrade;
    }

    public override string ToString()
    {
      string str;
      str = $"Name: {Name}, Letter Grade: {GetLetterGrade()}";
      return str;
    }
  }
}
