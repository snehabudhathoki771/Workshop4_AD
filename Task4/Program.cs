using System;

namespace Task4
{
    class Program
    {
        static void Main(string[] args)
        {
            //default constructor
            Player player1 = new Player();
            player1.playerName = "Sohan";
            player1.level = 1;
            player1.health = 100;
            Console.WriteLine("\nPlayer 1 info:");
            player1.DisplayInfo();

            //parameterized constructor
            Player player2 = new Player("Sneha", 5, 200);
            Console.WriteLine("\nPlayer 2 info:");
            player2.DisplayInfo();

            Console.ReadLine();
        }
    }
}
