using System;

namespace Garagev1.Vehicles;

public class Car : Vehicle
{

  private int numberOfDoors;

  public int NumberOfDoors
  {
    get {return numberOfDoors;}
    set
    {
      numberOfDoors = value;
    }
  }

  public Car(string registryNumber, string color, int numberOfWheels, int numberOfDoors) : base(registryNumber, color, numberOfWheels)
  {
    this.NumberOfDoors = numberOfDoors;
  }

  public override string DisplayDetails()
  {
    return $"{GetType().Name}\nRegistry Number: {RegistryNumber}\nColor:{Color}\nNumber Of Wheels: {NumberOfWheels}\nNumber of Doors: {NumberOfDoors}\n";
  }
}
