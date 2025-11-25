using System.Linq;

//A intire sudoku with 9 boxes
public class Sudoku
{
	public Box[,] Boxes { get; set; }

	public Sudoku()
	{
		Boxes = new Box[3, 3];
	}

	public Sudoku(int[][] sudokuInNumbers)
	{
		Boxes = new Box[3, 3];
        for (int i = 0; i < 3; i++)
		{
			for (int j = 0; j < 3; j++)
			{ 
				Boxes[i, j] = new Box(sudokuInNumbers[i * 3 + j]);
            }
		}
	}

	public int Evaluate()
	{
		int score = 0;
		for (int i = 0; i < 9; i++)
		{
			score += EvaluateRow(i);
			score += EvaluateColumn(i);
		}

		return score;
	}

	public void FillRandom()
	{
        Box[] allBoxes = Boxes.Cast<Box>().ToArray();
        foreach(Box box in allBoxes)
		{
			box.FillRandom();
		}
	}

    //Zero indexed
    public int EvaluateRow(int row)
	{
        Func<int, Box[]> getBox = (i) => new Box[] { Boxes[1, i], Boxes[2, i], Boxes[3, i] };
		Func<Box, int, Square[]> getSquaresInBox = (box, i) => box.GetRow(i);
		return EvaluateUnit(row, getBox, getSquaresInBox);
	}

    //Zero indexed
    public int EvaluateColumn(int column)
	{
        Func<int, Box[]> getBox = (i) => new Box[] { Boxes[1, i], Boxes[2, i], Boxes[3, i] };
        Func<Box, int, Square[]> getSquaresInBox = (box, i) => box.GetColomn(i);
        return EvaluateUnit(column, getBox, getSquaresInBox);
    }

	//Zero indexed
	private int EvaluateUnit(int index, Func<int, Box[]> getBox, Func<Box, int, Square[]> getSquaresInBox)
	{
		int boxIndex = index / 3;
		int unitIndex = (index % 3) - 1;
		Box[] boxesInUnit = new Box[3];
		List<Square> squares = new();

		boxesInUnit = getBox(boxIndex);
		
		foreach(Box box in boxesInUnit)
		{
			squares.Concat(getSquaresInBox(box, unitIndex));
		}

		return EvaluateUnitSquares(squares.ToArray());	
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

	public void Switch(Coord posA, Coord posB)
	{
		Square temp = Squares[posA.x, posB.y];
		Squares[posA.x, posA.y] = Squares[posB.x, posB.y];
		Squares[posB.x, posB.y] = temp;
    }

	public void FillRandom()
	{
		Random random = new();
		Square[] allSquares = Squares.Cast<Square>().ToArray();
		int[] usedNumbers = allSquares.Select(n => n.value).ToArray();
		Queue<int> availableNumbers = new (
									Enumerable.Range(1, 9)
									.Where(n => !usedNumbers
									.Contains(n))
									.OrderBy(x => random.Next()));

		foreach(Square square in allSquares)
		{
			if (square.value == 0) square.SetValue(availableNumbers.Dequeue());
		}
	}

	//Zero indexed
	public Square[] GetRow(int row)
	{
		Func<int, Coord[]> getCoords = (i) => new Coord[] { new Coord(i, 0), new Coord(i, 1), new Coord(i, 2) };
		return GetSquares(row, getCoords);
	}

    //Zero indexed
    public Square[] GetColomn(int column)
	{
        Func<int, Coord[]> getCoords = (i) => new Coord[] { new Coord(0, i), new Coord(1, i), new Coord(2, i) };
		return GetSquares(column, getCoords); 
    }

	private Square[] GetSquares(int i, Func<int, Coord[]> f)
	{
		Coord[] indexes = f(i);
		return indexes.Select(n => Squares[n.x, n.y]).ToArray();
	}
}

//A single square in a box
public struct Square
{
	public Square(int value, bool isFixed)
	{
		this.value = value;
		this.isFixed = isFixed;
    }

	//Zero is used for an empty value
	public Square()
	{
		value = 0;
		isFixed = false;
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
