namespace teeeest
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int target = Random.Shared.Next(1, 11);
            int guesses = 0;

            Console.WriteLine("Welcome to the Number Guessing Game!");
            Console.WriteLine("I'm thinking of a number between 1 and 10.");

            while (true)
            {
                Console.Write("Enter your guess: ");
                string? input = Console.ReadLine();

                if (!int.TryParse(input, out int guess) || guess < 1 || guess > 10)
                {
                    Console.WriteLine("Please enter a whole number from 1 to 10.");
                    continue;
                }

                guesses++;

                if (guess == target)
                {
                    Console.WriteLine($"You got it! The number was {target}.");
                    Console.WriteLine($"It took you {guesses} guess{(guesses == 1 ? "" : "es")}.");
                    break;
                }

                Console.WriteLine(guess < target ? "Too low! Try again." : "Too high! Try again.");
            }

            Console.WriteLine("Thanks for playing!");
        }
    }
}
