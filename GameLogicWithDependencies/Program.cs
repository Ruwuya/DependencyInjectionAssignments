namespace GameLogicWithDependencies
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            // Use GameRunner to run the game logic
            GameRunner gameRunner = new GameRunner();
            gameRunner.Play();

        }
    }
}
