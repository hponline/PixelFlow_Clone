using Lean.Pool;
using NaughtyAttributes;
using System;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    public int SessionId { get; private set; } // oturum eşit mi diye

    [SerializeField] TransitionScreen transitionScreen;
    [SerializeField] WinPanel winPanel;

    public TileDatabase database;
    public Transform blockContainer;

    public LevelList levelList;
    [SerializeField] int _TestCurrentLevel = 0;
    [SerializeField] int maxLevel = 0;
    [SerializeField] int currentLevel;
    public int MaxLevel => maxLevel;
    public int CurrentLevel => currentLevel;

    [SerializeField] Block[,] grid;
    public Grid gridComponent;

    [Header("Play Area (Ortalama ve Ölçekleme)")]
    [SerializeField] Transform playAreaMin;
    [SerializeField] Transform playAreaMax;
    [Tooltip("Block prefablarının tasarlandığı referans hücre boyutu (Grid component'inin şu anki Cell Size'ı, örn. 0.33).")]
    [SerializeField] float referenceCellSize = 0.33f;

    float currentVisualScale = 1f;

    GridContext gridContext;
    int remainingBlocks;

    [Header("Test")]
    [SerializeField] bool Test = false;

    [SerializeField] List<GameObject> activeBlocks;

    [Header("PlayerPrefs")]
    const string KEYS_CURRENT_LEVEL = "currentLevel";

    public int ActiveBlocksCount => activeBlocks.Count;

    bool isActive = false;

    public readonly LevelAnalyticsTracker _analytics = new LevelAnalyticsTracker();

    private void Awake()
    {
        Instance = this;

        Setup();
    }

    private void OnEnable()
    {
        Block.OnBlockDestroyed += HandleBlockDestroyed;
        GameEvent.OnLevelLose += HandleLoseLevel;

        GameEvent.OnLevelCompleted += OnCheckLevel;
        GameEvent.OnLevelRestart += OnHandleLevelReset;
    }
    private void OnDisable()
    {
        Block.OnBlockDestroyed -= HandleBlockDestroyed;
        GameEvent.OnLevelLose -= HandleLoseLevel;

        GameEvent.OnLevelCompleted -= OnCheckLevel;
        GameEvent.OnLevelRestart -= OnHandleLevelReset;
    }

    void Start()
    {
        if (Test)
            LoadLevel(_TestCurrentLevel);
        else
            LoadLevel(currentLevel);

        CheckMaxLevel();
    }

    void Setup()
    {
        currentLevel = PlayerPrefs.GetInt(KEYS_CURRENT_LEVEL, 0);
    }

    void IncreaseSessionId() => SessionId++;

    void ClearLevel()
    {
        IncreaseSessionId();
        grid = null;
        remainingBlocks = 0;

        ProjectileRegistry.DespawnAll();

        for (int i = activeBlocks.Count - 1; i >= 0; i--)
        {
            var go = activeBlocks[i];
            if (go != null && go.activeInHierarchy)
                LeanPool.Despawn(go);
        }

        ClearBlocks();
        TurretManager.Instance.ClearAllTurrets();
        PlatePoolManager.Instance.ResetPlate();
    }

    public void Toggle() //
    {
        isActive = !isActive;

        foreach (var slot in activeBlocks)
        {
            slot.gameObject.SetActive(isActive);
        }
    }

    public void Outline() //
    {
        isActive = !isActive;

        foreach (var slot in activeBlocks)
        {
            slot.GetComponent<Outline>().enabled = isActive;
        }
    }

    void OnHandleLevelReset()
    {
        _analytics.RestartLevel();
        ClearLevel();
        LoadLevel(currentLevel);
    }

    void ClearBlocks() => activeBlocks.Clear();

    void OnCheckLevel() => BoosterManager.Instance.CheckLevelUnlocks(currentLevel + 1);

    void CompleteLevel()
    {
        int completedLvl = currentLevel;
        var config = LevelRewardManager.Instance.GrantLevelReward(completedLvl);
        SaveLevel(completedLvl);

        if (config != null)
            RewardFlyService.Instance.Play(config.GetRewards(), winPanel.CoinSpawnPos);

        //Analytics.Service.LogLevelEnd(completedLvl, true, 1, 1);
        _analytics.EndLevel(true);
        GameEvent.TriggerLevelCompleted();
    }

    void LoseLevel()
    {
        // kaç saniyede bitti (levelTimer) - kaç denemede geçti (attempt) eklenecek.
        int completedLvl = currentLevel;
        _analytics.EndLevel(false);
    }

    void DestroyActiveBlock(GameObject block) => activeBlocks.Remove(block);

    void HandleLoseLevel() => LoseLevel();

    void HandleBlockDestroyed(Block block)
    {
        if (block.sessionId != SessionId) return; // eski oturum

        DestroyActiveBlock(block.gameObject);
        if (grid == null || grid[block.gridX, block.gridZ] != block) return;
        grid[block.gridX, block.gridZ] = null;
        remainingBlocks--;

        if (remainingBlocks <= 0)
        {
            CompleteLevel();
        }
    }

    public void NextLevel()
    {
        int nextLevel = currentLevel + 1;
        //transitionScreen.ToggleTransitionScreen(); // ?? yeni loading ekranı entegre et!!!

        //StartCoroutine(GameManager.Instance.NextLevel());
        GameManager.Instance.SetState(GameState.Playing);
        ClearLevel();        
        LoadLevel(nextLevel);
        GameEvent.TriggerLevelChanged(nextLevel);
        UIManager.Instance.ClosePanel();

        SaveLevel(nextLevel);
    }

    public void LoadLevel(int levelIndex)
    {
        var lvl = Mathf.Clamp(levelIndex, 0, levelList.levels.Length - 1);
        var json = levelList.levels[lvl];

        LevelData levelData = JsonUtility.FromJson<LevelData>(json.text);
        GenerateLevel(levelData);

        _analytics.StartLevel(levelIndex);
    }

    void CheckMaxLevel() => maxLevel = levelList.levels.Length;

    /// <summary>
    /// Play area sınırları içine sığacak şekilde grid'in hücre boyutunu hesaplar,
    /// origin'i level'in merkezi Play Area'nın merkeziyle çakışacak şekilde ayarlar.
    /// Block'ların görsel scale'i için kullanılacak oranı currentVisualScale'e yazar.
    /// </summary>

    void ConfigureGrid(int width, int height)
    {
        if (playAreaMin == null || playAreaMax == null)
        {
            //Debug.LogWarning("PlayAreaMin/PlayAreaMax atanmamış, grid ortalama/ölçekleme atlanıyor.");
            currentVisualScale = 1f;
            return;
        }

        float playAreaWidth = playAreaMax.position.x - playAreaMin.position.x;
        float playAreaHeight = playAreaMax.position.z - playAreaMin.position.z;

        float cellSize = Mathf.Min(playAreaWidth / width, playAreaHeight / height);

        float totalGridWidth = width * cellSize;
        float totalGridHeight = height * cellSize;

        float offsetX = (playAreaWidth - totalGridWidth) / 2f;
        float offsetZ = (playAreaHeight - totalGridHeight) / 2f;

        Vector3 startPos = playAreaMin.position + new Vector3(offsetX, 0f, offsetZ);

        Vector3 cellSizeVector = gridComponent.cellSize;
        cellSizeVector.x = cellSize;
        cellSizeVector.z = cellSize;
        gridComponent.cellSize = cellSizeVector;

        gridComponent.transform.position = startPos;

        currentVisualScale = cellSize / referenceCellSize;
    }

    void GenerateLevel(LevelData levelData)
    {
        if (levelData == null || levelData.tiles == null) return;
        int expected = levelData.width * levelData.height;
        if (levelData.tiles.Length != expected) return;

        ConfigureGrid(levelData.width, levelData.height);

        grid = new Block[levelData.width, levelData.height];
        remainingBlocks = 0;

        for (int y = 0; y < levelData.height; y++)
        {
            for (int x = 0; x < levelData.width; x++)
            {
                int index = y * levelData.width + x;
                int value = levelData.tiles[index];

                if (!Enum.IsDefined(typeof(TileType), value))
                {
                    grid[x, y] = null;
                    continue;
                }

                TileType type = (TileType)value;
                if (type == TileType.None)
                {
                    grid[x, y] = null;
                    continue;
                }

                Vector3 pos = gridComponent.GetCellCenterWorld(new Vector3Int(x, 0, y));
                GameObject prefab = database.GetPrefab(type);
                GameObject spawned = LeanPool.Spawn(prefab, pos, Quaternion.identity, blockContainer);
                activeBlocks.Add(spawned);

                spawned.transform.localScale = prefab.transform.localScale * currentVisualScale;
                if (!spawned.TryGetComponent<Block>(out var _block)) continue;

                _block.ring = Mathf.Min(Mathf.Min(x, y), Mathf.Min(levelData.width - 1 - x, levelData.height - 1 - y));
                _block.gridX = x;
                _block.gridZ = y;
                grid[x, y] = _block;
                remainingBlocks++;
            }
        }

        gridContext = new GridContext
        {
            grid = grid,
            width = levelData.width,
            height = levelData.height,
        };

        TurretManager.Instance.SetGridContext(gridContext);

        if (levelData.turrets != null && levelData.turrets.Length > 0)
        {
            SpawnTurretsFromData(levelData.turrets);
        }
    }

    void SpawnTurretsFromData(TurretLinkData[] turretDataArray)
    {
        // id → Turret instance map
        Dictionary<int, Turret> spawnedMap = new Dictionary<int, Turret>();

        foreach (var data in turretDataArray)
        {
            TileType color = (TileType)data.color;
            Turret turret = TurretManager.Instance.SpawnTurretWithAmmo(color, data.ammo, data.state);
            spawnedMap[data.id] = turret;
        }

        // Link pass — her iki taraf spawn olduktan sonra
        foreach (var data in turretDataArray)
        {
            if (data.linkedTo == -1) continue;
            if (!spawnedMap.TryGetValue(data.id, out var turret)) continue;
            if (!spawnedMap.TryGetValue(data.linkedTo, out var target)) continue;

            var link = turret.GetComponent<TurretLink>();
            if (link == null || link.HasLink) continue;

            link.Link(target);
        }
    }

    public void SaveLevel(int level)
    {
        currentLevel = level;
        PlayerPrefs.SetInt(KEYS_CURRENT_LEVEL, currentLevel);
        PlayerPrefs.Save();
    }
}