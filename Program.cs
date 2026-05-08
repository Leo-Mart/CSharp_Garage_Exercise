using Garagev1.Garages;
using Garagev1.UI;
using Garagev1.Utilities;
using Garagev1.Vehicles;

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
      Menu.DisplayGarageMenu(newGarage);
      return;
    case "9":
      break;
    default:
      Console.WriteLine("Unrecoqnized command, try again.");
      break;
  }
  
} while (userSelection !="9");


