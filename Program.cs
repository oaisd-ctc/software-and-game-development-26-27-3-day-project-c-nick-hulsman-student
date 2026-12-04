// // Console.WriteLine("Title: Elemantal Betting");


// // Console.WriteLine("You wake up, in a different world then your normal world. In this world everyone have the elemantal powers of Fire, Water and Grass. You can see somes gambling money with their elemantal powers.");

// // Console.WriteLine("You was walking down into a town, and you see 2 people beating, as one of them wins and take 6 dollars, as the person cashs go down to zero. All sudden the guy wallet symbol go to Zero as it beeping and the guy turns into Stardust and disappeared.");

// // Console.WriteLine("In this world, if you have zero cash, you turn into Stardust");
// // ﻿
// // Console.WriteLine("Here's how the elements work");

// // Console.WriteLine("Fire beats Grass");

// // Console.WriteLine("Grass beats Water");

// // Console.WriteLine("Water beats Fire");



// // Console.WriteLine("Input 1 for fire, input 2 for grass, and input 3 for water.")
// // Console.WriteLine("If you lose or tie in a battle, you will lose money. Only if you win you'll get money")

int cash = 10;

// int battlesLost = 0; // for battles lost put battlesLost++;
// int battlesWon = 0;  // for battles won, put battlesWon++;

// int battleProgress = 0; // always battleProgress++; , this is here to tell how many battles you did at the end of the game


// string[] names = {"someone", "somebody", "somebody else"}; // important template
// nameing = names.Next(0, 3);

// Random random = new Random();  // important in order for cashEarnedOrLost to work
// int cashEarnedOrLost = random.Next(1, 11); // important, tells how much money the opponent had bet, the amount of money you win or lose

// Random unpredictable = new Random();  // important in order for elementChoice to work
// int elementChoice = unpredictable.Next(1, 4); // important, the number chosen by the opponent

// string battleProgress = Console.ReadLine(); // semi important, counts the amount of battles you've been in

//note to self fire is equal to grass, but if you chose grass wouldn't it equal fire?

// fire beats grass
// grass beats water
// water beats fire

// would this mean if you input a number it would equal fire, and if they input the same number, change it to grass?

Console.WriteLine("Title: Elemantal Betting");


Console.WriteLine("You wake up, in a different world then your normal world. In this world everyone have the elemantal powers of Fire, Water and Grass. You can see somes gambling money with their elemantal powers.");

Console.WriteLine("You was walking down into a town, and you see 2 people beating, as one of them wins and take 6 dollars, as the person cashs go down to zero. All sudden the guy wallet symbol go to Zero as it beeping and the guy turns into Stardust and disappeared.");

Console.WriteLine("In this world, if you have zero cash, you turn into Stardust");

Console.WriteLine("Here's how the elements work");

Console.WriteLine("Fire beats Grass");

Console.WriteLine("Grass beats Water");

Console.WriteLine("Water beats Fire");

int round = 1;

while (true)
{
    Console.WriteLine("\nround " + round);
    Console.WriteLine("Type in an element (Fire, Water, Grass):");

    string userInput = Console.ReadLine().ToLower();

    string[] elements = { "fire", "grass", "water" };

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
        round++;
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
        if (cash >= 100)
        {
            {

                Console.WriteLine("You watch as your Wallet symbol go alway up to 100. All sudden somthing in you just snaps");
                Console.WriteLine("The greed you try to fight against, and you start laughing, greedly laughing. You become the thing you was trying to defect");
                Console.WriteLine("You win😊, Thanks for playing");
                Console.WriteLine("Makers: Nick, Bryton, Andrew");
            }

        }
        else if (cash <= 0)
        {
            {

                Console.WriteLine("You watch as your symbol on your wallet go to Zero, you panic as it beeping loudly again. You lookn down as you see your hands disappearing into Stardust");
                Console.WriteLine("You legs are disappearing and, your whole body and person turns into stardust");
                Console.WriteLine("Game over...");

            }

        }
    }
}