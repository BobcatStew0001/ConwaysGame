
class Program
{
   
    
        static void Main(string[] args)
        {
            int[,] board = new int[,]
            {
                { 0, 0, 0 },
                { 1, 1, 1 },
                { 0, 0, 0 }
            };

            int generations = 2;
            int[,] result = ConwayLife.GetGeneration(board, generations);

            // Print the result
            for (int r = 0; r < result.GetLength(0); r++)
            {
                for (int c = 0; c < result.GetLength(1); c++)
                {
                    Console.Write(result[r, c] == 1 ? "▓▓" : "░░");
                }
                Console.WriteLine();
            }
        }
    }
