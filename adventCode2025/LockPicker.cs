using adventCode2025.Models;

namespace adventCode2025;

public class LockPicker
{
    private int _startingPosition;
    public LockPicker(int? startingPosition = null)
    {
        _startingPosition = startingPosition ?? 50; 
    }

    private void ExtractInstruction(string instruction, out char direction, out int difference)
    {
        direction = instruction[0];
        difference = int.Parse(instruction.Substring(1));
    }

    public int Calculate0(List<string> rotations)
    {
        var currentPosition = _startingPosition;
        int secretPassword = 0;
        rotations.ForEach(instruction =>
            {
                char direction;
                int difference;
                ExtractInstruction(instruction, out direction, out difference);
                if (direction == 'R')
                {
                    currentPosition += difference;
                }
                else // it must be Left
                {
                    currentPosition -= difference;
                }

                if (currentPosition == 0)
                {
                    secretPassword++;
                }
            }
        );
        return secretPassword;
    }

    private bool CurrentLocationIsStartingOver(int location)
    {
        if (location == 0) return true;
        decimal divided = location / 100;
        if(divided % 1 == 0 && divided != 0) return true;
        return false;
    }

    public int Calculate1(List<string> rotations)
    {
        var currentPosition = _startingPosition;
        int secretPassword = 0;
        rotations.ForEach(instruction =>
            {
                char direction;
                int difference;
                ExtractInstruction(instruction, out direction, out difference);
                if (direction == 'R')
                {
                    currentPosition += difference;
                }
                else // it must be Left
                {
                    currentPosition -= difference;
                }
                
                if (CurrentLocationIsStartingOver(currentPosition))
                {
                    secretPassword++;
                    currentPosition = 0;
                }
            }
        );
        return secretPassword;
    }
    
    public int CalculateViaLinkedList_0(List<string> rotations)
    {
        var currentPosition = _startingPosition;
        int secretPassword = 0;
        var middleDialPosition = Noodlie.ConstructNodeDial(currentPosition);
        var currentNode = middleDialPosition;
        rotations.ForEach(instruction =>
        {
            char direction;
            int difference;
            ExtractInstruction(instruction, out direction, out difference);
            for (int i = 0; i < difference; i++)
            {
                if (direction == 'R')
                {
                    currentNode = currentNode._next;
                }
                else
                {
                    currentNode = currentNode._previous;
                }
            }
            if (currentNode._data == 0)
            {
                secretPassword++;
            }
        });
        return secretPassword;
    }
    
    public int CalculateViaLinkedList_1(List<string> rotations)
    {
        var currentPosition = _startingPosition;
        int secretPassword = 0;
        var middleDialPosition = Noodlie.ConstructNodeDial(currentPosition);
        var currentNode = middleDialPosition;
        rotations.ForEach(instruction =>
        {
            char direction;
            int difference;
            ExtractInstruction(instruction, out direction, out difference);
            for (var i = 0; i < difference; i++)
            {
                currentNode = (direction == 'R') ? currentNode?._next : currentNode?._previous;
            }
            if (currentNode?._data == 0)
            {
                secretPassword++;
            }
        });
        return secretPassword;
    }
}