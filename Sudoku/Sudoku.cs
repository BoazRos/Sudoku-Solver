using System;

//A intire sudoku with 9 boxes
public class Sudoku
{
	public Box[3, 3] Boxes { get; set; } = new();

    public Sudoku()
	{
		
	}
}

//3x3 box that has to contain al 9 numbers
public class Box
{
	public int[3, 3] Numbers { get; set; } = new();

	public Box()
	{

	}

	public void Switch(coord posA, coord posB)
	{
		int temp = Numbers.[posA.x, posB.y]
		Numbrsf 
	}
}

struct coord
{
	int x, y;
}