using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class BoardManager : MonoBehaviour
{
    public class CellData
    {
        public bool Passable;
        public CellObject ContainedObject;

    }
    public FoodObject FoodPrefab;
    public SodaObject SodaPrefab;
    private CellData[,] m_BoardData;
    private Tilemap m_Tilemap;
    private Grid m_Grid;

    public ExitCellObject ExitCellPrefab;

    public GameObject enemyPrefab;  // Prefab của Enemy

    public WallObject WallPrefab;
    public int Width;
    public int Height;
    public Tile[] GroundTiles;
    public Tile[] BlockingTiles;
    public List<Vector2Int> m_EmptyCellsList;
    public bool isFirstLevel = true; // Đánh dấu đây là màn đầu tiên

    public Tile[] GroundTilesStage1;
    public Tile[] BlockingTilesStage1;
    public FoodObject FoodPrefabStage1;
    public SodaObject SodaPrefabStage1;
    public ExitCellObject ExitCellPrefabStage1;
    public GameObject enemyPrefabStage1;
    public WallObject WallPrefabStage1;

    public Tile[] GroundTilesStage2;
    public Tile[] BlockingTilesStage2;
    public FoodObject FoodPrefabStage2;
    public SodaObject SodaPrefabStage2;
    public ExitCellObject ExitCellPrefabStage2;
    public GameObject enemyPrefabStage2;
    public WallObject WallPrefabStage2;

    public Tile[] GroundTilesStage3;
    public Tile[] BlockingTilesStage3;
    public FoodObject FoodPrefabStage3;
    public SodaObject SodaPrefabStage3;
    public ExitCellObject ExitCellPrefabStage3;
    public GameObject enemyPrefabStage3;
    public WallObject WallPrefabStage3;
    public Tile[] GroundTilesStage4;
    public Tile[] BlockingTilesStage4;
    public FoodObject FoodPrefabStage4;
    public SodaObject SodaPrefabStage4;
    public ExitCellObject ExitCellPrefabStage4;
    public GameObject enemyPrefabStage4;
    public WallObject WallPrefabStage4;

    public Tile[] GroundTilesStage5;
    public Tile[] BlockingTilesStage5;
    public FoodObject FoodPrefabStage5;
    public SodaObject SodaPrefabStage5;
    public ExitCellObject ExitCellPrefabStage5;
    public GameObject enemyPrefabStage5;
    public WallObject WallPrefabStage5;

    void AddObject(CellObject obj, Vector2Int coord)
    {
        CellData data = m_BoardData[coord.x, coord.y];
        obj.transform.position = CellToWorld(coord);
        data.ContainedObject = obj;
        obj.Init(coord);
    }
    public void Init(int currentLevel)
    {
        if (currentLevel == 1) // Nếu là level 1 thì quay về stage 1
        {
            GroundTiles = GroundTilesStage1;
            BlockingTiles = BlockingTilesStage1;
            FoodPrefab = FoodPrefabStage1;
            SodaPrefab = SodaPrefabStage1;
            ExitCellPrefab = ExitCellPrefabStage1;
            enemyPrefab = enemyPrefabStage1;
            WallPrefab = WallPrefabStage1;
        }
        if (currentLevel >= 4)
        {
            GroundTiles = GroundTilesStage2;
            BlockingTiles = BlockingTilesStage2;
            FoodPrefab = FoodPrefabStage2;
            SodaPrefab = SodaPrefabStage2;
            ExitCellPrefab = ExitCellPrefabStage2;
            enemyPrefab = enemyPrefabStage2;
            WallPrefab = WallPrefabStage2;
        }
        if (currentLevel >= 7)
        {
            GroundTiles = GroundTilesStage3;
            BlockingTiles = BlockingTilesStage3;
            FoodPrefab = FoodPrefabStage3;
            SodaPrefab = SodaPrefabStage3;
            ExitCellPrefab = ExitCellPrefabStage3;
            enemyPrefab = enemyPrefabStage3;
            WallPrefab = WallPrefabStage3;
        }
        if (currentLevel >= 10)
        {
            GroundTiles = GroundTilesStage4;
            BlockingTiles = BlockingTilesStage4;
            FoodPrefab = FoodPrefabStage4;
            SodaPrefab = SodaPrefabStage4;
            ExitCellPrefab = ExitCellPrefabStage4;
            enemyPrefab = enemyPrefabStage4;
            WallPrefab = WallPrefabStage4;
        }
        if (currentLevel >= 13)
        {
            GroundTiles = GroundTilesStage5;
            BlockingTiles = BlockingTilesStage5;
            FoodPrefab = FoodPrefabStage5;
            SodaPrefab = SodaPrefabStage5;
            ExitCellPrefab = ExitCellPrefabStage5;
            enemyPrefab = enemyPrefabStage5;
            WallPrefab = WallPrefabStage5;
        }
        m_Tilemap = GetComponentInChildren<Tilemap>();
        m_Grid = GetComponentInChildren<Grid>();
        m_EmptyCellsList = new List<Vector2Int>();

        if (GroundTiles.Length == 0 || BlockingTiles.Length == 0)
        {
            Debug.LogError("GroundTiles hoặc BlockingTiles chưa được gán trong Inspector!");
        }

        m_BoardData = new CellData[Width, Height];

        for (int y = 0; y < Height; ++y)
        {
            for (int x = 0; x < Width; ++x)
            {
                Tile tile;
                m_BoardData[x, y] = new CellData();

                if (x == 0 || y == 0 || x == Width - 1 || y == Height - 1)
                {
                    tile = BlockingTiles[Random.Range(0, BlockingTiles.Length)];
                    m_BoardData[x, y].Passable = false;
                }
                else
                {
                    tile = GroundTiles[Random.Range(0, GroundTiles.Length)];
                    m_BoardData[x, y].Passable = true;
                    m_EmptyCellsList.Add(new Vector2Int(x, y));

                }

                m_Tilemap.SetTile(new Vector3Int(x, y, 0), tile);
                Tile testTile = GroundTiles[0];
                m_Tilemap.SetTile(new Vector3Int(0, 0, 0), testTile);
                Debug.Log("⚠️ Đã đặt tile tại (0,0)");
            }
        }
        Debug.Log("Số tile trong Tilemap: " + m_Tilemap.GetUsedTilesCount());
        m_EmptyCellsList.Remove(new Vector2Int(1, 1));
        Vector2Int endCoord = new Vector2Int(Width - 2, Height - 2);
        AddObject(Instantiate(ExitCellPrefab), endCoord);
        m_EmptyCellsList.Remove(endCoord);

        GenerateWall();
        GenerateFood();
        GenerateSoda();
        if (currentLevel > 1) // Nếu không phải màn đầu tiên thì tạo kẻ địch
        {
            GenerateEnemies(3);
        }
        if (currentLevel > 11)
        {
            GenerateEnemies(2);
        }

        isFirstLevel = false; // Sau khi khởi tạo màn đầu, các màn sau sẽ có kẻ địch

    }

    public Vector3 CellToWorld(Vector2Int cellIndex)
    {
        return m_Grid.GetCellCenterWorld((Vector3Int)cellIndex);
    }

    public CellData GetCellData(Vector2Int cellIndex)
    {
        if (cellIndex.x < 0 || cellIndex.x >= Width
            || cellIndex.y < 0 || cellIndex.y >= Height)
        {
            return null;
        }

        return m_BoardData[cellIndex.x, cellIndex.y];
    }
    void GenerateFood()
    {
        int foodCount = 5;
        for (int i = 0; i < foodCount; ++i)
        {
            int randomIndex = Random.Range(0, m_EmptyCellsList.Count);
            Vector2Int coord = m_EmptyCellsList[randomIndex];

            m_EmptyCellsList.RemoveAt(randomIndex);
            CellData data = m_BoardData[coord.x, coord.y];
            FoodObject newFood = Instantiate(FoodPrefab);
            newFood.transform.position = CellToWorld(coord);
            data.ContainedObject = newFood;
        }
    }
    void GenerateSoda()
    {
        Debug.Log("⚠️ GenerateSoda() đã được gọi");

        if (SodaPrefab == null)
        {
            Debug.LogError("❌ SodaPrefab chưa được gán trong Inspector!");
            return;
        }

        int sodaCount = 1;
        for (int i = 0; i < sodaCount; ++i)
        {
            if (m_EmptyCellsList.Count == 0)
            {
                Debug.LogWarning("⚠️ Không còn ô trống để đặt soda!");
                return;
            }

            int randomIndex = Random.Range(0, m_EmptyCellsList.Count);
            Vector2Int coord = m_EmptyCellsList[randomIndex];
            m_EmptyCellsList.RemoveAt(randomIndex);

            CellData data = m_BoardData[coord.x, coord.y];
            SodaObject newSoda = Instantiate(SodaPrefab);
            newSoda.transform.position = CellToWorld(coord);
            data.ContainedObject = newSoda;
            Debug.Log("Soda name: " + newSoda.gameObject.name);
            Debug.Log("Soda active? " + newSoda.gameObject.activeSelf);
            Debug.Log("✅ Đã spawn Soda tại: " + coord);
        }


    }

    void GenerateWall()
    {
        int wallCount = Random.Range(6, 10);
        for (int i = 0; i < wallCount; ++i)
        {
            int randomIndex = Random.Range(0, m_EmptyCellsList.Count);
            Vector2Int coord = m_EmptyCellsList[randomIndex];

            m_EmptyCellsList.RemoveAt(randomIndex);
            CellData data = m_BoardData[coord.x, coord.y];
            WallObject newWall = Instantiate(WallPrefab);
            newWall.Init(coord);


            newWall.transform.position = CellToWorld(coord);

            data.ContainedObject = newWall;
        }
    }
    void GenerateEnemies(int enemyCount)
    {
        Debug.Log("⚠️ GenerateEnemies() được gọi với số lượng: " + enemyCount);

        for (int i = 0; i < enemyCount; ++i)
        {
            if (m_EmptyCellsList.Count == 0) return; // Nếu hết ô trống thì dừng lại

            int randomIndex = Random.Range(0, m_EmptyCellsList.Count);
            Vector2Int coord = m_EmptyCellsList[randomIndex];
            m_EmptyCellsList.RemoveAt(randomIndex);

            // Đặt Enemy vào ô trống
            GameObject enemy = Instantiate(enemyPrefab);
            enemy.transform.position = CellToWorld(coord);
            Enemy enemyScript = enemy.GetComponent<Enemy>();
            if (enemyScript != null)
            {
                enemyScript.Init(coord);
                Debug.Log("✅ Gọi Init() cho Enemy tại: " + coord);
            }
            else
            {
                Debug.LogError("❌ EnemyPrefab không có script Enemy!");
            }
            // Cập nhật dữ liệu ô
            CellData data = m_BoardData[coord.x, coord.y];
            data.ContainedObject = enemy.GetComponent<CellObject>();
            Debug.Log("Spawned Enemy at: " + coord);
        }
    }


    public void SetCellTile(Vector2Int cellIndex, Tile tile)
    {
        m_Tilemap.SetTile(new Vector3Int(cellIndex.x, cellIndex.y, 0), tile);
    }
    public TileBase GetCellTile(Vector2Int cellIndex)
    {
        return m_Tilemap.GetTile(new Vector3Int(cellIndex.x, cellIndex.y, 0));
    }
    public void Clean()
    {
        //no board data, so exit early, nothing to clean
        if (m_BoardData == null)
            return;


        for (int y = 0; y < Height; ++y)
        {
            for (int x = 0; x < Width; ++x)
            {
                var cellData = m_BoardData[x, y];

                if (cellData.ContainedObject != null)
                {
                    //CAREFUL! Destroy the GameObject NOT just cellData.ContainedObject
                    //Otherwise what you are destroying is the JUST CellObject COMPONENT
                    //and not the whole gameobject with sprite
                    Destroy(cellData.ContainedObject.gameObject);
                }

                SetCellTile(new Vector2Int(x, y), null);
            }
        }
    }
}