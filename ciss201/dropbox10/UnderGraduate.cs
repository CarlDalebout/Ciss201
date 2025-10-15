// Carl Dalebout
// CISS 201 Agile Software Development
// October. 6, 2025

namespace dropbox08
{
  internal class Undergraduate: Student
  {
    public Undergraduate(string studentId, string name, int score)
        : base(studentId, name, score)
    {}

    // method
    public override string GetLetterGrade()
    {
      string letterGrade;
      if (Score >= 94)
        letterGrade = "A";
      else if (Score >= 90)
        letterGrade = "A-";
      else if (Score >= 87)
        letterGrade = "B+";
      else if (Score >= 84)
        letterGrade = "B";
      else if (Score >= 80)
        letterGrade = "B-";
      else if (Score >= 77)
        letterGrade = "C+";
      else if (Score >= 74)
        letterGrade = "C";
      else if (Score >= 70)
        letterGrade = "C-";
      else if (Score >= 67)
        letterGrade = "D+";
      else if (Score >= 64)
        letterGrade = "D";
      else if (Score >= 60)
        letterGrade = "D-";
      else
        letterGrade = "F";
      return letterGrade;
    }

    //ToString
    public override string ToString()
    {
      string str;
      str = base.ToString() + $" Letter grade: {GetLetterGrade()}";
      return str;
    }
  }
}
