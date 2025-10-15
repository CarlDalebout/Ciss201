// Carl Dalebout
// CISS 201 Agile Software Development
// Sept. 15, 2025

// Example 3.7
// There are 6 students in a class, find out the number of A's, B's, C's, etc. 
using System;

int[] scores = new int[6];
Random random = new Random();

for(int i = 0; i < scores.Length; i++)
{
  scores[i] = random.Next(0, 100);
}

int numberOfA = 0;
int numberOfB = 0;
int numberOfC = 0;
int numberOfD = 0;
int numberOfF = 0;

for(int i = 0; i < scores.Length; i++)
{
  if (scores[i] >= 90)
  {
    numberOfA++;
  }
  if (scores[i] >= 80)
  {
    numberOfB++;
  }
  if (scores[i] >= 70)
  {
    numberOfC++;
  }
  if (scores[i] >= 60)
  {
    numberOfD++;
  }
  else
  {
    numberOfF++;
  }
}

// display the result of the user
Console.WriteLine($"Number of A's: {numberOfA}");
Console.WriteLine($"Number of B's: {numberOfB}");
Console.WriteLine($"Number of C's: {numberOfC}");
Console.WriteLine($"Number of D's: {numberOfD}");
Console.WriteLine($"Number of F's: {numberOfF}");
Console.WriteLine($"Average: {scores.Average():N2}");
Console.WriteLine($"Highest: {scores.Max()}");
Console.WriteLine($"Lowest: {scores.Min()}");

//display all scores from low to high in a row
foreach(int score in scores.OrderBy(x => x))
{
  Console.Write(score+ " \n");
}
