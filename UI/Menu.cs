using System;
using Garagev1.Garages;
using Garagev1.Utilities;
using Garagev1.Vehicles;

namespace Garagev1.UI;

public class Menu
{


  public static void DisplaySplash()
  {
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("***********************************");
    Console.WriteLine("*********** The Garage ************");
    Console.WriteLine("***********************************\n\n");
  }

  public static void DisplayStartMenu()
  {
    Console.WriteLine("********************");
    Console.WriteLine("* Select an action *");
    Console.WriteLine("********************\n");

    Console.WriteLine("1: Create a garage");
    Console.WriteLine("9: Quit application");
  }

  public static Garage DisplayCreateGarageMenu()
  {
    Console.WriteLine("How many vehicles should the garage fit?");

    int garageSize = Utilities.Utilities.ValidateIntInput();

    Garage garage = new Garage(garageSize);

    Console.WriteLine("Would you like to add vehicles as well? yes/no");

    string choice = Utilities.Utilities.ValidateStringInput();

    if (choice == "no")
    {
      Console.WriteLine("Ok, no vehicles will be added to the garage at this point.");
      Console.WriteLine("You can add new vehicles in the next menu.");
      return garage;
    }

    Console.WriteLine("How many vehicles would you like to add?.");
    Console.WriteLine($"Enter a number between 1 and {garageSize}");

    int numberOfVehicles = Utilities.Utilities.ValidateIntInput();

    if (numberOfVehicles > garageSize)
    {
      Console.WriteLine("Nope that is bigger than the garage.");
      // handle this gracefully
      return garage;
    } else if (numberOfVehicles < 0)
    {
      Console.WriteLine("Nope. You can add negative amount of vehicles");
      // handle this gracefully.
      return garage;
    }

    for (int i = 1; i <= garageSize; i++)
    {
      Console.WriteLine("What type of vehicle is it? ");
      string vehicleType = Utilities.Utilities.ValidateStringInput();

      Console.WriteLine("Enter a registry number for the vehicle: ");
      string registryNumber = Utilities.Utilities.ValidateStringInput();

      Console.WriteLine("Enter a color for the vehicle: ");
      string color = Utilities.Utilities.ValidateStringInput();

      Console.WriteLine("Enter the number of wheels for the vehicle: ");
      int numberOfWheels = Utilities.Utilities.ValidateIntInput();

      switch (vehicleType)
      {
        case "car":
          Console.WriteLine("Enter the number of doors for the car: ");
          int numberOfDoors = Utilities.Utilities.ValidateIntInput();
          Car newCar = new Car(registryNumber, color, numberOfWheels, numberOfDoors);
          garage.Vehicles[i-1] = newCar;
          break;
        default:
          Console.WriteLine("Only car is implemented ");
          break;
      }         
    }

    Console.WriteLine("New Garage successfully made!");
    return garage;   
    
  }

  public static void DisplayGarageMenu()
  {
    Console.ForegroundColor = ConsoleColor.White;
    Console.WriteLine("********************");
    Console.WriteLine("* Select an action *");
    Console.WriteLine("********************");
    
    Console.WriteLine("1: Add new vehicle");
    Console.WriteLine("2: Remove vehicle");
    Console.WriteLine("3: View all vehicles in the garage");
    Console.WriteLine("4: List available vehicle types");
    Console.WriteLine("5: Find vehicle by registrynumber");
    Console.WriteLine("6: Find vehicle by search term");
    Console.WriteLine("9: Quit application");
    


  }

}
