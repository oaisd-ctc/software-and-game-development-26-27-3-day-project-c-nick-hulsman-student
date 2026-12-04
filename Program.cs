Console.WriteLine("Title: Elemantal Betting");


Console.WriteLine("You wake up, in a different world then your normal world. In this world everyone have the elemantal powers of Fire, Water and Grass. You can see somes gambling money with their elemantal powers.");

Console.WriteLine("You was walking down into a town, and you see 2 people beating, as one of them wins and take 6 dollars, as the person cashs go down to zero. All sudden the guy wallet symbol go to Zero as it beeping and the guy turns into Stardust and disappeared.");

Console.WriteLine("In this world, if you have zero cash, you turn into Stardust");
﻿
Console.WriteLine("Here's how the elements work");

Console.WriteLine("Fire beats Grass");

Console.WriteLine("Grass beats Water");

Console.WriteLine("Water beats Fire");



// Console.WriteLine("Input 1 for fire, input 2 for grass, and input 3 for water.")
// Console.WriteLine("If you lose or tie in a battle, you will lose money. Only if you win you'll get money")

int cash = 10;
int battlesLost = 0; // for battles lost and battles won, put battlesLost++; or battlesWon++;
int battlesWon = 0;
int battleProgress = 0; // this is here to tell how many battles you did at the end of the game


string[] names = {"someone", "somebody", "somebody else"}; // important template
nameing = names.Next(0, 3);
int cashEarnedOrLost = random.Next(1, 11); // important
int elementChoice = unpredictable.Next(1, 4); // important
string battleProgress = Console.ReadLine(); // semi important

//note to self fire is equal to grass, but if you chose grass wouldn't it equal fire?

// fire beats grass
// grass beats water
// water beats fire

// would this mean if you input a number it would equal fire, and if they input the same number, change it to grass?