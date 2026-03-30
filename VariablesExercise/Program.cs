using System;

namespace VariablesExercise
{
    public class Program
    {
        static void Main(string[] args)
        {
            int numberOfBedrooms = 5;
            int numberOfBathrooms = 3;
            char numberOfAcres = '7';
            bool has3CarGarage = true;
            double maxAcres = 10.5;
            decimal minAcres = 5.5m;

            string dreamHome = "My dream home has the following:";


            Console.WriteLine($"{dreamHome} {numberOfBedrooms} bedrooms, {numberOfBathrooms} bathrooms, ideally {numberOfAcres} acres");
            Console.WriteLine($"has a 3 Car Garage = {has3CarGarage}, a maximum of {maxAcres} acres, and has a minimum of {minAcres} acres");
            Console.ReadLine();

        }
    }
}

