namespace adventCode2025.Models;

public class Node
{
    public int _data { get; set;  }
    public Node? _next { get; set; }
    public Node? _previous { get; set; }
    
    public Node(int data, Node? next = null, Node? previous = null)
    {
        _data = data;
        _next = next;
        _previous = previous;
    }
}

public static class Noodlie
{
    public static Node ConstructNodeDial(int startingLocation)
    {
        List<int> contents = Enumerable.Range(1, 98).ToList();
        var initialNode = new Node(0);
        var runningNode = initialNode;
        var middleNode = new Node(0);
        contents.ForEach(nummie =>
            {
                var currNode = new Node(nummie, null, runningNode);
                runningNode._next = currNode;
                runningNode = currNode;
                if (nummie == startingLocation)
                {
                    middleNode = runningNode;
                }
            }
        );
        // Finish up the last node, link the tail to the head and head to the tail
        var lastNode = new Node(99, initialNode, runningNode);
        runningNode._next = lastNode;
        initialNode._previous = lastNode;
        
        return middleNode;
    }
}

