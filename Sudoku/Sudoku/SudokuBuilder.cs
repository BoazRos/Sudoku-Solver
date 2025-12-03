public class SudokuBuilder
{
    //We expect a string of text with a single line of 81 digits (0-9), where 0 represents an empty square. Left to right, top to bottom for echt Box.
    public Sudoku BuildSudokuFromText(string text)
    {
        int[] numbers = text.Split(' ').Select(x => Convert.ToInt32(x)).ToArray();
        
        if(numbers.Length != 81)
        {
            throw new Exception("Not a valid sudoku text file");
        }
        
        int[][] numbersPerBox = new int[9][];
        for(int i = 0; i < 9; i++)
        {
            int[] temp = new int[9];
            for (int j = 0; j < 9; j++)
            {
                temp[j] = numbers[i * 9 + j];
            }
            numbersPerBox[i] = temp;
        }

        return new Sudoku(numbersPerBox);
    }

    public Sudoku CreateEmpty()
    {
        return new Sudoku();
    }
}

public static class FileHandler
{
    public static string ReadTextFile(string pad)
    {
        try
        {
            return File.ReadAllText(pad);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Fout bij lezen: {ex.Message}");
            return string.Empty;
        }
    }
}