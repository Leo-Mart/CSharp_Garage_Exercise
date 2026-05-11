using System;
using System.Drawing;
using Garagev1.Utilities;
using Garagev1.Vehicles;

namespace Garagev1.Garages;

public class Garage
{
  private string name;
  private Vehicle[] vehicles;
  public Vehicle[] Vehicles
  {
    get {return vehicles;}
    set
    {
      vehicles = value;
    }
  }

  public string Name
  {
    get {return name;}
    set
    {
      name = value;
    }
  }

  public Garage(int sizeOfGarage, string name)
  {
    Vehicles = new Vehicle[sizeOfGarage];
    Name = name;
  }

  public void ListAllVehicles()
  {
    if (CheckForAvailableSpaces() == Vehicles.Length)
    {
      ErrorUtils.PrintError("There are currently no vehicles in the garage!");

    }

    Console.WriteLine("Current Vehicles in the garage: ");
    foreach (var v in Vehicles)
    {
      if (v == null)
      {
        continue;
      }
      Console.WriteLine(v.DisplayDetails());

    }
  }

  public void AddNewVehicle(Vehicle newVehicle)
  {
    int availableSpace = CheckForAvailableSpaces();
    if (availableSpace == 0)
    {
      Console.WriteLine("Oh no, the garage is full!");
    }
    
    for (int i = 0; i <= Vehicles.Length; i++)
    {
      if (Vehicles[i] == null)
      {
        Vehicles[i] = newVehicle;
        Console.WriteLine("Vehicle was added successfully!");
        return;
      }
      else
      {
        continue;
      }
    }
  }

  public Vehicle FindVehicleByRegistrationNumber(string regNumber)
  {
    var foundIndex = Array.FindIndex(Vehicles, v => v != null && v.RegistryNumber == regNumber);
    if (foundIndex == -1)
    {
      ErrorUtils.PrintError("Could not find a vehicle with that registration number.");
      return null;
    }

    Console.WriteLine("Found vehicle");
    return Vehicles[foundIndex];

  }

  public void RemoveVehicleByRegistrationNUmber(string regNumber)
  {
    var foundIndex = Array.FindIndex(Vehicles, v => v != null && v.RegistryNumber == regNumber);
    if (foundIndex == -1)
    {
      ErrorUtils.PrintError("Could not find a vehicle with that registration number.");
      return;
    }

    Vehicles[foundIndex] = null;
    Console.WriteLine($"Vehicle with registration number: {regNumber} has been removed");
  }

  public int CheckForAvailableSpaces()
  {
    Vehicle[] availableSpots = Array.FindAll(Vehicles, v => v == null);
    return availableSpots.Length;
    
  }

  public void CountVehicleTypes()
  {
    int amountOfCars = 0;
    int amountOfBuses = 0;
    int amountOfAirPlanes = 0;
    int amountOfBoats = 0;
    int amountOfMotorcycles = 0;
    foreach (var v in Vehicles)
    {
      if (v == null)
      {
        continue;
      }
      else if (v.GetType() == typeof(Car))
      {
        amountOfCars++;
      }
      else if (v.GetType() == typeof(Bus))
      {
        amountOfBuses++;
      }
      else if (v.GetType() == typeof(Airplane))
      {
        amountOfAirPlanes++;
      }
      else if (v.GetType() == typeof(Boat))
      {
        amountOfBoats++;
      }
      else if (v.GetType() == typeof(Motorcycle))
      {
        amountOfMotorcycles++;
      }
    }

    Console.WriteLine("Currently these vehicles are parked in the garage: ");
    Console.WriteLine($"Cars: {amountOfCars}");
    Console.WriteLine($"Buses: {amountOfBuses}");
    Console.WriteLine($"Airplanes: {amountOfAirPlanes}");
    Console.WriteLine($"Boats: {amountOfBoats}");
    Console.WriteLine($"Motorcycles: {amountOfMotorcycles}");
  }

  public Vehicle[] SearchForVehiclesBySearchTerm(string type, string color, int wheels)
  {

    
    if (!string.IsNullOrEmpty(type) && type == "vehicle" && !string.IsNullOrEmpty(color) && wheels != 0)
    {
      return Array.FindAll(Vehicles, v => v != null && v.Color == color && v.NumberOfWheels == wheels && v.GetType().BaseType == typeof(Vehicle));  
    } 
    else if (!string.IsNullOrEmpty(type) && type == "vehicle" && !string.IsNullOrEmpty(color))
    {
      return Array.FindAll(Vehicles, v => v != null && v.Color == color && v.GetType().BaseType == typeof(Vehicle));  
    } 
    else if (!string.IsNullOrEmpty(type) && type == "vehicle")
    {
      return Array.FindAll(Vehicles, v => v != null && v.GetType().BaseType == typeof(Vehicle));  
    } 
    else if (!string.IsNullOrEmpty(type) && !string.IsNullOrEmpty(color) && wheels != 0)
    {
      return Array.FindAll(Vehicles, v => v != null && v.Color == color && v.NumberOfWheels == wheels && v.GetType().Name.Equals(type, StringComparison.OrdinalIgnoreCase));      
    } 
    else if (!string.IsNullOrEmpty(type) && !string.IsNullOrEmpty(color))
    {
      return Array.FindAll(Vehicles, v => v != null && v.Color == color && v.GetType().Name.Equals(type, StringComparison.OrdinalIgnoreCase));  
    } 
    else if (!string.IsNullOrEmpty(type))
    {
      return Array.FindAll(Vehicles, v => v != null && v.GetType().Name.Equals(type, StringComparison.OrdinalIgnoreCase));       
    }

    return null;
  }
}
