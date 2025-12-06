public abstract class SudokuAlgorithm
{
    public abstract Sudoku Apply(Sudoku sudoku);
    
}

public class IteratedLocalSearch : SudokuAlgorithm
{
    private readonly static Random _random = new Random();
    public override Sudoku Apply(Sudoku startSudoku)
    {
        Sudoku newSudoku = startSudoku;
        Sudoku oldSudoku = startSudoku;
        int duplicateScores = 0;
        int iteration = 0;
        const int S = 5;
        const int MAX_DUPLICATES = 5;
        const int MAX_ITERATION = 10_000_000;

        while (newSudoku.Evaluation.TotalScore() > 0)
        {
            if (newSudoku.Evaluation.TotalScore() == 0 || iteration >= MAX_ITERATION) return newSudoku;
            
            if(oldSudoku.Evaluation.TotalScore() == newSudoku.Evaluation.TotalScore())
            {
                duplicateScores++;
            }
            else
            {
                duplicateScores = 0;
            }
            
            oldSudoku = newSudoku;

            if (duplicateScores > MAX_DUPLICATES)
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

            iteration++; 
            if(iteration % 20_000 == 0)
            {
                Console.WriteLine($"{iteration} iterations : Score is {newSudoku.Evaluation.TotalScore()}");
            }
        }

        return null;
    }

    public Sudoku Step(Sudoku sudoku, bool randomSwap)
    {
        int rowIndex = _random.Next(0, 3);
        int columnIndex = _random.Next(0, 3);

        // Create all possible swaps within a box and choose the best one if it better than the score
        List<Sudoku> allSwitches = SingleSwitchedSudoku(sudoku, rowIndex, columnIndex);

        if(allSwitches.Count == 0)
            return sudoku;

        if (randomSwap)
            return  allSwitches[_random.Next(allSwitches.Count)];

        Sudoku newSudoku = allSwitches.MinBy(s => s.Evaluation.TotalScore());
        if (newSudoku.Evaluation.TotalScore() <= sudoku.Evaluation.TotalScore())
            return newSudoku;
        
        return sudoku;
    }

    private List<Sudoku> SingleSwitchedSudoku(Sudoku sudoku, int X, int Y)
    {
        List<Coord> coords = new List<Coord>();

        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                if (sudoku.Boxes[X, Y].Squares[i, j].isFixed)  
                    continue;
                
                coords.Add(new(i, j));
            }
        }

        List<(Coord one, Coord two)> couples = new List<(Coord, Coord)>();
        for (int i = 0; i < coords.Count; i++)
        {
            for (int j = i + 1; j < coords.Count; j++)
            {
                couples.Add((coords[i], coords[j]));
            }
        }

        List<Sudoku> switchedSudokus = new List<Sudoku>();
        foreach (var currCouple in  couples)
        {
            Sudoku copySudoku = new Sudoku(sudoku);

            copySudoku.Boxes[X, Y].Switch(currCouple.one, currCouple.two);
            switchedSudokus.Add(copySudoku);
        }
        
        return switchedSudokus;
    }
}
    
