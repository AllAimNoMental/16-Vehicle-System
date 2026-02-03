using Class1;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Class1
{
    public class Vehicle
    {
        public void StartEngine()
        {
            Console.WriteLine("Engine started");
        }
        public void StopEngine()
        {
            Console.WriteLine("Engine stopped");
        }

    }
    class Car : Vehicle
    {

        public void PlayRadio()
        {
            Console.WriteLine("Radio played");
        }
    }
    class Truck : Vehicle
    {
        public void LoadCargo()
        {
            Console.WriteLine("Cargo loaded");
        }
    }
    class Motorcycle()
    {
        public  void PopWheelie()
        {
            Console.WriteLine("Brum?");
        }
    }
}


//Base class: Vehicle with StartEngine() and StopEngine().

//Subclasses: Car(method: PlayRadio()), Truck(method: LoadCargo()), Motorcycle(method: PopWheelie()).

//Show inherited and unique method calls.

//Example Output:

//Truck truck = new Truck();
//truck.StartEngine(); // Output: Truck engine started
//truck.LoadCargo(); // Output: Truck cargo loaded
//Choose a submission type