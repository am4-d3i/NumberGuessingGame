using System;
class NumberGuessingGame
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello and welcome to the world of gamble!");
        bool wantsToReplay = true;
        while (wantsToReplay == true)
        {
            GameFunctional();
            wantsToReplay = ReplayOption();
        }
    }
    static bool IsCorrect(int userGuess, int correctNumber)
    {
        if (userGuess == correctNumber) return true;
        else return false;
    }

    static void GameFunctional()
    {
        bool gambleResult = false;
        int triesLeft = DifficultyLevel();
        int difficultySetting = triesLeft;
        MessageForTheUser(triesLeft);
        int correctNumber = GuessingRange(triesLeft);
        int userGuess;
        bool correctInput = false;
        while (!gambleResult && triesLeft > 0) 
        {
            correctInput = false;
            Console.WriteLine();
            string guessesLeft = (triesLeft > 1) ? $"You have {triesLeft} guesses in sack" : "You have 1 guess left";
            Console.WriteLine(guessesLeft);
            while (!correctInput)
            {
                try
                {
                    Console.Write("Your guess is: ");
                    string userInput = Console.ReadLine()!;
                    userGuess = int.Parse(userInput);
                    if ((userGuess < 1 || userGuess > 100) && difficultySetting == 8)
                    {
                        throw new ArgumentOutOfRangeException($"The number must be between 1 and 100.");
                    }
                    else if ((userGuess < 1 || userGuess > 50) && difficultySetting == 10)
                    {
                        throw new ArgumentOutOfRangeException($"The number must be between 1 and 50.");
                    }
                    else if ((userGuess < 1 || userGuess > 200) && difficultySetting == 5)
                    {
                        throw new ArgumentOutOfRangeException($"The number must be between 1 and 200.");
                    }
                    correctInput = true;
                    gambleResult = IsCorrect(userGuess, correctNumber);
                    Console.WriteLine(IsCorrect(userGuess, correctNumber));
                    if (gambleResult == false)
                    {
                        if (userGuess > correctNumber) Console.WriteLine("Too high!");
                        else Console.WriteLine("Too low!");
                    }
                    triesLeft--;
                }
                catch (FormatException e)
                {
                    Console.WriteLine(e.Message);
                    correctInput = false;
                }
                catch (OverflowException e)
                {
                    Console.WriteLine(e.Message);
                    correctInput = false;
                }
                catch (ArgumentOutOfRangeException e)
                {
                    Console.WriteLine(e.Message);
                    correctInput = false;
                }
            }
        }
        string messageForUser = (gambleResult == true) ? "Congrats! You are a WINNER!!!" : "Come try again!";
        if (messageForUser == "Congrats! You are a WINNER!!!")
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(messageForUser);
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(messageForUser);
        }
        Console.ForegroundColor = ConsoleColor.Gray;
    }

    static bool ReplayOption()
    {
        Console.WriteLine();
        Console.Write("Would you like to play again? y/n: ");
        string userAnswer = Console.ReadLine()!.ToLower();
        if (userAnswer == "y" || userAnswer == "yes") return true;
        else if (userAnswer == "n" || userAnswer == "no") return false;
        else
        {
            while (userAnswer != "y" && userAnswer != "yes" && userAnswer != "n" && userAnswer != "no")
            {
                Console.Write("Invalid input. Please enter y for yes or n for no: ");
                userAnswer = Console.ReadLine()!.ToLower();
            }
            if (userAnswer == "y" || userAnswer == "yes") return true;
            else return false;
        }
    }

    static int DifficultyLevel()
    {
        Console.WriteLine();
        Console.WriteLine("Pick your difficulty level!");
        Console.Write("Press 'e' for easy, 'm' for medium, 'h' for hard: ");
        string difficultyLevel = Console.ReadLine()!.ToLower();
        switch (difficultyLevel)
        {
            case "e":
                difficultyLevel = "easy";
                break;
            case "easy":
                difficultyLevel = "easy";
                break;
            case "m":
                difficultyLevel = "medium";
                break;
            case "medium":
                difficultyLevel = "medium";
                break;
            case "h":
                difficultyLevel = "hard";
                break;
            case "hard":
                difficultyLevel = "hard";
                break;
            default:
                while (difficultyLevel != "e" || difficultyLevel != "easy" || difficultyLevel != "m" || difficultyLevel != "medium" || difficultyLevel != "h" || difficultyLevel != "hard")
                {
                    Console.WriteLine("Invalid input!");
                    Console.Write("Press 'e' for easy, 'm' for medium, 'h' for hard: ");
                    difficultyLevel = Console.ReadLine()!.ToLower();
                    switch (difficultyLevel)
                    {
                        case "e":
                            difficultyLevel = "easy";
                            break;
                        case "easy":
                            difficultyLevel = "easy";
                            break;
                        case "m":
                            difficultyLevel = "medium";
                            break;
                        case "medium":
                            difficultyLevel = "medium";
                            break;
                        case "h":
                            difficultyLevel = "hard";
                            break;
                        case "hard":
                            difficultyLevel = "hard";
                            break;
                    }

                }
                break;
        }
        int attemptsLeft = 0;
        switch (difficultyLevel)
        {
            case "easy":
                attemptsLeft = 10;
                break;
            case "medium":
                attemptsLeft = 8;
                break;
            case "hard":
                attemptsLeft = 5;
                break;
        }
        return attemptsLeft;
    }

    static int GuessingRange(int triesLeft)
    {
        Random number = new();
        int numberToGuess = 0;
        switch (triesLeft)
        {
            case 10:
                numberToGuess = number.Next(1, 51);
                break;
            case 8:
                numberToGuess = number.Next(1, 101);
                break;
            case 5:
                numberToGuess = number.Next(1, 201);
                break;
        }
        return numberToGuess;
    }

    static void MessageForTheUser(int triesLeft)
    {
        switch (triesLeft)
        {
            case 10:
                Console.WriteLine("Try guessing a number between 1 and 50");
                break;
            case 8:
                Console.WriteLine("Try guessing a number between 1 and 100");
                break;
            case 5:
                Console.WriteLine("Try guessing a number between 1 and 200");
                break;
        }
    }
}
