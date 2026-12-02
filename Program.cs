Console.WriteLine("Welcome to the choose your own adventure game!");

// Binary search tree

class Node
{
    public String event; // string desc fo what is happening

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