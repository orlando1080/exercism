public class Matrix
{
    private readonly List<int[]> _matrix = [];

    public Matrix(string input) => _matrix = input.Split('\n')
        .Select(r => r.Split(' ')
            .Select(int.Parse)
            .ToArray())
        .ToList();

    public int[] Row(int row) => _matrix[row - 1];

    public int[] Column(int col) => _matrix.Select(row => row[col - 1]).ToArray();
}