# Binary search tree

A **binary search tree** (BST) stores values in a way that lets you search by choosing one branch at a time. Each node has up to two children. For any node, smaller values go in its left subtree and larger values go in its right subtree.

```text
       8
      / \
     3   12
    / \
   1   6
```

To find `6`, start at `8`. Since `6 < 8`, go left to `3`. Since `6 > 3`, go right and find `6`. Each comparison lets you skip an entire branch.

**How it relates to C#** — a binary search tree is a data structure you can implement in C#. A node can be a class that stores a value and references to its two children:

```csharp
class TreeNode
{
    public int Value { get; }
    public TreeNode? Left { get; set; }
    public TreeNode? Right { get; set; }

    public TreeNode(int value)
    {
        Value = value;
    }
}
```

The class gives you the shape of a tree. Your insertion code makes it a *search* tree by putting smaller values on the left and larger values on the right. If you just need a sorted collection in a C# program, `SortedSet<T>` gives you unique values in sorted order without having to implement the tree yourself.

A balanced BST takes about `log₂(n)` steps to search. If the tree becomes a long chain, a search can take up to `n` steps.

---

In your terminal adventure game, you could use a **binary search tree to look up scenes by ID**. The player still sees numbered choices. Each choice points to a scene ID, and the tree finds the scene with that ID.

The `left` and `right` links in your `Program.cs` sketch represent **story choices**. That makes the sketch a decision tree. In a binary *search* tree, those links follow a sorting rule. Smaller scene IDs go left, and larger IDs go right.

Using your house scene, the search tree could look like this:

```text
            20: House
           /         \
  10: Outside      30: Inside
```

Here's a C# version of the scene nodes and the lookup:

```csharp
var scenes = new Scene(
    20, "You are in the house. What do you want to do?",
    Left: new Scene(10, "You are hit by a car."),
    Right: new Scene(30, "You pet your cat!")
);

static Scene? FindScene(Scene? current, int sceneId)
{
    while (current != null)
    {
        if (sceneId == current.Id)
        {
            return current;
        }

        current = sceneId < current.Id ? current.Left : current.Right;
    }

    return null;
}
```

Keep your existing `ReadChoice` method. After it returns a valid choice, use the choice to pick the scene ID:

```csharp
int[] destinationIds = { 10, 30 }; // Same order as the choices array.
int? choice = ReadChoice(destinationIds.Length);

if (choice is int selected)
{
    Scene? next = FindScene(scenes, destinationIds[selected - 1]);
    Console.WriteLine(next?.Text ?? "That scene could not be found.");
}
```

Put the `Scene` declaration at the bottom of `Program.cs`, after the top-level code and helper methods:

```csharp
record Scene(int Id, string Text, Scene? Left = null, Scene? Right = null);
```

If the player chooses **2. Stay inside**, `destinationIds[1]` gives the game `30`. The search starts at `20`, goes right because `30 > 20`, and finds “You pet your cat!” As the game grows, a scene could offer three or more choices or send the player back to the house. The choice list controls where the story goes, and the search tree looks up the destination.
