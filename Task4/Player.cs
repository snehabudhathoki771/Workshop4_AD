using System;
using System.Collections.Generic;
using System.Text;

namespace Task4
{
    public class Player
    {
        public string? playerName;
        public int? level;
        public int? health;

        //Creating default constructor
        public Player()
        {
            Console.WriteLine("Default constructor has been called");
        }

        //Creating parameterized constructor
        public Player(string name, int lvl, int hp)
        {
            playerName = name;
            level = lvl;
            health = hp;
        }

        //Displaying method
        public void DisplayInfo()
        {
            Console.WriteLine($"Player Name: {playerName}");
            Console.WriteLine($"Level: {level}");
            Console.WriteLine($"Health: {health}");
        }
    }
}
