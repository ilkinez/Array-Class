namespace ClassPractice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] newmatrix =
            {
                { 1, 2, 3 },
                { 4, 5, 6 }
            };

            SumMatrix calculate = new(newmatrix);
            Console.WriteLine(calculate.SumElements());
        }
    }

    //public class Films
    //{
    //    public string name;
    //    public string director;
    //    public int releasedate;

    //    public Films(string filmName, string directorName, int releaseDate)
    //    {
    //        name = filmName;
    //        director = directorName;
    //        releasedate = releaseDate;
    //    }
    //}

    //public class Matrix
    //{
    //    public int row;
    //    public int col;

    //    public Matrix(int row, int col)
    //    {
    //        int[,] matrix = new int[row, col];
    //    }
    //}

    public class SumMatrix
    {
        public int[,] matrix;

        public SumMatrix(int[,] inputMatrix)
        {
            matrix = inputMatrix;
        }

        public int SumElements()
        {
            int row = matrix.GetLength(0);
            int col = matrix.GetLength(1);
            int sum = 0;

            for (int i = 0; i < row; i++)
            {
                for(int j = 0; j < col; j++)
                {
                    sum += matrix[i, j];
                }
            }
            return sum;
        }

    }
}
