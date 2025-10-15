// Carl Dalebout
// CISS 201 Agile Software Development
// October. 6, 2025

namespace dropbox08
{
  internal abstract class Employee
  {
    private string employeeId;
    private string name;

    // properties
    public string EmployeeId
    {
      get {return employeeId;}
      set {employeeId = value;}
    }
    public string Name
    {
      get {return name;}
      set {name = value;}
    }

    // constructor
    public Employee(string employeeId, string name, int score)
    {
      EmployeeId = employeeId;
      Name = name;
    }

    // method

    public abstract string GetWeeklyPaid();

    public override string ToString()
    {
      string str;
      str = $"Name: {Name}";
      return str;
    }
  }
}
