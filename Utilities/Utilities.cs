using System;

namespace Garagev1.Utilities;

internal class InputUtils
{

  public static string ValidateStringInput()
  {
    Console.Write(">  ");
    string? userInput = Console.ReadLine() ?? "";

    if (string.IsNullOrEmpty(userInput))
    {
      Console.WriteLine("Please enter a valid choice!");
      ValidateStringInput();
    } 

    return userInput.ToLower().Trim();
  }

  public static int ValidateIntInput()
  {
    Console.Write(">  ");
    bool success = int.TryParse(Console.ReadLine(), out int userInput);


    if (!success)
    {
      Console.WriteLine("Please enter a valid choice!");
      ValidateIntInput();
    }

    return userInput;
  }

}
