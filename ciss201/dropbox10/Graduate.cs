// Carl Dalebout
// CISS 201 Agile Software Development
// October. 6, 2025

namespace dropbox08
{
  internal class Graduate:Student
  {
    // constructor
    public Graduate (string studentId, string name, int score)
      :base (studentId, name, score)
    {}
    
    // method
    public override string GetLetterGrade()
    {
      string letterGrade;
      if (Score >= 90)
        letterGrade = "A";
      else if (Score >= 80)
        letterGrade = "B";
      else if (Score >= 70)
        letterGrade = "C";
      else if (Score >= 60)
        letterGrade = "D";
      else
        letterGrade = "F";
      return letterGrade;
    }
    public override string ToString()
    {
      string str;
      str = base.ToString() + $" letter Grade: {GetLetterGrade()}";
      return str;
    }
  }
}
