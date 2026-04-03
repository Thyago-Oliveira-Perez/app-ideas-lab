Console.WriteLine("Enter your value:");
string userInput = Console.ReadLine();

if (userInput.Length > 8)
{
  Console.WriteLine("Invalid Input: Input must have maximum 8 digits");
}
else if (userInput.Any(e => e != '0' && e != '1'))
{
  Console.WriteLine("Invalid Input: Input must be a binary!");
}

double result = 0;
int j = 0;
for (int i = userInput.Length - 1; i >= 0 ; i--)
{
  var digit = int.Parse(userInput[i].ToString()) * Math.Pow(2, j);
  j++;
  result += digit;
}

Console.WriteLine($"Result: {result.ToString()}");