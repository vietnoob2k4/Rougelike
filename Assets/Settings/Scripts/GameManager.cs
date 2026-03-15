using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;  // Đảm bảo đã dùng InputSystem

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    private float enemyStrengthMultiplier = 1.0f; // Hệ số sức mạnh kẻ địch

    public BoardManager BoardManager;
    public PlayerController PlayerController;
    public UIDocument UIDoc;
    private Label m_FoodLabel;
    private Label m_LevelLabel;
    private VisualElement m_GameOverPanel;
    private Label m_GameOverMessage;
    public TurnManager TurnManager { get; private set; }
    private int m_FoodAmount = 100;
    private int m_CurrentLevel = 1;
    private bool m_IsGameOver = false;
    public bool isFirstLevel = true; // Đánh dấu đây là màn đầu tiên


    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }
    //void Update()
    //{
    //    // Khi game đã kết thúc, bất kỳ phím nào nhấn sẽ reset game
    //    if (m_IsGameOver && Keyboard.current != null)
    //    {
    //        // Sử dụng anyKey nếu có, nếu không có thì có thể duyệt qua tất cả các key
    //        if (Keyboard.current.anyKey.wasPressedThisFrame)
    //        {
    //            StartNewGame();
    //        }
    //    }
    //}


    void Start()//UI
    {
        TurnManager = new TurnManager();
        TurnManager.OnTick += OnTurnHappen;

        m_FoodLabel = UIDoc.rootVisualElement.Q<Label>("FoodLabel");

        m_GameOverPanel = UIDoc.rootVisualElement.Q<VisualElement>("GameOverPanel");
        m_GameOverMessage = m_GameOverPanel.Q<Label>("GameOverMessage");
        m_LevelLabel = UIDoc.rootVisualElement.Q<Label>("Level");
        StartNewGame();
    }

    public void StartNewGame()
    {
        m_GameOverPanel.style.visibility = Visibility.Hidden;

        m_CurrentLevel = 1;
        m_FoodAmount = 8000;
        m_LevelLabel.text = "Level : " + m_CurrentLevel;
        enemyStrengthMultiplier = 1.0f; // Reset sức mạnh kẻ địch về ban đầu


        m_FoodLabel.text = "Food : " + m_FoodAmount;
        BoardManager.Clean();
        BoardManager.Init(m_CurrentLevel); 

        PlayerController.Init();
        PlayerController.Spawn(BoardManager, new Vector2Int(1, 1));
    }

    void OnTurnHappen()
    {
        if (m_IsGameOver) return; // Dừng nếu game đã kết thúc

        ChangeFood(-1);
    }

    public void ChangeFood(int amount)
    {
        m_FoodAmount += amount;
        m_FoodLabel.text = "Food : " + m_FoodAmount;

        if (m_FoodAmount <= 0)
        {
            PlayerController.GameOver();
            m_GameOverPanel.style.visibility = Visibility.Visible;
            m_GameOverMessage.text = "Game Over! Press (R) to restart\n\n You Survived " + m_CurrentLevel + " days";
            m_IsGameOver = true;  // Đánh dấu game đã kết thúc
            TurnManager.OnTick -= OnTurnHappen; // Ngừng cập nhật vòng lặp

        }

    }
    public void NewLevel()
    {
        m_CurrentLevel++;  // Cập nhật level mới trước
        m_LevelLabel.text = "Level : " + m_CurrentLevel;

        BoardManager.Clean();
        BoardManager.Init(m_CurrentLevel);
        PlayerController.Spawn(BoardManager, new Vector2Int(1, 1));

        enemyStrengthMultiplier += 0.1f; // Mỗi màn, kẻ địch sẽ mạnh hơn 10%

    }
    public float GetEnemyStrengthMultiplier()
    {
        return enemyStrengthMultiplier;
    }
    void Update()
    {
        if (m_IsGameOver && Keyboard.current != null)
        {
            if (Keyboard.current.rKey.wasPressedThisFrame) // Nhấn phím R để restart
            {
                StartNewGame();
                m_IsGameOver = false;
                TurnManager.OnTick += OnTurnHappen; // Bật lại vòng lặp TurnManager
            }
        }
    }


}