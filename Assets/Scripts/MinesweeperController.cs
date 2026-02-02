using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;

public class MinesweeperController : MonoBehaviour
{
    [Header("GameConfig")]
    [SerializeField] private int width = 10;
    [SerializeField] private int height = 10;
    [SerializeField] private int minesCount = 10;

    [Header("CellSprites")]
    [SerializeField] private Sprite spriteClosed;
    [SerializeField] private Sprite spriteFlag;
    [SerializeField] private Sprite spriteMine;
    [SerializeField] private Sprite[] numberSprites; //0-8

    [Header("Grid")]
    [SerializeField] private Transform gridContainer;
    [SerializeField] private GridLayoutGroup gridLayout;
    
    [Header("UI")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TextMeshProUGUI gameOverText;
    [SerializeField] private Button restartButton;

    [Header("Prefabs")]
    [SerializeField] private Cell cellPrefab;

    private MinesweeperBoard board;
    private Cell[,] viewGrid;
    private bool inputLocked;
    
    private InputAction restartAction;

    private void Awake()
    {
        restartButton.onClick.AddListener(RestartGame);
        restartAction = new InputAction("Restart", binding: "<Keyboard>/r");
    }

    private void Start()
    {
        if (numberSprites == null || numberSprites.Length < 9)
        {
            Debug.LogError("Not enough number sprites assigned!");
            return;
        }
        RestartGame();
    }
    
    private void OnEnable()
    {
        restartAction.Enable();
        restartAction.performed += _ => RestartGame();
    }
    
    private void OnDisable()
    {
        restartAction.performed -= _ => RestartGame();
        restartAction.Disable();
    }

    public void RestartGame()
    {
        inputLocked = false;
        gameOverPanel.SetActive(false);
        
        board = new MinesweeperBoard(width, height, minesCount);
        
        board.OnCellUpdated += UpdateCellVisual;
        board.OnGameOver += HandleGameOver;
        
        GenerateGridVisuals();
    }

    private void GenerateGridVisuals()
    {
        foreach (Transform child in gridContainer) Destroy(child.gameObject);

        viewGrid = new Cell[width, height];
        gridLayout.constraintCount = width;

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Cell cell = Instantiate(cellPrefab, gridContainer);
                cell.Init(new Vector2Int(x, y), spriteClosed);
                cell.OnCellClicked += OnViewCellClicked;
                viewGrid[x, y] = cell;
            }
        }
    }
    
    private void OnViewCellClicked(Vector2Int pos, bool isLeftClick)
    {
        if (inputLocked) return;

        if (isLeftClick)
            board.Reveal(pos.x, pos.y);
        else
            board.ToggleFlag(pos.x, pos.y);
    }
    
    private void UpdateCellVisual(int x, int y, CellData data)
    {
        Cell cellView = viewGrid[x, y];
        Sprite targetSprite = spriteClosed;

        if (data.IsRevealed)
        {
            if (data.IsMine)
                targetSprite = spriteMine;
            else
                targetSprite = numberSprites[data.NeighborMines];
        }
        else if (data.IsFlagged)
        {
            targetSprite = spriteFlag;
        }

        cellView.UpdateSprite(targetSprite);
    }

    private void HandleGameOver(bool isWin)
    {
        inputLocked = true;
        gameOverPanel.SetActive(true);
        gameOverText.text = isWin ? "VICTORY!" : "GAME OVER";
        gameOverText.color = isWin ? Color.green : Color.red;
    }
}