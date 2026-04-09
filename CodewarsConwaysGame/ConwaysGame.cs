using System.Data;

public class ConwaysGame
{
    public static int NeighborCounter(int[,] board, int row, int col)
    {
        int count = 0;
        for (int dr = -1; dr <= 1; dr++)
        {
            for (int dc = -1; dc <= 1; dc++)
            {
                if (dr == 0 && dc == 0)
                {
                    continue;
                }
                if(row + dr >= 0 && row + dr < board.GetLength(0) && col + dc >= 0 && col + dc < board.GetLength(1) && board[row + dr, col + dc] == 1)
                {
                    count++;
                }
            }
            
        }
        return count;
    }

    public static int[,] NextGeneration(int[,] board)
    {
        int rows = board.GetLength(0);
        
        int cols = board.GetLength(1);
        
        int[,] newBoard = new int[rows, cols];
        
       
        
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                int neighbors = NeighborCounter(board,r,c);
                
                if (board[r, c] == 1)
                {
                    if (neighbors < 2 || neighbors > 3)
                    {
                        newBoard[r, c] = 0;
                    }
                    else
                    {
                        newBoard[r, c] = 1;
                    }
                    
                }
                else
                {
                    if (neighbors == 3)
                    {
                        newBoard[r, c] = 1;
                    }
                }
                                                     
                
            }
        }
        return newBoard;
    }

    public static int[,] PadBoard(int[,] board)
    {
        
    }
}