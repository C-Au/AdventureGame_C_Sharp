Console.WriteLine("Welcome to the choose your own adventure game!");

// Binary search tree

/*
class Node
{
    public String event; // string desc to what is happening

    public Node left;
    public Node right;
}

Node start = new Node();
start.event = "You are in the house what do you want to do? inside or outsude?";

Node outside  = new Node();
outside.event = "You are hit by a car";


Node inside = new Node();
inside.event = "You pet your cat!";


start.left = outside;
start.right = inside;

Node currentGameState = start;

while(currentGameState != null) {
    Console.WriteLine(currentGameState.event);

    // get user input
    int userInput; // 1 for yes 2 for no

    if (userInput == 1)
    {
        currentGameState = currentGameState.left;
    } else
    {
        currentGameState = currentGameState.right;
    }
}



if (inside)
{
    if (go to the basement) {
        
    } else
    {
        
    }
} else 
{
    

}
*/

Console.WriteLine("You are in the house. What do you want to do?");

string[] choices = { "Go outside", "Stay inside" };

// Array indexes start at 0, so add 1 to get the number the player sees.
for (int index = 0; index < choices.Length; index++)
{
    Console.WriteLine($"{index + 1}. {choices[index]}");
}

int? choice = ReadChoice(choices.Length);
if (choice == null)
{
    return;
}

if (choice == 1)
{
    Console.WriteLine("You are hit by a car.");
}
else
{
    Console.WriteLine("You pet your cat!");
}

static int? ReadChoice(int choiceCount)
{
    while (true)
    {
        Console.Write($"Choose a number from 1 to {choiceCount}: ");
        string? input = Console.ReadLine();

        // ReadLine returns null when the input stream closes.
        if (input == null)
        {
            return null;
        }

        if (int.TryParse(input, out int number) && number >= 1 && number <= choiceCount)
        {
            return number;
        }

        Console.WriteLine("That isn't a valid choice. Try again.");
    }
}
