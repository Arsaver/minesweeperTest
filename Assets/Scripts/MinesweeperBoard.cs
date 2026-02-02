using System;

public class CellData
{
    public bool IsMine;
    public bool IsRevealed;
    public bool IsFlagged;
    public int NeighborMines;
}

public class MinesweeperBoard
{
    public int Width { get; private set; }
    public int Height { get; private set; }
    public int TotalMines { get; private set; }

    private CellData[,] grid;
    private bool isInitialized;
    private int revealedCount;
    
    public event Action<int, int, CellData> OnCellUpdated;
    public event Action<bool> OnGameOver; // true = win, false = lose

    public MinesweeperBoard(int width, int height, int mines)
    {
        Width = width;
        Height = height;
        TotalMines = Math.Clamp(mines, 1, width * height - 1);
        
        grid = new CellData[Width, Height];
        for (int x = 0; x < Width; x++)
            for (int y = 0; y < Height; y++)
                grid[x, y] = new CellData();
    }

    public void ToggleFlag(int x, int y)
    {
        if (!IsValid(x, y)) return;
        var cell = grid[x, y];

        if (cell.IsRevealed) return;

        cell.IsFlagged = !cell.IsFlagged;
        OnCellUpdated?.Invoke(x, y, cell);
    }

    public void Reveal(int x, int y)
    {
        if (!IsValid(x, y)) return;
        var cell = grid[x, y];

        if (cell.IsFlagged || cell.IsRevealed) return;
        
        if (!isInitialized)
        {
            GenerateMines(safeX: x, safeY: y);
            isInitialized = true;
        }

        cell.IsRevealed = true;

        if (cell.IsMine)
        {
            OnCellUpdated?.Invoke(x, y, cell);
            RevealAllMines();
            OnGameOver?.Invoke(false);
        }
        else
        {
            revealedCount++;
            OnCellUpdated?.Invoke(x, y, cell);

            if (cell.NeighborMines == 0)
            {
                RevealNeighbors(x, y);
            }

            CheckWin();
        }
    }

    private void GenerateMines(int safeX, int safeY)
    {
        int placed = 0;
        Random rng = new Random();

        while (placed < TotalMines)
        {
            int x = rng.Next(Width);
            int y = rng.Next(Height);
            
            if (!grid[x, y].IsMine && (x != safeX || y != safeY))
            {
                grid[x, y].IsMine = true;
                placed++;
            }
        }
        
        for (int x = 0; x < Width; x++)
        {
            for (int y = 0; y < Height; y++)
            {
                if (!grid[x, y].IsMine)
                {
                    grid[x, y].NeighborMines = CountMinesAround(x, y);
                }
            }
        }
    }

    private void RevealNeighbors(int centerX, int centerY)
    {
        for (int x = centerX - 1; x <= centerX + 1; x++)
        {
            for (int y = centerY - 1; y <= centerY + 1; y++)
            {
                if (x == centerX && y == centerY) continue;
                Reveal(x, y);
            }
        }
    }

    private int CountMinesAround(int cx, int cy)
    {
        int count = 0;
        for (int x = cx - 1; x <= cx + 1; x++)
        {
            for (int y = cy - 1; y <= cy + 1; y++)
            {
                if (IsValid(x, y) && grid[x, y].IsMine) count++;
            }
        }
        return count;
    }

    private void RevealAllMines()
    {
        for (int x = 0; x < Width; x++)
        {
            for (int y = 0; y < Height; y++)
            {
                if (grid[x, y].IsMine && !grid[x, y].IsRevealed)
                {
                    grid[x, y].IsRevealed = true;
                    OnCellUpdated?.Invoke(x, y, grid[x, y]);
                }
            }
        }
    }

    private void CheckWin()
    {
        int safeCells = (Width * Height) - TotalMines;
        if (revealedCount >= safeCells)
        {
            OnGameOver?.Invoke(true);
        }
    }

    private bool IsValid(int x, int y)
    {
        return x >= 0 && x < Width && y >= 0 && y < Height;
    }
}