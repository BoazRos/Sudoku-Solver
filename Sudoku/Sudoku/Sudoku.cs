using System.Data.Common;
using System.Linq;

//A intire sudoku with 9 boxes
public class Sudoku
{
	public Box[,] Boxes { get; set; }
	public Evaluation Evaluation { get; set; } = new Evaluation();

	public Sudoku()
	{
		FillEmpty();
        Evaluate();
    }
	public Sudoku(int[][] sudokuInNumbers)
	{
		FillEmpty();
        for (int i = 0; i < 3; i++)
		{
			for (int j = 0; j < 3; j++)
			{ 
				Boxes[i, j] = new Box(sudokuInNumbers[i * 3 + j]);
            }
		}
		
		Evaluate();
	}

	public Sudoku(Sudoku sudoku)
	{
		Boxes = new Box[3, 3];
		for (int i = 0; i < 3; i++)
		{
			for (int j = 0; j < 3; j++)
			{
				Boxes[i, j] = new Box(sudoku.Boxes[i, j]);
			}
		}
		Evaluation = sudoku.Evaluation;
    }

    // Returns new Evaluation with scores changed for the given rows and columns

    public void Evaluate()
	{
        int[] range = Enumerable.Range(0, 9).ToArray();
		Evaluate(range, range);
	}
	
	public void Evaluate(int[] rows, int[] columns)
    {
        foreach (int row in rows)
        {
			Evaluation.RowScores[row] = EvaluateRow(row);
        }

        foreach (int column in columns)
        {
            Evaluation.ColumnScores[column] = EvaluateColumn(column);
        }
    
    }

	public void FillRandom()
	{
        Box[] allBoxes = Boxes.Cast<Box>().ToArray();
        foreach(Box box in allBoxes)
		{
			box.FillRandom();
		}
	}

	public void FillEmpty()
	{
        Boxes = new Box[3, 3];

        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                Boxes[i, j] = new Box();
                Boxes[i, j].FillEmpty();
            }
        }
    }

    //Zero indexed
    public int EvaluateRow(int row)
	{
        int boxRow = row / 3;
        Box[] boxes = new Box[] { Boxes[boxRow, 0], Boxes[boxRow, 1], Boxes[boxRow, 2] };
		Func<Box, int, Square[]> getSquaresInBox = (box, i) => box.GetRow(i);
		return EvaluateUnit(row, boxes, getSquaresInBox);
	}

    //Zero indexed
    public int EvaluateColumn(int column)
	{
        int boxColum = column / 3;
        Box[] boxes = new Box[] { Boxes[0, boxColum], Boxes[1, boxColum], Boxes[2, boxColum] };
        Func<Box, int, Square[]> getSquaresInBox = (box, i) => box.GetColomn(i);
        return EvaluateUnit(column, boxes, getSquaresInBox);
    }

	//Zero indexed
	private int EvaluateUnit(int index, Box[] boxes, Func<Box, int, Square[]> getSquaresInBox)
	{
		int unitIndex = index % 3;
        Square[] squares = new Square[0];

		foreach(Box box in boxes)
        {
            Square[] squaresInBox = getSquaresInBox(box, unitIndex);
            squares = squares.Concat(squaresInBox).ToArray();
		}

		return EvaluateUnitSquares(squares);	
	}
	private int EvaluateUnitSquares(Square[] squares)
	{
		int score = 0;
        
		List<int> doubles = new();
		foreach(Square square in squares)
		{
			int value = square.value;
			if(value != 0 && !doubles.Contains(value))
			{
				doubles.Add(value);
			} else
			{
				score++;
			}
		}

		return score;
	}
}

//3x3 box that has to contain al 9 numbers
public class Box
{
	public Square[,] Squares { get; set; }

	public Box()
	{
		Squares = new Square[3, 3];
    }

	public Box(int[] values)
	{
		Squares = new Square[3, 3];
        
		for(int i = 0; i < 3; i++)
		{
			for(int j = 0; j < 3; j++)
			{
				int value = values[i * 3 + j];
				bool isFixed = value != 0;
				Squares[i, j] = new Square(value, isFixed);
			}
		}	
	}

	public Box(Box box)
	{
		Squares = new Square[3, 3];
        for (int i = 0; i < 3; i++)
		{
			for(int j = 0; j < 3; j++)
			{
				Squares[i, j] = box.Squares[i, j];
			}
		}
	}

	public void Switch(Coord posA, Coord posB)
	{
		Square temp = Squares[posA.x, posB.y];
		Squares[posA.x, posA.y] = Squares[posB.x, posB.y];
		Squares[posB.x, posB.y] = temp;
    }

	public void FillRandom()
    {
        Random random = new();
        Square[] allSquares = GetRow(0).Concat(GetRow(1).Concat(GetRow(2))).ToArray();
		int[] usedNumbers = allSquares.Select(n => n.value).ToArray();
		Queue<int> availableNumbers = new (
									Enumerable.Range(1, 9)
									.Where(n => !usedNumbers.Contains(n))
									.OrderBy(x => random.Next()));

        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
			    if (Squares[i, j].value == 0) Squares[i, j].SetValue(availableNumbers.Dequeue());
            }
        }
		

    }

	public void FillEmpty()
	{
		for(int i = 0; i < 3; i++)
		{
			for(int j = 0; j < 3; j++)
			{
				if(Squares[i, j].value == 0)
				{
					Squares[i, j] = new Square();
				}
			}
        }
    }

	//Zero indexed
	public Square[] GetRow(int row)
	{
        return new Square[] { Squares[row, 0], Squares[row, 1], Squares[row, 2] };
    }

    //Zero indexed
    public Square[] GetColomn(int column)
    {
        return new Square[] { Squares[0, column], Squares[1, column], Squares[2, column] };
    }
}

//A single square in a box
public struct Square
{

	//Zero is used for an empty value
	public Square()
	{
		value = 0;
		isFixed = false;
	}

	public Square(int value, bool isFixed)
	{
		this.value = value;
		this.isFixed = isFixed;
    }
	public Square(int value) : this(value, true)
	{
		this.value = value;
	}

	public void SetValue(int value)
	{
		if (!isFixed) this.value = value;
		else throw new Exception("A fixed value should not be changed");
	}

    public int value { get; private set; }
	public bool isFixed;
}

public struct Coord
{
	public Coord(int x, int y)
	{
		this.x = x;
		this.y = y;
    }

    public int x, y;
}

public struct Evaluation
{
    public Dictionary<int, int> RowScores { get; } 
	public Dictionary<int, int> ColumnScores { get; }

    public Evaluation()
    {
        RowScores = new Dictionary<int, int>();
		ColumnScores = new Dictionary<int, int>();
		
		for (int i = 0; i < 9; i++)
        {
            RowScores[i] = 0;
            ColumnScores[i] = 0;
        }
    }

	public int TotalScore()
	{
		return RowScores.Values.Sum() + ColumnScores.Values.Sum();
    }
}
