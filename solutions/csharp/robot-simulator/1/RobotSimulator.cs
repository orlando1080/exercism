using System;

public enum Direction
{
    North,
    East,
    South,
    West
}

public class RobotSimulator(Direction direction, int x, int y)
{
    public Direction Direction { get; private set; } = direction;

    public int X { get; private set; } = x;

    public int Y { get; private set; } = y;

    public void Move(string instructions)
    {
        foreach (char c in instructions)
        {
            switch (c)
            {
                case 'R':
                    Direction = Direction switch
                    {
                        Direction.North => Direction.East,
                        Direction.East => Direction.South,
                        Direction.South => Direction.West,
                        _ => Direction.North
                    };
                    break;
                case 'L':
                    Direction = Direction switch
                    {
                        Direction.North => Direction.West,
                        Direction.West => Direction.South,
                        Direction.South => Direction.East,
                        _ => Direction.North
                    };
                    break;
                case 'A':
                    switch (Direction)
                    {
                        case Direction.North:
                            Y += 1;
                            break;
                        case Direction.East:
                            X += 1;
                            break;
                        case Direction.South:
                            Y -= 1;
                            break;
                        case Direction.West:
                            X -= 1;
                            break;
                    }
                    break;
            }
        }
    }
}