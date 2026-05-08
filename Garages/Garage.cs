using System;
using Garagev1.Vehicles;

namespace Garagev1.Garages;

public class Garage
{
  private static Vehicle[] vehicles;
  public Vehicle[] Vehicles
  {
    get {return vehicles;}
    set
    {
      vehicles = value;
    }
  }

  public Garage(int sizeOfGarage)
  {
    this.Vehicles = new Vehicle[sizeOfGarage];
  }

  public void CreateNewGarage()
  {
    
  }

  public void ListAllVehicles()
  {
    Console.WriteLine("Current Vehicles in the garage: ");
    foreach (var v in Vehicles)
    {
      
      Console.WriteLine(v.DisplayDetails());

    }
  }

  // public void AddNewVehicle(Vehicle newVehicle)
  // {
  //   for (int i = 0; i < Vehicles.Length; i++)
  //   {
  //     if (Vehicles[i] == null)
  //     {
  //       Vehicles[i] = newVehicle;
  //       break;
  //     }
  //     Console.WriteLine("Oh no! The garage is full!");
  //   }
  // }

}
