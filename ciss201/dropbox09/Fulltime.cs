// Carl Dalebout
// CISS 201 Agile Software Development
// October. 6, 2025

namespace dropbox08
{
  internal class Fulltime:employee
  {
    private int salary;

    // properties
    public int Salary
    {
      get {return salary;}
      set {salary = value;}
    }

    // constructor
    public Fulltime (string employeeId, string name, int salary)
      :base (employeeId, name)
    {
      Salary = salary;
    }
    
    // method
    public string GetWeeklyPaid()
    {
      return Salary / 52;
    }
    public override string ToString()
    {
      string str;
      str = base.ToString() + $" Weekly Paid: {GetWeeklyPaid()}";
      return str;
    }
  }
}
