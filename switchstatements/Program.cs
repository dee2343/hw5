
Console.Write("Enter a rating (1-5): ");

if (!int.TryParse(Console.ReadLine(), out int rating))
{
    Console.WriteLine("Invalid rating.");
    return;
}

switch (rating)
{
    case 1:
        Console.WriteLine("Very Bad");
        break;
    case 2:
        Console.WriteLine("Bad");
        break;
    case 3:
        Console.WriteLine("Okay");
        break;
    case 4:
        Console.WriteLine("Good");
        break;
    case 5:
        Console.WriteLine("Excellent");
        break;
    default:
        Console.WriteLine("Invalid rating.");
        break;
}