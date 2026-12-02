# Terminal Choose-Your-Own-Adventure Game

Build a C# console game that prints a story, asks the player to choose a numbered option, and follows that choice to another scene or an ending.

## 1. Sketch a short story

Start with one scene, two choices, and a few endings. Give each scene a name so you can refer to it in the code. For example, the player starts at a fork in the woods and can follow the river or cross a bridge. Each path leads to a different scene.

## 2. Store and display choices with arrays

Use a `string[]` for the choices in each scene. Use a `for` loop to print each choice with a number starting at 1. C# arrays start at index 0, so the first displayed choice is at index 0.

## 3. Read and validate terminal input

Read the player's answer with `Console.ReadLine()`. Use `int.TryParse` and an `if` statement to check that the answer is a number between 1 and the number of choices. Keep asking in a loop until the player enters a valid choice. If `Console.ReadLine()` returns `null` because the input stream closed, exit the game cleanly.

## 4. Use if statements to branch the story

Keep track of the current scene. After the player makes a valid choice, use `if` and `else if` statements to decide which scene comes next. At the fork, choice 1 might lead to the river and choice 2 to the bridge.

## 5. Organize the game with methods and a main loop

- `ShowScene` prints the current scene's description and numbered options.
- `ReadChoice` handles the input loop and returns the player's valid choice or signals that the input stream closed.
- `GetNextScene` uses the current scene and choice to determine where the story goes next.

Use a `while` loop in `Program.cs` to show the current scene, read a choice, and update the scene. When the player reaches an ending, print its text and leave the loop.

## 6. Play through every path

Run `dotnet run` from the project folder. Play through each branch and check that its ending appears. Try a blank line, a word, and an out-of-range number, then confirm that a valid choice still moves the story forward.
