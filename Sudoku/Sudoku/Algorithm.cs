public abstract class SudokuAlgorithm
{
    public abstract void Apply(Sudoku sudoku);
}

public class IteratedLocalSearch : SudokuAlgorithm
{
    public override void Apply(Sudoku startSudoku)
    {
        Sudoku newSudoku = startSudoku;
        Sudoku oldSudoku = null;
        int duplicateScores = 0;
        int S = 5;

        if (newSudoku.Evaluation.TotalScore() == 0) return;
        while (newSudoku.Evaluation.TotalScore() > 0)
        {
            if(oldSudoku.Evaluation.TotalScore() == newSudoku.Evaluation.TotalScore())
            {
                duplicateScores++;
            }
            else
            {
                duplicateScores = 0;
            }
            
            if (duplicateScores >= 100)
            {
                for(int i = 0; i < S; i++)
                {
                    newSudoku = Step(newSudoku, true);
                }
                duplicateScores = 0;
            }
            else
            {
                newSudoku = Step(newSudoku, false);
            }
                
        }
    }

    public Sudoku Step(Sudoku sudoku, bool randomSwap)
    {
        Random rand = new Random();
        int rowIndex = rand.Next(0, 2);
        int columnIndex = rand.Next(0, 2);
        Sudoku newSudoku = new Sudoku();

        // Create all possible swaps within a box and choose the best one if it >= the score
        List<Sudoku> allSwitches = new List<Sudoku>();

        if (randomSwap)
        {
            int randomIndex = rand.Next(0, allSwitches.Count);
            newSudoku = allSwitches[randomIndex];
        }
        else
        {
            newSudoku = allSwitches.MaxBy(s => s.Evaluation);
        }

        return new Sudoku();
    }
}

