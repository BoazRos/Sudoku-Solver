namespace SudokuUnitTests
{
    public class SudokuTests
    {
        [SetUp]
        public void Setup()
        {

        }

        [TestCase("", 162)]
        
        [TestCase("9 6 1 2 8 7 3 4 5 " +
                  "5 3 7 4 1 9 2 8 6 " +
                  "2 8 4 6 3 5 1 7 9 " +
                  "8 5 9 4 2 6 7 1 3 " +
                  "7 6 1 8 5 3 9 2 4 " +
                  "4 2 3 7 9 1 8 5 6 " +
                  "5 3 4 6 7 2 1 9 8 " +
                  "6 7 8 1 9 5 3 4 2 " +
                  "9 1 2 3 4 8 5 6 7", 0)]

        [TestCase("9 6 1 2 8 7 3 4 5 " +
                  "5 3 9 4 1 9 2 8 6 " +
                  "2 8 4 6 3 5 1 7 9 " +
                  "8 5 9 4 2 6 7 1 3 " +
                  "7 6 1 8 5 3 9 2 4 " +
                  "4 2 3 7 9 1 9 5 6 " +
                  "5 3 4 6 7 2 1 9 8 " +
                  "6 7 9 1 9 5 3 4 2 " +
                  "9 1 2 3 9 8 5 6 9", 10)]

        public void TestSudokuEvaluate(string sudokuString, int expected)
        {
            SudokuBuilder builder = new SudokuBuilder();
            Sudoku sudoku;
            if(sudokuString == "")
            {
                sudoku = builder.CreateEmpty();
            }
            else
            {
                sudoku = builder.BuildSudokuFromText(sudokuString);
            }

            Assert.IsTrue(sudoku.Evaluate() == expected);
        }
    }
}