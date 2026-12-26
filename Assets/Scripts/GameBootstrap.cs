using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class GameBootstrap : MonoBehaviour
{
    private readonly List<EnemyCharacter> enemies = new List<EnemyCharacter>();
    private readonly List<GameObject> chests = new List<GameObject>();
    private readonly QuestSystem quests = new QuestSystem();
    private readonly Vector3 rangerPosition = new Vector3(14f, 1f, -12f);

    private PlayerCharacter player;
    private RunePuzzle runePuzzle;
    private bool showRiddle;
    private bool paused;
    private bool sliceComplete;
    private int chestsOpened;
    private string message = "Choose a hero to begin.";
    private string region = "Island";

    private void Start()
    {
        CreateCamera();
        CreateWorld();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F5))
        {
            SaveGame(true);
        }

        if (Input.GetKeyDown(KeyCode.F9))
        {
            LoadGame();
        }

        if (player == null)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.Escape) && !showRiddle && !player.IsDead && !sliceComplete)
        {
            paused = !paused;
        }

        if (Input.GetKeyDown(KeyCode.R) && !paused && !showRiddle)
        {
            Restart();
            return;
        }

        bool inputBlocked = paused || showRiddle || player.IsDead || sliceComplete;
        player.InputEnabled = !inputBlocked;

        if (!inputBlocked && Input.GetKeyDown(KeyCode.E))
        {
            Interact();
        }

        if (!inputBlocked && Input.GetKeyDown(KeyCode.Alpha1))
        {
            if (player.UsePotion())
            {
                message = "Potion used. Health and stamina restored.";
                SoundManager.Play("pickup");
            }
            else
            {
                message = "No potions available or already at full health and stamina.";
            }
        }

        if (player.IsDead)
        {
            message = "You fell. Press R to restart or load a save.";
        }
        else if (sliceComplete)
        {
            message = "Artifact claimed! The advanced prototype is complete.";
        }

        UpdateRegion();
    }

    private void SelectHero(HeroType hero)
    {
        player = CreatePlayer(hero);
        player.LeveledUp += OnPlayerLeveledUp;
        quests.AcceptMainQuest();
        SpawnEnemies();
        runePuzzle = CreateRunePuzzle();
        CreateRanger();
        CreateChests();
        message = "Main quest accepted: awaken the rune and defeat the Artifact Guardian.";
    }

    private PlayerCharacter CreatePlayer(HeroType hero)
    {
        GameObject playerObject = CreatePrimitive(
            PrimitiveType.Capsule,
            "Player - " + HeroDefinition.DisplayName(hero),
            new Vector3(0f, 1f, 12f),
            Vector3.one,
            GetHeroColor(hero));
        GameObject model = ModelAssetLoader.Load(
            "Models/hero_" + hero.ToString().ToLowerInvariant(),
            Vector3.zero,
            new Vector3(0.8f, 0.8f, 0.8f));
        AttachModel(playerObject, model, -1f);
        PlayerCharacter character = playerObject.AddComponent<PlayerCharacter>();
        character.Initialize(hero);
        return character;
    }

    private void SpawnEnemies()
    {
        CreateEnemy("guardian_jungle", new Vector3(-8f, 1f, 0f), false);
        CreateEnemy("guardian_ruins", new Vector3(8f, 1f, -2f), false);
        CreateEnemy("artifact_guardian", new Vector3(-18f, 1.5f, -18f), true);
    }

    private void CreateEnemy(string id, Vector3 position, bool isBoss)
    {
        Vector3 scale = isBoss ? new Vector3(1.5f, 1.5f, 1.5f) : Vector3.one;
        Color color = isBoss ? new Color(0.45f, 0.05f, 0.05f, 1f) : new Color(0.8f, 0.2f, 0.15f, 1f);
        GameObject enemyObject = CreatePrimitive(
            PrimitiveType.Capsule,
            isBoss ? "Artifact Guardian" : "Island Guardian",
            position,
            scale,
            color);
        string modelPath = isBoss ? "Models/enemy_boss" : "Models/enemy_guardian";
        float modelScale = isBoss ? 1.2f : 0.8f;
        GameObject model = ModelAssetLoader.Load(modelPath, Vector3.zero, new Vector3(modelScale, modelScale, modelScale));
        AttachModel(enemyObject, model, isBoss ? -1.5f : -1f);
        EnemyCharacter enemy = enemyObject.AddComponent<EnemyCharacter>();
        enemy.Initialize(player, id, isBoss);
        enemies.Add(enemy);
    }

    private RunePuzzle CreateRunePuzzle()
    {
        GameObject runeObject = CreatePrimitive(
            PrimitiveType.Cube,
            "Ancient Rune",
            new Vector3(-14f, 1f, -10f),
            new Vector3(2f, 2f, 1f),
            new Color(0.55f, 0.25f, 0.8f, 1f));
        return runeObject.AddComponent<RunePuzzle>();
    }

    private void CreateChests()
    {
        chests.Add(CreateChest(new Vector3(10f, 0.5f, 10f)));
        chests.Add(CreateChest(new Vector3(-10f, 0.5f, 12f)));
        chests.Add(CreateChest(new Vector3(16f, 0.5f, 2f)));
    }

    private void CreateRanger()
    {
        GameObject rangerObject = CreatePrimitive(PrimitiveType.Capsule, "Ranger", rangerPosition, Vector3.one, new Color(0.2f, 0.5f, 1f, 1f));
        GameObject model = ModelAssetLoader.Load("Models/ranger", Vector3.zero, new Vector3(0.8f, 0.8f, 0.8f));
        AttachModel(rangerObject, model, -1f);
    }

    private GameObject CreateChest(Vector3 position)
    {
        GameObject chest = ModelAssetLoader.Load("Models/treasure_chest", new Vector3(position.x, 0f, position.z), Vector3.one);

        if (chest == null)
        {
            chest = CreatePrimitive(PrimitiveType.Cube, "Treasure Chest", position, Vector3.one, new Color(0.55f, 0.35f, 0.1f, 1f));
        }

        return chest;
    }

    private void AttachModel(GameObject root, GameObject model, float localY)
    {
        if (model == null)
        {
            return;
        }

        Renderer objectRenderer = root.GetComponent<Renderer>();

        if (objectRenderer != null)
        {
            objectRenderer.enabled = false;
        }

        model.transform.SetParent(root.transform, false);
        model.transform.localPosition = new Vector3(0f, localY, 0f);
    }

    private void Interact()
    {
        if (runePuzzle != null && !runePuzzle.IsSolved &&
            Vector3.Distance(player.transform.position, runePuzzle.transform.position) <= 3f)
        {
            showRiddle = true;
            message = "Answer the rune to awaken it.";
            return;
        }

        if (Vector3.Distance(player.transform.position, rangerPosition) <= 3f)
        {
            InteractWithRanger();
            return;
        }

        for (int i = 0; i < chests.Count; i++)
        {
            if (chests[i] != null && chests[i].activeSelf &&
                Vector3.Distance(player.transform.position, chests[i].transform.position) <= 2.5f)
            {
                OpenChest(i);
                return;
            }
        }

        message = "Nothing to interact with here.";
    }

    private void InteractWithRanger()
    {
        if (quests.SideQuest == QuestState.NotAccepted)
        {
            quests.AcceptSideQuest();
            message = "Side quest accepted: defeat both island guardians and return.";
        }
        else if (quests.SideQuest == QuestState.Accepted)
        {
            int remaining = GuardiansRemaining();

            if (remaining == 0)
            {
                quests.CompleteSideQuest();
                player.GainExperience(50);
                player.AddGold(50);
                player.AddPotion(1);
                SoundManager.Play("quest");
                message = "Side quest complete! Reward: 50 XP and 50 gold.";
                SaveGame(false);
            }
            else
            {
                message = "The ranger asks you to defeat " + remaining + " remaining guardian(s).";
            }
        }
        else
        {
            message = "The Artifact Guardian waits in the mountain ruins.";
        }
    }

    private void OpenChest(int index)
    {
        GameObject chest = chests[index];

        if (chest == null || !chest.activeSelf)
        {
            return;
        }

        chest.SetActive(false);
        chestsOpened++;
        quests.AcceptTreasureQuest();
        player.GainExperience(20);
        player.AddGold(25);
        player.AddPotion(1);
        player.AddArtifactClue();

        if (index == 1)
        {
            player.EquipWeapon(1);
        }
        else if (index == 2)
        {
            player.EquipArmor(1);
        }

        SoundManager.Play("pickup");

        if (chestsOpened >= chests.Count)
        {
            quests.CompleteTreasureQuest();
            player.GainExperience(75);
            player.AddGold(100);
            player.AddPotion(2);
            SoundManager.Play("quest");
            message = "Treasure quest complete! Reward: 75 XP and 100 gold.";
        }
        else
        {
            message = "Treasure found! Reward: 20 XP and 25 gold. Chests: " + chestsOpened + "/" + chests.Count;
        }

        SaveGame(false);
    }

    private void SubmitRiddleAnswer(string answer)
    {
        if (runePuzzle == null)
        {
            return;
        }

        if (runePuzzle.SubmitAnswer(answer))
        {
            showRiddle = false;
            message = "The rune awakens. The sanctum path is open.";
            CheckMainQuest();
        }
        else
        {
            message = "The rune rejects that answer. Try again.";
        }
    }

    private void CheckMainQuest()
    {
        if (quests.MainQuest == QuestState.Accepted && runePuzzle != null && runePuzzle.IsSolved && BossDefeated())
        {
            quests.CompleteMainQuest();
            player.GainExperience(100);
            player.AddGold(100);
            SoundManager.Play("quest");
            sliceComplete = true;
            message = "Artifact claimed! Reward: 100 XP and 100 gold.";
            SaveGame(false);
        }
    }

    private int GuardiansRemaining()
    {
        int remaining = 0;

        foreach (EnemyCharacter enemy in enemies)
        {
            if (enemy != null && !enemy.IsBoss && !enemy.IsDead)
            {
                remaining++;
            }
        }

        return remaining;
    }

    private bool BossDefeated()
    {
        foreach (EnemyCharacter enemy in enemies)
        {
            if (enemy != null && enemy.IsBoss && enemy.IsDead)
            {
                return true;
            }
        }

        return false;
    }

    private void OnPlayerLeveledUp(int level)
    {
        message = "Level up! You are now level " + level + ".";
        SoundManager.Play("levelup");
        SaveGame(false);
    }

    private void SaveGame(bool showMessage)
    {
        if (player == null)
        {
            if (showMessage)
            {
                message = "Choose a hero before saving.";
            }

            return;
        }

        GameSaveData data = new GameSaveData();
        data.Hero = player.Hero.ToString();
        data.PlayerX = player.transform.position.x;
        data.PlayerY = player.transform.position.y;
        data.PlayerZ = player.transform.position.z;
        data.Health = player.Health;
        data.Stamina = player.Stamina;
        data.Level = player.Level;
        data.Experience = player.Experience;
        data.Gold = player.Gold;
        data.WeaponTier = player.WeaponTier;
        data.ArmorTier = player.ArmorTier;
        data.Potions = player.Potions;
        data.ArtifactClues = player.ArtifactClues;
        data.RuneSolved = runePuzzle != null && runePuzzle.IsSolved;
        data.MainQuestState = (int)quests.MainQuest;
        data.SideQuestState = (int)quests.SideQuest;
        data.TreasureQuestState = (int)quests.TreasureQuest;
        data.ChestsOpened = chestsOpened;
        data.SliceComplete = sliceComplete;
        data.OpenedChests = GetOpenedChests();
        data.DeadEnemies = GetDeadEnemyIds();

        if (GameSaveManager.Save(data))
        {
            if (showMessage)
            {
                message = "Game saved.";
            }
        }
        else if (showMessage)
        {
            message = "Unable to save game.";
        }
    }

    private void LoadGame()
    {
        GameSaveData data;

        if (!GameSaveManager.TryLoad(out data))
        {
            message = "No save found.";
            return;
        }

        HeroType hero;

        if (!System.Enum.TryParse<HeroType>(data.Hero, out hero))
        {
            message = "Save data is invalid.";
            return;
        }

        if (player == null)
        {
            SelectHero(hero);
        }
        else if (player.Hero != hero)
        {
            message = "Restart to load a different hero.";
            return;
        }

        player.Restore(data.Health, data.Stamina, data.Level, data.Experience, data.Gold, data.WeaponTier, data.ArmorTier, data.Potions, data.ArtifactClues, new Vector3(data.PlayerX, data.PlayerY, data.PlayerZ));
        quests.Restore((QuestState)data.MainQuestState, (QuestState)data.SideQuestState, (QuestState)data.TreasureQuestState);

        if (runePuzzle != null)
        {
            runePuzzle.Restore(data.RuneSolved);
        }

        chestsOpened = data.ChestsOpened;
        bool[] openedChests = data.OpenedChests;

        for (int i = 0; i < chests.Count; i++)
        {
            if (chests[i] == null)
            {
                continue;
            }

            bool opened = openedChests != null && i < openedChests.Length && openedChests[i];
            chests[i].SetActive(!opened);
        }

        string[] deadEnemies = data.DeadEnemies;

        foreach (EnemyCharacter enemy in enemies)
        {
            bool dead = false;

            if (deadEnemies != null)
            {
                for (int i = 0; i < deadEnemies.Length; i++)
                {
                    if (deadEnemies[i] == enemy.EnemyId)
                    {
                        dead = true;
                        break;
                    }
                }
            }

            enemy.Restore(dead);
        }

        sliceComplete = data.SliceComplete;
        paused = false;
        showRiddle = false;
        CheckMainQuest();
        message = sliceComplete ? "Artifact claimed! Game loaded." : "Game loaded.";
    }

    private string[] GetDeadEnemyIds()
    {
        List<string> ids = new List<string>();

        foreach (EnemyCharacter enemy in enemies)
        {
            if (enemy != null && enemy.IsDead)
            {
                ids.Add(enemy.EnemyId);
            }
        }

        return ids.ToArray();
    }

    private bool[] GetOpenedChests()
    {
        bool[] opened = new bool[chests.Count];

        for (int i = 0; i < chests.Count; i++)
        {
            opened[i] = chests[i] == null || !chests[i].activeSelf;
        }

        return opened;
    }

    private void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void CreateCamera()
    {
        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = 60f;
        cameraObject.AddComponent<AudioListener>();
        cameraObject.transform.position = new Vector3(0f, 14f, -14f);
        cameraObject.transform.LookAt(Vector3.zero);
    }

    private void CreateWorld()
    {
        RenderSettings.ambientLight = new Color(0.5f, 0.55f, 0.6f, 1f);

        GameObject sunObject = new GameObject("Sun");
        Light sun = sunObject.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.1f;
        sun.shadows = LightShadows.Soft;
        sunObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        CreatePrimitive(PrimitiveType.Cube, "Water", new Vector3(0f, -0.7f, 0f), new Vector3(80f, 0.2f, 80f), new Color(0.08f, 0.4f, 0.65f, 1f));
        CreatePrimitive(PrimitiveType.Cube, "Island", new Vector3(0f, -0.25f, 0f), new Vector3(50f, 0.5f, 50f), new Color(0.3f, 0.65f, 0.3f, 1f));
        CreatePrimitive(PrimitiveType.Cube, "Path", new Vector3(0f, 0.03f, 0f), new Vector3(4f, 0.06f, 40f), new Color(0.65f, 0.55f, 0.35f, 1f));
        CreatePrimitive(PrimitiveType.Cube, "Boss Arena", new Vector3(-18f, 0.02f, -18f), new Vector3(12f, 0.08f, 12f), new Color(0.3f, 0.3f, 0.35f, 1f));
        CreatePrimitive(PrimitiveType.Cube, "Ranger Camp", new Vector3(14f, 0.1f, -14f), new Vector3(4f, 0.2f, 4f), new Color(0.45f, 0.3f, 0.15f, 1f));

        CreateTree(-18f, 14f);
        CreateTree(18f, 14f);
        CreateTree(-20f, 2f);
        CreateTree(20f, 6f);
        CreateTree(-8f, -18f);
        CreateTree(8f, -18f);
        CreateTree(-16f, 8f);
        CreateTree(16f, -8f);

        if (ModelAssetLoader.Load("Models/rock", new Vector3(-8f, 0f, 12f), Vector3.one) == null)
        {
            CreatePrimitive(PrimitiveType.Sphere, "Rock", new Vector3(-8f, 0.5f, 12f), new Vector3(2f, 1f, 2f), new Color(0.45f, 0.45f, 0.45f, 1f));
        }

        if (ModelAssetLoader.Load("Models/rock_small", new Vector3(9f, 0f, 8f), Vector3.one) == null)
        {
            CreatePrimitive(PrimitiveType.Sphere, "Rock", new Vector3(9f, 0.5f, 8f), new Vector3(2.5f, 1f, 2f), new Color(0.5f, 0.5f, 0.5f, 1f));
        }

        if (ModelAssetLoader.Load("Models/cliff", new Vector3(-22f, 0f, -22f), new Vector3(1.5f, 1.5f, 1.5f)) == null)
        {
            CreatePrimitive(PrimitiveType.Sphere, "Mountain", new Vector3(-22f, 3f, -22f), new Vector3(6f, 6f, 6f), new Color(0.35f, 0.35f, 0.4f, 1f));
        }

        if (ModelAssetLoader.Load("Models/cliff", new Vector3(22f, 0f, -22f), new Vector3(1.5f, 1.5f, 1.5f)) == null)
        {
            CreatePrimitive(PrimitiveType.Sphere, "Mountain", new Vector3(22f, 3f, -22f), new Vector3(6f, 6f, 6f), new Color(0.4f, 0.4f, 0.45f, 1f));
        }

        ModelAssetLoader.Load("Models/bush", new Vector3(-12f, 0f, 6f), Vector3.one);
        ModelAssetLoader.Load("Models/bush", new Vector3(12f, 0f, -6f), Vector3.one);
        ModelAssetLoader.Load("Models/lantern", new Vector3(12f, 0f, -12f), Vector3.one);
        ModelAssetLoader.Load("Models/lantern", new Vector3(-12f, 0f, -10f), Vector3.one);
        ModelAssetLoader.Load("Models/barrel", new Vector3(13f, 0f, -13f), Vector3.one);
        ModelAssetLoader.Load("Models/pillar", new Vector3(14f, 0f, -10f), Vector3.one);

        CreateRuinPillar(-16f, -8f);
        CreateRuinPillar(-12f, -8f);
        CreateRuinPillar(-16f, -12f);
        CreateRuinPillar(-12f, -12f);
    }

    private void CreateTree(float x, float z)
    {
        GameObject tree = ModelAssetLoader.Load("Models/tree", new Vector3(x, 0f, z), Vector3.one);

        if (tree != null)
        {
            return;
        }

        CreatePrimitive(PrimitiveType.Cylinder, "Tree Trunk", new Vector3(x, 1.5f, z), new Vector3(0.5f, 1.5f, 0.5f), new Color(0.35f, 0.2f, 0.1f, 1f));
        CreatePrimitive(PrimitiveType.Sphere, "Leaves", new Vector3(x, 3.5f, z), new Vector3(3f, 3f, 3f), new Color(0.1f, 0.5f, 0.15f, 1f));
    }

    private void CreateRuinPillar(float x, float z)
    {
        GameObject pillar = ModelAssetLoader.Load("Models/column", new Vector3(x, 0f, z), Vector3.one);

        if (pillar != null)
        {
            return;
        }

        CreatePrimitive(PrimitiveType.Cylinder, "Ruin Pillar", new Vector3(x, 2f, z), new Vector3(1f, 2f, 1f), new Color(0.55f, 0.52f, 0.48f, 1f));
    }

    private static GameObject CreatePrimitive(PrimitiveType type, string name, Vector3 position, Vector3 scale, Color color)
    {
        GameObject gameObject = GameObject.CreatePrimitive(type);
        gameObject.name = name;
        gameObject.transform.position = position;
        gameObject.transform.localScale = scale;

        Renderer objectRenderer = gameObject.GetComponent<Renderer>();
        Shader shader = Shader.Find("Standard");

        if (objectRenderer != null && shader != null)
        {
            Material material = new Material(shader);
            material.color = color;
            objectRenderer.material = material;
        }

        return gameObject;
    }

    private static Color GetHeroColor(HeroType hero)
    {
        switch (hero)
        {
            case HeroType.Warrior:
                return new Color(0.75f, 0.25f, 0.2f, 1f);
            case HeroType.Mage:
                return new Color(0.35f, 0.3f, 0.85f, 1f);
            case HeroType.Rogue:
                return new Color(0.2f, 0.65f, 0.35f, 1f);
            default:
                throw new System.ArgumentOutOfRangeException(nameof(hero));
        }
    }

    private void UpdateRegion()
    {
        Vector3 position = player.transform.position;

        if (position.x < -10f && position.z < -10f)
        {
            region = "Mountain Ruins";
        }
        else if (position.z > 8f)
        {
            region = "Jungle Shore";
        }
        else if (position.x > 10f)
        {
            region = "Ranger Camp";
        }
        else
        {
            region = "Ancient Ruins";
        }
    }

    private void OnGUI()
    {
        if (player == null)
        {
            DrawCharacterSelection();
            return;
        }

        DrawHUD();
        DrawQuestTracker();
        GUI.Label(new Rect(10f, Screen.height - 115f, Screen.width - 20f, 30f), "WASD move | Space attack | Q special | Shift dodge | E interact | 1 potion | Esc menu | F5 save | F9 load");
        GUI.Label(new Rect(10f, Screen.height - 80f, Screen.width - 20f, 70f), message);

        if (showRiddle)
        {
            DrawRiddle();
        }

        if (paused)
        {
            DrawPauseMenu();
        }

        if (player.IsDead || sliceComplete)
        {
            DrawEndPanel();
        }
    }

    private void DrawCharacterSelection()
    {
        float width = 600f;
        float height = 400f;
        Rect panel = new Rect((Screen.width - width) / 2f, (Screen.height - height) / 2f, width, height);
        GUI.Box(panel, "Quest for the Lost Artifact - Advanced Prototype");
        GUI.Label(new Rect(panel.x + 20f, panel.y + 45f, panel.width - 40f, 30f), "Choose your hero");

        float y = panel.y + 90f;

        if (GUI.Button(new Rect(panel.x + 25f, y, 170f, 120f), "Warrior\n" + HeroDefinition.Description(HeroType.Warrior) + "\nSpecial: " + HeroDefinition.SpecialName(HeroType.Warrior)))
        {
            SelectHero(HeroType.Warrior);
        }

        if (GUI.Button(new Rect(panel.x + 215f, y, 170f, 120f), "Mage\n" + HeroDefinition.Description(HeroType.Mage) + "\nSpecial: " + HeroDefinition.SpecialName(HeroType.Mage)))
        {
            SelectHero(HeroType.Mage);
        }

        if (GUI.Button(new Rect(panel.x + 405f, y, 170f, 120f), "Rogue\n" + HeroDefinition.Description(HeroType.Rogue) + "\nSpecial: " + HeroDefinition.SpecialName(HeroType.Rogue)))
        {
            SelectHero(HeroType.Rogue);
        }

        GUI.Label(new Rect(panel.x + 25f, panel.y + 235f, panel.width - 50f, 50f), "WASD move. Space attack. Q special. Shift dodge. E interact.");

        if (GameSaveManager.Exists() && GUI.Button(new Rect(panel.x + 200f, panel.y + 305f, 200f, 40f), "Load Save (F9)"))
        {
            LoadGame();
        }
    }

    private void DrawHUD()
    {
        GUI.Box(new Rect(10f, 10f, 430f, 200f), GUIContent.none);
        string hud = "Hero: " + HeroDefinition.DisplayName(player.Hero) + "  Level: " + player.Level +
            "\nHealth: " + player.Health.ToString("0") + "/" + player.MaxHealth.ToString("0") +
            "  Stamina: " + player.Stamina.ToString("0") + "/" + player.MaxStamina.ToString("0") +
            "\nXP: " + player.Experience + "/" + player.ExperienceRequired + "  Gold: " + player.Gold +
            "\nPotions: " + player.Potions + "  Weapon: " + player.WeaponTier + "  Armor: " + player.ArmorTier + "  Clues: " + player.ArtifactClues +
            "\nRegion: " + region;
        GUI.Label(new Rect(20f, 20f, 410f, 180f), hud);
    }

    private void DrawQuestTracker()
    {
        float x = Screen.width - 330f;
        GUI.Box(new Rect(x, 10f, 320f, 150f), GUIContent.none);
        string tracker = "Main: " + quests.MainQuest +
            "\nSide: " + quests.SideQuest +
            "\nTreasure: " + quests.TreasureQuest +
            "\nChests: " + chestsOpened + "/" + chests.Count +
            "\nGuardians: " + GuardiansRemaining();
        GUI.Label(new Rect(x + 10f, 20f, 300f, 130f), tracker);
    }

    private void DrawRiddle()
    {
        float width = 520f;
        float height = 260f;
        Rect panel = new Rect((Screen.width - width) / 2f, (Screen.height - height) / 2f, width, height);
        GUI.Box(panel, "Ancient Rune");
        GUI.Label(new Rect(panel.x + 20f, panel.y + 50f, panel.width - 40f, 70f), "The more you take, the more you leave behind. What am I?");

        if (GUI.Button(new Rect(panel.x + 20f, panel.y + 130f, 150f, 50f), "Footsteps"))
        {
            SubmitRiddleAnswer("Footsteps");
        }

        if (GUI.Button(new Rect(panel.x + 185f, panel.y + 130f, 150f, 50f), "Shadows"))
        {
            SubmitRiddleAnswer("Shadows");
        }

        if (GUI.Button(new Rect(panel.x + 350f, panel.y + 130f, 150f, 50f), "Stones"))
        {
            SubmitRiddleAnswer("Stones");
        }

        GUI.Label(new Rect(panel.x + 20f, panel.y + 195f, panel.width - 40f, 50f), message);
    }

    private void DrawPauseMenu()
    {
        float width = 360f;
        float height = 260f;
        Rect panel = new Rect((Screen.width - width) / 2f, (Screen.height - height) / 2f, width, height);
        GUI.Box(panel, "Paused");

        if (GUI.Button(new Rect(panel.x + 80f, panel.y + 55f, 200f, 40f), "Resume"))
        {
            paused = false;
        }

        if (GUI.Button(new Rect(panel.x + 80f, panel.y + 105f, 200f, 40f), "Save (F5)"))
        {
            SaveGame(true);
        }

        if (GUI.Button(new Rect(panel.x + 80f, panel.y + 155f, 200f, 40f), "Load (F9)"))
        {
            LoadGame();
        }

        if (GUI.Button(new Rect(panel.x + 80f, panel.y + 205f, 200f, 40f), "Restart"))
        {
            Restart();
        }
    }

    private void DrawEndPanel()
    {
        float width = 420f;
        float height = 160f;
        Rect panel = new Rect((Screen.width - width) / 2f, (Screen.height - height) / 2f, width, height);
        GUI.Box(panel, sliceComplete ? "Artifact Claimed" : "Game Over");
        GUI.Label(new Rect(panel.x + 20f, panel.y + 45f, panel.width - 40f, 30f), sliceComplete ? "The legendary artifact is yours." : "Your hero has fallen.");

        if (GUI.Button(new Rect(panel.x + 110f, panel.y + 95f, 200f, 40f), "Restart (R)"))
        {
            Restart();
        }
    }
}
