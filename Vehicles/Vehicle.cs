using System;

namespace Garagev1.Vehicles;

public class Vehicle
{
  private string registryNumber;
  private string color;
  private int numberOfWheels;
 

  public string RegistryNumber {get; set;}
  public string Color {get; set;}
  public int NumberOfWheels {get; set;}


  public Vehicle(string registryNumber, string color, int numberOfWheels)
  {
    this.Color = color;
    this.RegistryNumber = registryNumber;
    this.NumberOfWheels = numberOfWheels;
    
  } 

  public virtual string DisplayDetails()
  {
    return $"{RegistryNumber} {Color} {NumberOfWheels}";
  }
}
