using System;

public class Queen(int row, int col)
{
    public int Row { get; set; } = row;
    public int Column { get; set; } = col;
}

public static class QueenAttack
{
    public static bool CanAttack(Queen white, Queen black) => white.Row == black.Row || white.Column == black.Column || Math.Abs(white.Row - black.Row) == Math.Abs(white.Column - black.Column);

    public static Queen Create(int row, int column)
    {
        if (row is < 0 or > 7 || column is < 0 or > 7)
        {
            throw new ArgumentOutOfRangeException();
        }

        return new Queen(row, column);
    }
}