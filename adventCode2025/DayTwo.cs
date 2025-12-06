using adventCode2025.Models;

namespace adventCode2025;

/**
 * Count passes and lands on 0.
 */
public class DayTwo
{
    private int _startingPosition;
    public DayTwo(int? startingPosition = null)
    {
        _startingPosition = startingPosition ?? 50;
    }

    public int ClickAlgo_0(List<string> rotations)
    {
        var currentPosition = _startingPosition;
        int secretPassword = 0;
        var middleDialPosition = Noodlie.ConstructNodeDial(currentPosition);
        var currentNode = middleDialPosition;
        rotations.ForEach(instruction =>
        {
            var extractedInstruction = instruction.ExtractInstruction();
            for (var i = 0; i < extractedInstruction.difference; i++)
            {
                currentNode = (extractedInstruction.direction == 'R') ? currentNode?._next : currentNode?._previous;
                if (currentNode?._data == 0)
                {
                    secretPassword++;
                }
            }
        });
        return secretPassword;
    }
}

public static class Extendie
{
    public static (char direction, int difference) ExtractInstruction(this string instruction)
    {
        return (instruction[0], int.Parse(instruction.Substring(1)));
    }
}