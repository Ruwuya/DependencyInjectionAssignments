using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLogicWithDependencies
{
    public class GameRunner : IGameEngine
    {
        public void Play()
        {
            Console.WriteLine("Welcome to the Game Runner!");
            Console.WriteLine("Please select a game to play:");
            Console.WriteLine("1. Guess the Number");
            Console.WriteLine("2. Rock, Paper, Scissors");
            string choice = Console.ReadLine();
            IGameEngine game;
            switch (choice)
            {
                case "1":
                    game = new GuessNumberGame();
                    break;
                case "2":
                    game = new RockPaperSciccorsGame();
                    break;
                default:
                    Console.WriteLine("Invalid choice. Exiting.");
                    return;
            }
            game.Play();
        }
    }
}
