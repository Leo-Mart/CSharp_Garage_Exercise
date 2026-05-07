using System;

namespace Garagev1.Vehicles;

public class Car : Vehicle
{

  private int _numberOfDoors;

  public int NumberOfDoors {get; set;}

  public Car(string registryNumber, string color, int numberOfWheels, int numberOfDoors) : base(registryNumber, color, numberOfWheels)
  {
    this.NumberOfDoors = numberOfDoors;
  }

  public override string DisplayDetails()
  {
    return $"{RegistryNumber} {Color} {NumberOfWheels} {NumberOfDoors}";
  }
}
