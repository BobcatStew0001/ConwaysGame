using System.Data;

public class ConwayLife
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
        int newRows = board.GetLength(0);
        
        int newCols = board.GetLength(1);
        
        int[,] newBoard = new int[newRows + 2, newCols + 2];
        
        for (int r = 0; r < newRows; r++)
        {
            for (int c = 0; c < newCols; c++)
            {
                newBoard[r + 1, c + 1] = board[r, c]; 
            }
          
        }
        return newBoard;
        
    }

    public static int[,] CropBoard(int[,] board)
    {
        var rows = board.GetLength(0);
        
        var cols = board.GetLength(1);
        
        var maxRow = -1;
        
        var minRow = rows;
        
        var maxCol = -1;
        
        var minCol = cols;

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (board[r, c] == 1)
                {
                    if (r < minRow)
                    {
                        minRow = r;
                    }

                    if (r > maxRow)
                    {
                        maxRow = r; 
                    }
                    if (c <minCol)
                    {
                        minCol = c;
                    }

                    if (c > maxCol)
                    {
                        maxCol = c; 
                    }
                }
            }

               
        }

        if (maxRow == -1)
        {
            return new int[1, 0];
        }
        var croppedRows = maxRow - minRow + 1;
        
        var croppedCols = maxCol - minCol + 1;
        
        var croppedBoards = new int[croppedRows, croppedCols];
        
        for (int r = minRow; r <= maxRow; r++)
        {
            for (int c = minCol; c <= maxCol; c++)
            {
                croppedBoards[r - minRow, c - minCol] = board[r, c];
            }
        }
        return croppedBoards;
    }
    public static int[,] GetGeneration(int[,] board, int generations)
    {
        for (int i = 0; i < generations; i++)
        {
            board = PadBoard(board);
            board = NextGeneration(board);
        }
        return CropBoard(board);
    }
}