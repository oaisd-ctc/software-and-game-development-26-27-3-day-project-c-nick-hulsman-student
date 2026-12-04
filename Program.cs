Console.WriteLine("Title: Elemantal Betting");


Console.WriteLine("You wake up, in a different world then your normal world. In this world everyone have the elemantal powers of Fire, Water and Grass. You can see somes gambling money with their elemantal powers.");

Console.WriteLine("You was walking down into a town, and you see 2 people beating, as one of them wins and take 6 dollars, as the person cashs go down to zero. All sudden the guy wallet symbol go to Zero as it beeping and the guy turns into Stardust and disappeared.");

Console.WriteLine("In this world, if you have zero cash, you turn into Stardust");
﻿
Console.WriteLine("Here's how the elements work");

Console.WriteLine("Fire beats Grass");

Console.WriteLine("Grass beats Water");

Console.WriteLine("Water beats Fire");

int round 1;

while (true)
{
    Console.WriteLine("\nround " + round);
    Console.WriteLine("Type in an element (Fire, Water, Grass):");

    string userInput = Console.ReadLine().ToLower();

    string[] elements = { "fire", "grass", "water"}

    string computerElement =
    elements[Random.Shared.Next(elements.Length)];

    Console.WriteLine("You chose: " + userInput);
    Console.WriteLine("Bob chose: " + computerElement);

    if (userInput == computerElement)
    {
        Console.WriteLine("It's a tie! You lose");
        break;
    }
    else if (
        (userInput == "fire" && computerElement == "grass") ||
        (userInput == "grass" && computerElement == "water") ||
        (userInput == "water" && computerElement == "fire")
    )
    {
        Console.WriteLine("You win! Moving to the next round!");
        round++
    }
    else if (
        userInput == "fire" ||
        userInput == "grass" ||
        userInput == "water"
    )
    {
        Console.WriteLine("You lose! Game Over!");
        break;

        
    }
    else
    {
        Console.WriteLine("Invalid element! Try again");
    }

}
