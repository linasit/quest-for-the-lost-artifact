using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class GameBootstrap : MonoBehaviour
{
    private readonly List<EnemyCharacter> guardians = new List<EnemyCharacter>();
    private readonly SideQuest sideQuest = new SideQuest();
    private readonly Vector3 rangerPosition = new Vector3(12f, 1f, -10f);

    private PlayerCharacter player;
    private RunePuzzle runePuzzle;
    private bool showRiddle;
    private bool sliceComplete;
    private string message = "Choose a hero to begin.";

    private void Start()
    {
        CreateCamera();
        CreateWorld();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            Restart();
            return;
        }

        if (player == null)
        {
            return;
        }

        player.InputEnabled = !showRiddle && !player.IsDead && !sliceComplete;

        if (Input.GetKeyDown(KeyCode.E) && !showRiddle && !player.IsDead && !sliceComplete)
        {
            Interact();
        }

        if (player.IsDead)
        {
            message = "You fell. Press R to restart.";
        }
        else if (sliceComplete)
        {
            message = "Vertical slice complete! The artifact location is revealed.";
        }
    }

    private void SelectHero(HeroType hero)
    {
        player = CreatePlayer(hero);
        SpawnGuardians();
        runePuzzle = CreateRunePuzzle();
        CreatePrimitive(PrimitiveType.Capsule, "Ranger", rangerPosition, Vector3.one, new Color(0.2f, 0.5f, 1f, 1f));
        message = "Press E near the ancient rune or the ranger.";
    }

    private PlayerCharacter CreatePlayer(HeroType hero)
    {
        GameObject playerObject = CreatePrimitive(
            PrimitiveType.Capsule,
            "Player - " + HeroDefinition.DisplayName(hero),
            new Vector3(0f, 1f, 10f),
            Vector3.one,
            GetHeroColor(hero));
        PlayerCharacter character = playerObject.AddComponent<PlayerCharacter>();
        character.Initialize(hero);
        return character;
    }

    private void SpawnGuardians()
    {
        CreateGuardian(new Vector3(-6f, 1f, 0f));
        CreateGuardian(new Vector3(6f, 1f, -2f));
    }

    private void CreateGuardian(Vector3 position)
    {
        GameObject enemyObject = CreatePrimitive(
            PrimitiveType.Capsule,
            "Island Guardian",
            position,
            Vector3.one,
            new Color(0.8f, 0.2f, 0.15f, 1f));
        EnemyCharacter enemy = enemyObject.AddComponent<EnemyCharacter>();
        enemy.Initialize(player, 30f);
        guardians.Add(enemy);
    }

    private RunePuzzle CreateRunePuzzle()
    {
        GameObject runeObject = CreatePrimitive(
            PrimitiveType.Cube,
            "Ancient Rune",
            new Vector3(-12f, 1f, -10f),
            new Vector3(2f, 2f, 1f),
            new Color(0.55f, 0.25f, 0.8f, 1f));
        return runeObject.AddComponent<RunePuzzle>();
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

        if (Vector3.Distance(player.transform.position, rangerPosition) > 3f)
        {
            return;
        }

        if (sideQuest.State == QuestState.NotAccepted)
        {
            sideQuest.Accept();
            message = "Side quest accepted: defeat both island guardians.";
        }
        else if (sideQuest.State == QuestState.Accepted)
        {
            int remaining = GuardiansRemaining();

            if (remaining == 0)
            {
                sideQuest.Complete(remaining);
                message = "Side quest complete: the ranger shares an artifact clue.";
                CheckSliceComplete();
            }
            else
            {
                message = "The ranger asks you to defeat " + remaining + " remaining guardian(s).";
            }
        }
        else
        {
            message = "The ranger: awaken the ancient rune to reveal the sanctum.";
        }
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
            CheckSliceComplete();
        }
        else
        {
            message = "The rune rejects that answer. Try again.";
        }
    }

    private void CheckSliceComplete()
    {
        if (runePuzzle != null && runePuzzle.IsSolved && sideQuest.State == QuestState.Completed)
        {
            sliceComplete = true;
            message = "Vertical slice complete! The artifact location is revealed.";
        }
    }

    private int GuardiansRemaining()
    {
        int remaining = 0;

        foreach (EnemyCharacter guardian in guardians)
        {
            if (guardian != null && !guardian.IsDead)
            {
                remaining++;
            }
        }

        return remaining;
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
        sunObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        CreatePrimitive(PrimitiveType.Cube, "Water", new Vector3(0f, -0.7f, 0f), new Vector3(70f, 0.2f, 70f), new Color(0.08f, 0.4f, 0.65f, 1f));
        CreatePrimitive(PrimitiveType.Cube, "Island", new Vector3(0f, -0.25f, 0f), new Vector3(38f, 0.5f, 38f), new Color(0.3f, 0.65f, 0.3f, 1f));
        CreatePrimitive(PrimitiveType.Cube, "Path", new Vector3(0f, 0.03f, 0f), new Vector3(4f, 0.06f, 30f), new Color(0.65f, 0.55f, 0.35f, 1f));

        CreateTree(-14f, 10f);
        CreateTree(14f, 10f);
        CreateTree(-15f, -2f);
        CreateTree(15f, 4f);
        CreateTree(-5f, -15f);
        CreateTree(6f, -15f);

        CreatePrimitive(PrimitiveType.Sphere, "Rock", new Vector3(-8f, 0.5f, 12f), new Vector3(2f, 1f, 2f), new Color(0.45f, 0.45f, 0.45f, 1f));
        CreatePrimitive(PrimitiveType.Sphere, "Rock", new Vector3(9f, 0.5f, 8f), new Vector3(2.5f, 1f, 2f), new Color(0.5f, 0.5f, 0.5f, 1f));
        CreatePrimitive(PrimitiveType.Sphere, "Mountain", new Vector3(-16f, 3f, -16f), new Vector3(6f, 6f, 6f), new Color(0.35f, 0.35f, 0.4f, 1f));
        CreatePrimitive(PrimitiveType.Sphere, "Mountain", new Vector3(16f, 3f, -16f), new Vector3(6f, 6f, 6f), new Color(0.4f, 0.4f, 0.45f, 1f));

        CreateRuinPillar(-14f, -8f);
        CreateRuinPillar(-10f, -8f);
        CreateRuinPillar(-14f, -12f);
        CreateRuinPillar(-10f, -12f);
    }

    private void CreateTree(float x, float z)
    {
        CreatePrimitive(PrimitiveType.Cylinder, "Tree Trunk", new Vector3(x, 1.5f, z), new Vector3(0.5f, 1.5f, 0.5f), new Color(0.35f, 0.2f, 0.1f, 1f));
        CreatePrimitive(PrimitiveType.Sphere, "Leaves", new Vector3(x, 3.5f, z), new Vector3(3f, 3f, 3f), new Color(0.1f, 0.5f, 0.15f, 1f));
    }

    private void CreateRuinPillar(float x, float z)
    {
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

    private void OnGUI()
    {
        if (player == null)
        {
            DrawCharacterSelection();
            return;
        }

        GUI.Box(new Rect(10f, 10f, 370f, 125f), GUIContent.none);
        string hud = "Hero: " + HeroDefinition.DisplayName(player.Hero) +
            "\nHealth: " + player.Health.ToString("0") + "/" + HeroDefinition.MaxHealth(player.Hero).ToString("0") +
            "\nGuardians remaining: " + GuardiansRemaining() +
            "\nSide quest: " + sideQuest.State;
        GUI.Label(new Rect(20f, 20f, 350f, 105f), hud);
        GUI.Label(new Rect(10f, Screen.height - 80f, Screen.width - 20f, 70f), message);

        if (showRiddle)
        {
            DrawRiddle();
        }

        if (player.IsDead || sliceComplete)
        {
            DrawEndPanel();
        }
    }

    private void DrawCharacterSelection()
    {
        float width = 560f;
        float height = 330f;
        Rect panel = new Rect((Screen.width - width) / 2f, (Screen.height - height) / 2f, width, height);
        GUI.Box(panel, "Quest for the Lost Artifact");
        GUI.Label(new Rect(panel.x + 20f, panel.y + 45f, panel.width - 40f, 30f), "Choose your hero");

        float y = panel.y + 90f;

        if (GUI.Button(new Rect(panel.x + 25f, y, 160f, 120f), "Warrior\nHigh strength and defense"))
        {
            SelectHero(HeroType.Warrior);
        }

        if (GUI.Button(new Rect(panel.x + 200f, y, 160f, 120f), "Mage\nSpells and ranged attacks"))
        {
            SelectHero(HeroType.Mage);
        }

        if (GUI.Button(new Rect(panel.x + 375f, y, 160f, 120f), "Rogue\nStealth and agility"))
        {
            SelectHero(HeroType.Rogue);
        }

        GUI.Label(new Rect(panel.x + 25f, panel.y + 240f, panel.width - 50f, 50f), "WASD / arrows to move. Space to attack. E to interact.");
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

    private void DrawEndPanel()
    {
        float width = 360f;
        float height = 140f;
        Rect panel = new Rect((Screen.width - width) / 2f, (Screen.height - height) / 2f, width, height);
        GUI.Box(panel, sliceComplete ? "Vertical Slice Complete" : "Game Over");
        GUI.Label(new Rect(panel.x + 20f, panel.y + 45f, panel.width - 40f, 30f), sliceComplete ? "Artifact location revealed." : "Your hero has fallen.");

        if (GUI.Button(new Rect(panel.x + 80f, panel.y + 85f, 200f, 40f), "Restart (R)"))
        {
            Restart();
        }
    }
}
