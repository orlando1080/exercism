using System.Linq;

public static class EliudsEggs
{
    public static int EggCount(int encodedCount)
    {
        string binaryString = "";
        for (int i = 31; i >= 0; i--) // Assuming a 32-bit integer
        {
            int bit = (encodedCount >> i) & 1;
            binaryString += bit;
        }
        return binaryString.Where(x => x == '1').Count();
    }
}