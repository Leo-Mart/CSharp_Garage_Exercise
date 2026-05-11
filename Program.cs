using Garagev1.Garages;
using Garagev1.UI;
using Garagev1.Utilities;
using Garagev1.Vehicles;


Garage[] garages = new Garage[3];
int currIndex = 0;
Menu.DisplaySplash();

string userSelection;
do
{
  Menu.DisplayStartMenu();

  userSelection = InputUtils.ValidateStringInput();

  switch (userSelection)
  {
    case "1":
      Garage newGarage = Menu.HandleCreateGarage();
      if (currIndex + 1 > garages.Length)
      {
        Array.Resize(ref garages, garages.Length + 5);
      }
      garages[currIndex] = newGarage;
      currIndex++;
      Menu.DisplayGarageMenu(newGarage);
      break;
    case "2":
      Console.WriteLine("Current garages: ");
      for (int i = 0; i < garages.Length; i++)
      {
        if (garages[i] == null)
        {
          continue;
        }

        Console.WriteLine($"{i}. {garages[i].Name}");
      }
      Console.WriteLine("Which garage do you wish to load?");
      Console.WriteLine("Enter it's number: ");      
      
      int choice = InputUtils.ValidateIntInput();

      Menu.DisplayGarageMenu(garages[choice]);
      break;
    case "9":
      break;
    default:
      ErrorUtils.PrintError("Unrecoqnized command, try again.");
      break;
  }
  
} while (userSelection !="9");


