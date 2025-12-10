public static class Program 
{    
    public static void Main()
    {
        //Example sudoku string
        string sudokuString = 
            "6 9 1 0 0 0 2 3 8 " +
            "0 0 0 3 0 0 1 0 0 " +
            "0 0 5 0 8 1 4 6 0 " +
            "7 0 2 4 8 9 3 0 0 " +
            "0 0 0 0 2 7 5 0 4 " +
            "0 9 4 0 1 0 8 7 2 " +
            "8 7 3 0 0 0 1 6 0 " +
            "4 5 0 0 0 0 0 0 0 " +
            "0 0 0 0 0 0 3 4 0";
    
        consoleProgram();
        // ApplyIteratedLocalSearchSimple(sudokuString);
    }

    //Function to apply Iterated Local Search algorithm on a sudoku string
    public static void ApplyIteratedLocalSearchSimple(string sudokuString)
    {
        SudokuBuilder builder = new();
        Sudoku sudoku = builder.BuildSudokuFromText(sudokuString);
        SudokuAlgorithm algorithm = new IteratedLocalSearch();
        Sudoku solved = algorithm.Apply(sudoku);
        solved.Print();
        Console.WriteLine(solved.Evaluation.TotalScore());
    }

    public static void consoleProgram()
    {
        SudokuBuilder builder = new();

        string sudokuString = "";
        while (sudokuString.Length == 0)
        {
            Console.WriteLine("Give a Sudoku");
            sudokuString = Console.ReadLine().Trim();
        }
        
        Sudoku sudoku = builder.BuildSudokuFromCursusText(sudokuString);
        // sudoku.Print();
        SudokuAlgorithm algorithm = new IteratedLocalSearch();
        Sudoku solved = algorithm.Apply(sudoku);
        solved.Print();
        Console.WriteLine(solved.Evaluation.TotalScore());
    }
}
