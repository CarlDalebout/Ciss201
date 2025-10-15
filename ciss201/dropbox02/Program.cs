// Carl Daleobut
// Ciss 201 Agile Software Development
// Fall 2025
// Sep 3, 2025

const double burger_price = 1.50;
const double fries_price = 1.20;
const double drink_price = 1.00;

int burgers;
int fries;
int drinks;

Console.Write("How many burgers would you like?\n");
burgers = int.Parse(Console.ReadLine());

Console.Write("How many servings of fries would you like?\n");
fries = int.Parse(Console.ReadLine());

Console.Write("How many cups of drink would you like?\n");
drinks = int.Parse(Console.ReadLine());

double total = (burgers * burger_price) + (fries * fries_price) + (drinks * drink_price);
Console.Write($"The total cost is ${total:F2}\n");
