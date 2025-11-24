using System.Linq;

//A intire sudoku with 9 boxes
public class Sudoku
{
	public Box[,] Boxes { get; set; }

    public Sudoku()
	{
		Boxes = new Box[3, 3];
	}

	public bool Evaluate()
	{
		throw new NotImplementedException();
	}
}

//3x3 box that has to contain al 9 numbers
public class Box
{
	public Square[,] Numbers { get; set; }

	public Box()
	{
		Numbers = new Square[3, 3];
    }	

	public void Switch(Coord posA, Coord posB)
	{
		Square temp = Numbers[posA.x, posB.y];
		Numbers[posA.x, posA.y] = Numbers[posB.x, posB.y];
		Numbers[posB.x, posB.y] = temp;
    }

	//Zero indexed
	public Square[] GetRow(int row)
	{
		Func<int, Coord[]> f = (i) => new Coord[] { new Coord(i, 0), new Coord(i, 1), new Coord(i, 2) };
		return GetSquares(row, f);
	}

	public Square[] GetColomn(int column)
	{
        Func<int, Coord[]> f = (i) => new Coord[] { new Coord(0, i), new Coord(1, i), new Coord(2, i) };
		return GetSquares(column, f); 
    }

	private Square[] GetSquares(int i, Func<int, Coord[]> f)
	{
		Coord[] indexes = f(i);
		return indexes.Select(n => Numbers[n.x, n.y]).ToArray();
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

	public void SetValue(int value)
	{
		if (!this.isFixed) this.value = value;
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
