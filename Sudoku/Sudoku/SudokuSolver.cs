using System;

public class SudokuSolver
{
	Sudoku Sudoku { get; set; }
    SudokuAlgorithm Algorithm { get; set; }

    public SudokuSolver(Sudoku sudoku, SudokuAlgorithm algorithm)
    {
		Sudoku = sudoku;
		Algorithm = algorithm;
	}

	public void Solve()
	{
		Algorithm.Apply(Sudoku);
    }
}
