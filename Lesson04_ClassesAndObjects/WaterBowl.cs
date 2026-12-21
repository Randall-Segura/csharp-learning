using System;
using System.Collections.Generic;
using System.Text;

namespace Lesson04_ClassesAndObjects
{
    internal class WaterBowl
    {


        public string Location { get; }

        public int CapacityMl { get; }

        public int CurrentMl { get; private set; }

        public double LevelPercent => CurrentMl * 100.0 / CapacityMl;

        public bool NeedsRefill => LevelPercent < 25;


        public WaterBowl(string location, int capacityM1)
        {
            Location = location;
            CapacityMl = capacityM1;
            CurrentMl = 0;
            
        }

        public void Fill(int ml)
        {
            if (ml <= 0)
            {
                Console.WriteLine("Amount must be positive.");
            }
            else if (ml+CurrentMl > CapacityMl)
            {
                CurrentMl = CapacityMl;
                Console.WriteLine("Bowl is full.");
            }
            else
            {
                CurrentMl += ml;
            }
        }

        public void Drink(int ml)
        {
            if (ml <= 0)
            {
                Console.WriteLine("Amount must be positive.");
            }
            else if (ml > CurrentMl)
            {
                Console.WriteLine("Not enough water.");
            }
            else
            {
                CurrentMl -= ml;
            }
        }

        public string Status()
        {
            return $"{Location}: {CurrentMl}/{CapacityMl} ml ({LevelPercent:F0}%) - Refill: {NeedsRefill}";
        }
    }
}
