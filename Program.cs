Random random = new();

int wins = 0, losses = 0, ties = 0;

while (true)
{
    Console.WriteLine($"Wins: {wins}, Losses: {losses}, Ties: {ties}");
    switch (Play())
    {
        case Result.Win:
            Console.WriteLine("You won!");
            wins++;
            break;
        case Result.Loss:
            Console.WriteLine("You lost!");
            losses++;
            break;
        case Result.Tie:
            Console.WriteLine("Tie!");
            ties++;
            break;
        case Result.BadInput:
            Console.WriteLine("Bad input!");
            break;
    }
    Console.WriteLine();
}

Result Play()
{
    Console.WriteLine("[r]ock, [p]aper, [s]cissors?");
    var input = Console.ReadLine();
    char playerChoice;
    char[] options = ['r', 'p', 's'];
    if (input != null && input.Length > 0) playerChoice = input[0];
    else return Result.BadInput;
    if (!options.Contains(playerChoice)) return Result.BadInput;
    char computerChoice = options[random.Next(0, options.Length)];
    Console.WriteLine("Computer choose: " + computerChoice);
    switch (playerChoice)
    {
        case 'r':
            switch (computerChoice)
            {
                case 'r': return Result.Tie;
                case 'p': return Result.Loss;
                case 's': return Result.Win;
            }
            break;
        case 'p':
            switch (computerChoice)
            {
                case 'r': return Result.Win;
                case 'p': return Result.Tie;
                case 's': return Result.Loss;
            }
            break;
        case 's':
            switch (computerChoice)
            {
                case 'r': return Result.Loss;
                case 'p': return Result.Win;
                case 's': return Result.Tie;
            }
            break;
    }
    return Result.BadInput;
}

enum Result { Win, Loss, Tie, BadInput }