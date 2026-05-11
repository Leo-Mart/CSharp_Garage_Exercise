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
      ErrorUtils.PrintError("Please enter a valid choice!");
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
      ErrorUtils.PrintError("Please enter a valid choice!");
      ValidateIntInput();
    }

    return userInput;
  }

}

internal class ErrorUtils
{
  public static void PrintError(string errMsg)
  {
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"\n{errMsg}\n");
    Console.ResetColor();
  }
}
