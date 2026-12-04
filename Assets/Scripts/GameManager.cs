using System.Collections.Generic;
using UnityEngine;

namespace CatchTheTreasure
{
    /// <summary>
    /// Cœur du jeu : construit le niveau depuis le texte, gère les états
    /// (prêt / en jeu / gagné / perdu), le chrono, les objets et la caméra.
    /// Il suffit de le mettre sur un GameObject vide dans une scène.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        [Tooltip("Matériau des sprites (non éclairé). Créé automatiquement par le menu Catch The Treasure.")]
        public Material spriteMaterial;

        [Tooltip("Repartir du niveau 1 au lancement (pratique pour tester).")]
        public bool alwaysStartAtLevel1;

        public static GameManager Instance { get; private set; }
        public GridMap Map { get; private set; }
        public PlayerController Player { get; private set; }

        enum State { Ready, Playing, Won, Lost }

        const string SaveKey = "ctt_level";
        const float HudSpace = 1.8f;   // place réservée en haut pour la barre d'infos (en unités)
        const float Margin = 0.4f;

        readonly Joystick joystick = new Joystick();
        readonly List<Enemy> enemies = new List<Enemy>();
        readonly List<Pickup> pickups = new List<Pickup>();
        readonly List<GameObject> doors = new List<GameObject>();

        State state;
        int levelIndex;
        float timeLeft, stateTimer, shake, hintCooldown, lastAspect;
        bool hasKey, hasTreasure;
        Transform levelRoot;
        SpriteRenderer exitMarker;
        Camera cam;
        Vector3 camBase;
        Hud hud;
        Vector2Int lastPlayerTile;

        void Awake()
        {
            Instance = this;
            Application.targetFrameRate = 60;

            SpriteFactory.Material = spriteMaterial ? spriteMaterial : FindSpriteMaterial();

            cam = Camera.main;
            if (!cam)
            {
                var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
                cam = camGo.AddComponent<Camera>();
            }
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Palette.Sea;

            hud = Hud.Create();
        }

        void Start()
        {
            int saved = alwaysStartAtLevel1 ? 0 : PlayerPrefs.GetInt(SaveKey, 0);
            LoadLevel(Mathf.Clamp(saved, 0, Levels.All.Length - 1));
        }

        static Material FindSpriteMaterial()
        {
            var shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            if (!shader) shader = Shader.Find("Sprites/Default");
            return shader ? new Material(shader) : null;
        }

        // ------------------------------------------------------------ Construction du niveau
        void LoadLevel(int index)
        {
            levelIndex = index;
            StopAllCoroutines();
            if (levelRoot) Destroy(levelRoot.gameObject);
            enemies.Clear();
            pickups.Clear();
            doors.Clear();

            levelRoot = new GameObject("Level").transform;
            LevelDef def = Levels.All[index];
            Map = new GridMap(def.Rows);
            Vector2 spawn = Vector2.zero;

            for (int y = 0; y < Map.Height; y++)
            {
                for (int x = 0; x < Map.Width; x++)
                {
                    char c = Map[x, y];
                    Vector2 p = Map.TileToWorld(x, y);

                    if (c == '#')
                    {
                        SpriteFactory.Create("Wall", SpriteFactory.Square, Palette.Wall, p, 1f, 1, levelRoot);
                        continue;
                    }

                    SpriteFactory.Create("Deck", SpriteFactory.Square, y % 2 == 0 ? Palette.DeckA : Palette.DeckB, p, 1f, 0, levelRoot);

                    switch (c)
                    {
                        case 'S': spawn = p; break;
                        case 'E':
                            exitMarker = SpriteFactory.Create("Exit", SpriteFactory.Square, Palette.Exit, p, 0.9f, 1, levelRoot);
                            break;
                        case 'D':
                            var door = SpriteFactory.Create("Door", SpriteFactory.Square, Palette.Door, p, 1f, 2, levelRoot);
                            SpriteFactory.Create("DoorInner", SpriteFactory.Square, Palette.DoorInner, Vector2.zero, 0.6f, 3, door.transform);
                            doors.Add(door.gameObject);
                            break;
                        case 'K': pickups.Add(Pickup.Spawn(PickupType.Key, p, levelRoot)); break;
                        case 'T': pickups.Add(Pickup.Spawn(PickupType.Treasure, p, levelRoot)); break;
                        case 'P': pickups.Add(Pickup.Spawn(PickupType.Potion, p, levelRoot)); break;
                        case 'C': enemies.Add(ChaserEnemy.Spawn(p, levelRoot)); break;
                        case 'H': enemies.Add(PatrolEnemy.Spawn(p, Vector2.right, levelRoot)); break;
                        case 'V': enemies.Add(PatrolEnemy.Spawn(p, Vector2.down, levelRoot)); break;
                    }
                }
            }

            Player = PlayerController.Spawn(spawn, levelRoot);
            Map.DoorsOpen = false;
            hasKey = hasTreasure = false;
            timeLeft = def.Time;
            state = State.Ready;
            lastPlayerTile = Map.WorldToTile(spawn);
            Map.UpdateDistanceField(lastPlayerTile, true);

            FitCamera();
            hud.SetLevel(index + 1);
            hud.SetTimer(timeLeft, false);
            hud.SetObjectives(false, false);
            hud.ShowOverlay("Niveau " + (index + 1),
                def.Name + "\n\nPrends la clé et le trésor,\npuis fuis par la passerelle verte !\n\nTouche l'écran pour jouer", -1);
        }

        // ------------------------------------------------------------ Boucle de jeu
        void Update()
        {
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            joystick.Update();
            hud.SetJoystick(joystick.Active && state == State.Playing, joystick.Origin, joystick.Knob, joystick.RadiusPx);

            if (exitMarker)
            {
                float a = (hasKey && hasTreasure ? 0.6f : 0.3f) + Mathf.Sin(Time.time * 4f) * 0.15f;
                exitMarker.color = new Color(Palette.Exit.r, Palette.Exit.g, Palette.Exit.b, a);
            }

            switch (state)
            {
                case State.Ready:
                    if (joystick.JustPressed || TouchInput.ConfirmKeyDown() || TouchInput.GetKeyboard() != Vector2.zero)
                    {
                        state = State.Playing;
                        hud.HideOverlay();
                    }
                    break;

                case State.Playing:
                    TickPlaying(dt);
                    break;

                case State.Won:
                case State.Lost:
                    stateTimer += dt;
                    if (stateTimer > 0.6f && (joystick.JustPressed || TouchInput.ConfirmKeyDown()))
                        LoadLevel(state == State.Won ? (levelIndex + 1) % Levels.All.Length : levelIndex);
                    break;
            }
        }

        void TickPlaying(float dt)
        {
            Vector2 input = joystick.Value;
            Vector2 keyboard = TouchInput.GetKeyboard();
            if (keyboard != Vector2.zero) input = keyboard;

            Player.Tick(input, dt);

            Vector2Int playerTile = Map.WorldToTile(Player.Position);
            if (playerTile != lastPlayerTile)
            {
                lastPlayerTile = playerTile;
                Map.UpdateDistanceField(playerTile);
            }

            foreach (var e in enemies)
            {
                e.Tick(dt, Player.Position);
                if (Vector2.Distance(e.Position, Player.Position) < Enemy.Radius + PlayerController.Radius - 0.05f)
                {
                    Lose("Attrapé !");
                    return;
                }
            }

            foreach (var p in pickups)
                if (!p.Collected && Vector2.Distance(p.Position, Player.Position) < 0.55f)
                    Collect(p);

            hintCooldown -= dt;
            if (Map[playerTile] == 'E')
            {
                if (hasKey && hasTreasure)
                {
                    Win();
                    return;
                }
                if (hintCooldown <= 0f)
                {
                    hud.Toast("Il te manque le trésor !");
                    hintCooldown = 2f;
                }
            }

            timeLeft -= dt;
            hud.SetTimer(timeLeft, timeLeft < 10f);
            if (timeLeft <= 0f) Lose("Temps écoulé !");
        }

        void Collect(Pickup p)
        {
            p.Collect();
            switch (p.Type)
            {
                case PickupType.Key:
                    hasKey = true;
                    OpenDoors();
                    hud.Toast("Clé trouvée : la porte s'ouvre !");
                    break;
                case PickupType.Treasure:
                    hasTreasure = true;
                    Player.SetCarrying(true);
                    hud.Toast(hasKey ? "Trésor récupéré ! Fuis !" : "Trésor récupéré ! Trouve la clé !");
                    break;
                case PickupType.Potion:
                    Player.Boost(5f);
                    hud.Toast("Potion de vitesse !");
                    break;
            }
            hud.SetObjectives(hasKey, hasTreasure);
            shake = Mathf.Max(shake, 0.15f);
        }

        void OpenDoors()
        {
            Map.DoorsOpen = true;
            foreach (var d in doors)
                StartCoroutine(Effects.PopAndDestroy(d.transform, 0.35f));
            doors.Clear();
            Map.UpdateDistanceField(lastPlayerTile, true);
        }

        void Win()
        {
            state = State.Won;
            stateTimer = 0f;
            float ratio = timeLeft / Levels.All[levelIndex].Time;
            int stars = ratio > 0.5f ? 3 : ratio > 0.25f ? 2 : 1;
            bool last = levelIndex == Levels.All.Length - 1;
            PlayerPrefs.SetInt(SaveKey, (levelIndex + 1) % Levels.All.Length);
            PlayerPrefs.Save();
            hud.ShowOverlay("Trésor sauvé !",
                last ? "Tu as fini tous les niveaux !\n\nTouche pour recommencer" : "Touche pour le niveau suivant", stars);
            hud.Flash(new Color(1f, 0.85f, 0.2f, 0.5f));
            shake = 0.2f;
        }

        void Lose(string reason)
        {
            state = State.Lost;
            stateTimer = 0f;
            hud.ShowOverlay(reason, "Touche pour réessayer", -1);
            hud.Flash(new Color(1f, 0f, 0f, 0.6f));
            shake = 0.7f;
#if UNITY_ANDROID || UNITY_IOS
            Handheld.Vibrate();
#endif
        }

        // ------------------------------------------------------------ Caméra
        void FitCamera()
        {
            float halfH = Map.Height * 0.5f + Margin;
            float halfW = Map.Width * 0.5f + Margin;
            cam.orthographicSize = Mathf.Max(halfH + HudSpace * 0.5f, halfW / cam.aspect);
            camBase = new Vector3(0f, HudSpace * 0.5f, -10f);
            cam.transform.position = camBase;
            lastAspect = cam.aspect;
        }

        void LateUpdate()
        {
            if (Map != null && !Mathf.Approximately(cam.aspect, lastAspect)) FitCamera();

            shake = Mathf.MoveTowards(shake, 0f, Time.deltaTime * 2f);
            Vector2 offset = shake > 0f ? Random.insideUnitCircle * shake * 0.3f : Vector2.zero;
            cam.transform.position = camBase + (Vector3)offset;
        }
    }
}
