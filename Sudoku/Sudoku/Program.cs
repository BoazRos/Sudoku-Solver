public static class Program 
{    
    public static void Main()
    {
        SudokuBuilder builder = new SudokuBuilder();
        Sudoku sudoku = builder.CreateEmpty();
        sudoku.FillRandom();
    }
}
