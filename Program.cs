// Console.WriteLine("Title: Elemantal Betting");


// Console.WriteLine("You wake up, in a different world then your normal world. In this world everyone have the elemantal powers of Fire, Water and Grass. You can see somes gambling money with their elemantal powers.");

// Console.WriteLine("You was walking down into a town, and you see 2 people beating, as one of them wins and take 6 dollars, as the person cashs go down to zero. All sudden the guy wallet symbol go to Zero as it beeping and the guy turns into Stardust and disappeared.");

// Console.WriteLine("In this world, if you have zero cash, you turn into Stardust");
// ﻿
// Console.WriteLine("Here's how the elements work");

// Console.WriteLine("Fire beats Grass");

// Console.WriteLine("Grass beats Water");

// Console.WriteLine("Water beats Fire");



// Console.WriteLine("Input 1 for fire, input 2 for grass, and input 3 for water.")
// Console.WriteLine("If you lose or tie in a battle, you will lose money. Only if you win you'll get money")

int cash = 10;

int battlesLost = 0; // for battles lost put battlesLost++;
int battlesWon = 0;  // for battles won, put battlesWon++;

int battleProgress = 0; // always battleProgress++; , this is here to tell how many battles you did at the end of the game


string[] names = {"someone", "somebody", "somebody else"}; // important template
nameing = names.Next(0, 3);

Random random = new Random();  // important in order for cashEarnedOrLost to work
int cashEarnedOrLost = random.Next(1, 11); // important, tells how much money the opponent had bet, the amount of money you win or lose

Random unpredictable = new Random();  // important in order for elementChoice to work
int elementChoice = unpredictable.Next(1, 4); // important, the number chosen by the opponent

string battleProgress = Console.ReadLine(); // semi important, counts the amount of battles you've been in

//note to self fire is equal to grass, but if you chose grass wouldn't it equal fire?

// fire beats grass
// grass beats water
// water beats fire

// would this mean if you input a number it would equal fire, and if they input the same number, change it to grass?