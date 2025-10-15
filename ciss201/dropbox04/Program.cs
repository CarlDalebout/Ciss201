// Carl Dalebout
// CISS 201 Agile Software Development
// Sept. 17, 2025

using System;

double[] students = new double[6];

for(int i = 0; i < students.Length; i++)
{
  Console.WriteLine("Enter a BMI: ");
  students[i] = double.Parse(Console.ReadLine());
}

int numberOfUnderweight = 0;
int numberOfNormalweight = 0;
int numberOfOverweight = 0;
int numberOfObese = 0;

for(int i = 0; i < students.Length; i++)
{
  if (students[i] < 18.5)
  {
    numberOfUnderweight++;
  }
  else if (students[i] < 25)
  {
    numberOfNormalweight++;
  }
  else if (students[i] < 30)
  {
    numberOfOverweight++;
  }
  else
  {
    numberOfObese++;
  }
}

// display the result of the user
Console.WriteLine($"Number of Underweight students: {numberOfUnderweight}");
Console.WriteLine($"Number of Normalweight students: {numberOfNormalweight}");
Console.WriteLine($"Number of Overwieght students: {numberOfOverweight}");
Console.WriteLine($"Number of Obese studnets: {numberOfObese}");
Console.WriteLine($"Average: {students.Average():N2}");
Console.WriteLine($"Highest: {students.Max()}");
Console.WriteLine($"Lowest: {students.Min()}");

//display all students from low to high in a row
foreach(int bmi in students.OrderBy(x => x))
{
  Console.Write(bmi+ " \n");
}
