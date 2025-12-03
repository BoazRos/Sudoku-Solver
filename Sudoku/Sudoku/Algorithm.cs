public abstract class SudokuAlgorithm
{
    public abstract void Apply(Sudoku sudoku);
}

public class IteratedLocalSearch : SudokuAlgorithm
{
    public override void Apply(Sudoku sudoku)
    {
        int currentScore = sudoku.Evaluate();
        if (currentScore == 0)
            return;
        throw new NotImplementedException();
    }
}

