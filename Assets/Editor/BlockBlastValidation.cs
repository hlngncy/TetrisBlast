using System;
using System.Collections.Generic;
using System.Reflection;
using DG.Tweening;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Advertisements;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Object = UnityEngine.Object;

// Run with -batchmode -executeMethod BlockBlastValidation.Run (do not add -quit).
[InitializeOnLoad]
public static class BlockBlastValidation
{
    private const string Key = "BlockBlast.Validation";
    private static int frames;
    private static int checks;
    private static int stage;
    private static int runtimeErrors;
    private static double deadline;
    private static readonly List<string> results = new();
    static BlockBlastValidation()
    {
        EditorApplication.playModeStateChanged += OnModeChanged;
    }
    public static void Run()
    {
        SessionState.SetBool(Key, true);
        EditorSceneManager.OpenScene("Assets/Scenes/GameScene.unity");
        EditorApplication.EnterPlaymode();
    }
    private static void OnModeChanged(PlayModeStateChange change)
    {
        if (!SessionState.GetBool(Key, false) || change != PlayModeStateChange.EnteredPlayMode) return;
        frames = checks = stage = runtimeErrors = 0;
        Application.logMessageReceived += OnLog;
        deadline = EditorApplication.timeSinceStartup + 90;
        EditorApplication.update += Tick;
    }
    private static void OnLog(string condition, string trace, LogType type)
    {
        if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
        { runtimeErrors++; results.Add("RUNTIME ERROR " + condition + "\n" + trace); }
    }
    private static T Find<T>() where T : Object => Object.FindFirstObjectByType<T>(FindObjectsInactive.Include);
    private static void Check(bool value, string message)
    {
        if (!value) throw new Exception(message);
        checks++;
        results.Add("PASS " + message);
    }
    private static void Tick()
    {
        try
        {
            if (EditorApplication.timeSinceStartup > deadline) throw new Exception("Validation timed out");
            if (++frames < 15) return;
            if (stage == 0) { TestRules(); stage = 1; frames = 0; return; }
            if (stage == 1)
            {
                if (Find<BoardView>().HasClearingTiles) return;
                Check(GameSession.CanInteract, "Real clear animation completes and unlocks input");
                TestRestartAndAds();
                stage = 2;
                // Restart while a clear animation is active; its completion must not affect the new game.
                var board = Find<BoardView>();
                board.GetTile(0, 0).Occupy(PieceType.L);
                Find<BoardCoordinator>().Explode(new List<Tile> { board.GetTile(0, 0) });
                GameSession.StartNewGame();
                frames = 0;
                return;
            }
            if (stage == 2)
            {
                Check(GameSession.CanInteract && Find<ScoreManager>().Score == 0, "Restart cancels pending turn and tween state");
                Check(!Find<BoardView>().HasClearingTiles, "Restart leaves no clearing tiles");
                TestEffects();
                TestSubscriptions();
                Finish(0);
            }
        }
        catch (Exception e) { Debug.LogException(e); results.Add("FAIL " + e); Finish(1); }
    }
    private static void MeasureEffects(ClearBurst fx)
    {
        var method = typeof(ClearBurst).GetMethod("Advance", BindingFlags.NonPublic | BindingFlags.Instance);
        var advance = (Action<float>)Delegate.CreateDelegate(typeof(Action<float>), fx, method);
        var randomState = UnityEngine.Random.state;
        UnityEngine.Random.InitState(12345);
        Vector3 origin = Find<BoardView>().transform.position;
        // Warm both the simulation and Unity UI geometry buffers before measuring.
        for (int i = 0; i < 80; i++)
        {
            if (i % 20 == 0) ClearBurst.Bomb(origin);
            advance(1f / 60); Canvas.ForceUpdateCanvases();
        }
        var watch = new System.Diagnostics.Stopwatch();
        long allocated = GC.GetAllocatedBytesForCurrentThread();
        watch.Start();
        for (int i = 0; i < 240; i++)
        {
            if (i % 20 == 0) ClearBurst.Bomb(origin);
            advance(1f / 60); Canvas.ForceUpdateCanvases();
        }
        watch.Stop();
        allocated = GC.GetAllocatedBytesForCurrentThread() - allocated;
        results.Add($"METRIC VFX 240 simulated frames + forced Canvas rebuilds: {watch.Elapsed.TotalMilliseconds:F2} ms; managed allocations {allocated} bytes; child Graphics {fx.GetComponentsInChildren<Graphic>(true).Length}; child Transforms {fx.GetComponentsInChildren<Transform>(true).Length - 1}. Editor CPU only, not device FPS/GPU.");
        UnityEngine.Random.state = randomState;
        GameSession.StartNewGame();
    }
    private static void TestEffects()
    {
        var fx = Find<ClearBurst>();
        int capacity = fx.transform.childCount;
        for (int i = 0; i < 20; i++) ClearBurst.Bomb(Find<BoardView>().transform.position);
        fx.SendMessage("Advance", .1f);
        Check(fx.ActiveCount > 0, "Bomb shockwaves and sparks animate");
        Check(fx.transform.childCount == capacity, "Repeated explosions reuse the fixed VFX pool");
        foreach (var image in fx.GetComponentsInChildren<Graphic>())
            if (image.raycastTarget) throw new Exception("VFX intercepted pointer input");
        Check(true, "VFX never intercept drag input");
        fx.SendMessage("Advance", 2f);
        fx.SendMessage("Advance", 2f);
        fx.SendMessage("Advance", .01f);
        Check(fx.ActiveCount == 0, "All delayed shockwaves and particles expire");
        ClearBurst.Bomb(Find<BoardView>().transform.position);
        GameSession.StartNewGame();
        Check(fx.ActiveCount == 0, "Restart immediately removes active VFX");
        Canvas.ForceUpdateCanvases();
        Check(fx.RenderedQuadCount == 0, "Restart removes all batched effect geometry");
        Check(fx.GetComponentsInChildren<Graphic>().Length == 1, "Entire VFX pool uses one Graphic");
        Check(fx.GetComponentsInChildren<GraphicRaycaster>().Length == 0, "VFX canvas has no input raycaster");
        ClearBurst.Bomb(Find<BoardView>().transform.position);
        fx.SendMessage("Advance", .1f);
        Canvas.ForceUpdateCanvases();
        Check(fx.RenderedQuadCount > 0 && fx.RenderedQuadCount <= fx.ParticleCapacity, "Batched VFX emits bounded visible geometry");
        GameSession.Finish();
        Canvas.ForceUpdateCanvases();
        Check(fx.ActiveCount == 0 && fx.RenderedQuadCount == 0, "Game over clears VFX before the result screen");
        GameSession.StartNewGame();
        var scoreUI = Find<ScoreUI>();
        var render = typeof(ScoreUI).GetMethod("RenderScore", BindingFlags.NonPublic | BindingFlags.Instance);
        render.Invoke(scoreUI, new object[] { int.MaxValue });
        Check(((TMPro.TMP_Text)Get(scoreUI, "scoreText")).text == "2,147,483,647", "Allocation-free score formatting handles the full integer range");
        GameSession.StartNewGame();
        Check(((TMPro.TMP_Text)Get(scoreUI, "scoreText")).text == "0", "Score formatting resets to zero");
        MeasureEffects(fx);
    }
    private static void TestRules()
    {
        // Avoid real ad networking during validation; lifecycle is tested against a fake below.
        Find<AdsInitializer>().enabled = false;
        Find<InterstitialAds>().Client = new FakeAds();
        Set(Find<ScoreManager>(), "highScoreKey", "BlockBlast.Validation.HighScore");
        PlayerPrefs.DeleteKey("BlockBlast.Validation.HighScore");
        GameSession.StartNewGame();
        Canvas.ForceUpdateCanvases();
        var board = Find<BoardView>();
        var lines = Find<LineDetector>();
        var score = Find<ScoreManager>();
        var combo = Find<ComboManager>();
        var tray = Find<PieceTray>();
        Check(GameSession.CanInteract && tray.Pieces.Length == 3, "New game starts with a full tray");
        for (int y = 0; y < board.Height; y++)
            for (int x = 0; x < board.Width; x++)
                Check(board.TryGetTileAtWorldPoint(board.GetTile(x,y).transform.position, out var hit) && hit == board.GetTile(x,y), "Grid coordinate " + x + "," + y);
        for (int i = 0; i < 8; i++)
        {
            board.GetTile(i, 3).Occupy(PieceType.L);
            board.GetTile(4, i).Occupy(PieceType.L);
        }
        var cleared = new List<Tile>(64);
        lines.FindCompletedLines(cleared, out int count);
        Check(count == 2 && cleared.Count == 15, "Cross clears two lines and fifteen unique cells");
        long scanAllocation = GC.GetAllocatedBytesForCurrentThread();
        for (int repeat = 0; repeat < 200; repeat++) lines.FindCompletedLines(cleared, out count);
        scanAllocation = GC.GetAllocatedBytesForCurrentThread() - scanAllocation;
        Check(scanAllocation == 0 && cleared.Count == 15 && count == 2, "Repeated line scans allocate no managed memory and preserve crossing counts");
        EventBus.Publish(new LinesClearedEvent(cleared.Count, count));
        combo.RegisterTurn(count);
        Check(combo.Combo == 2 && score.Score == 500, "Cross scores 300 cell points plus 200 combo points");
        GameSession.StartNewGame();
        combo.RegisterTurn(1);
        Check(score.Score == 100 && combo.Combo == 1, "First combo immediately awards 100 points");
        combo.RegisterTurn(0); combo.RegisterTurn(0); combo.RegisterTurn(0);
        Check(combo.Combo == 0 && combo.BestCombo == 1, "Miss limit resets current combo and preserves best combo");
        GameSession.Finish();
        Check(score.Score == 100, "Final score survives game over");
        Check(Find<GameOverPanel>().gameObject.activeSelf, "Game-over panel displays final result");
        GameSession.StartNewGame();
        Check(score.Score == 0 && combo.Combo == 0 && combo.BestCombo == 0, "Restart resets score and both combo counters");
        for (int y = 0; y < 8; y++) for (int x = 0; x < 8; x++) board.GetTile(x,y).Occupy(PieceType.L);
        Find<BoardCoordinator>().EvaluateMoves();
        Check(GameSession.CanInteract, "No moves with remaining recovery tools does not end the game");
        var shuffles = Find<ShuffleManager>();
        int remaining = shuffles.RemainingShuffleCount;
        shuffles.Shuffle();
        Check(shuffles.RemainingShuffleCount == remaining - 1 && GameSession.CanInteract, "Shuffle refills tray then re-evaluates moves");
        var bombs = Find<BombManager>();
        Set(bombs, "bombCount", 0);
        for (int i = 0; i < remaining - 1; i++) shuffles.Shuffle();
        Check(GameSession.State == GameSession.Phase.GameOver, "No moves and exhausted recovery tools ends game");
        GameSession.StartNewGame();
        TestPlacementGeometry();
        // Exercise the actual placement, scoring, consumption and resolution path.
        GameSession.StartNewGame();
        Canvas.ForceUpdateCanvases();
        var piece = tray.GetPiece(0);
        AlignPiece(piece, board.GetTile(2,2));
        Check(piece.CanPlace(), "Actual prefab fits board at board scale");
        piece.Place();
        Check(score.Score == 40 && tray.GetPiece(0) == null, "Placement awards points once and consumes its tray slot");
        GameSession.StartNewGame();
        TestDragAndBomb();
        GameSession.StartNewGame();
        var pool = Find<PiecePool>();
        for (int i = 0; i < tray.SlotCount; i++)
        {
            pool.Release(tray.GetPiece(i));
            tray.RemovePiece(i);
        }
        var square = pool.Get(PieceType.Square);
        tray.SetPiece(0, square);
        AlignPiece(square, board.GetTile(2,2));
        Check(square.CanPlace(), "Square positioned for actual line clear");
        var occupied = new List<Tile>((List<Tile>)Get(square, "candidates"));
        int row = occupied[0].Coordinates.y;
        for (int x = 0; x < board.Width; x++)
            if (!occupied.Contains(board.GetTile(x,row))) board.GetTile(x,row).Occupy(PieceType.L);
        square.HighlightTiles();
        Check(((List<Tile>)Get(square,"linePreview")).Count == 8, "Placement preview lights the complete future row");
        Check(!occupied[0].IsOccupied, "Line preview does not mutate the board");
        square.UnHighlightTiles();
        Check(((List<Tile>)Get(square,"linePreview")).Count == 0, "Leaving a placement clears the complete line preview");
        square.Place();
        Check(score.Score == 300 && combo.Combo == 1, "Real final-tray placement scores placement, line and combo once");
        Check(tray.GetPiece(0) != null && tray.GetPiece(1) != null && tray.GetPiece(2) != null,
            "Last tray piece refills tray before move evaluation");
        Check(GameSession.State == GameSession.Phase.Resolving, "Input is locked during actual clear animation");
    }
    private static void AlignPiece(Piece piece, Tile tile)
    {
        var rect = (RectTransform)piece.transform;
        rect.DOKill();
        rect.localScale = Vector3.one;
        Canvas.ForceUpdateCanvases();
        var blocks = (List<Block>)Get(piece, "blocks");
        rect.position += tile.transform.position - blocks[0].WorldCenter;
    }
    private static void TestPlacementGeometry()
    {
        var pool = Find<PiecePool>();
        var board = Find<BoardView>();
        // Empty the tray so each type can be rented explicitly.
        GameSession.Finish();
        foreach (var type in pool.Types)
        {
            var piece = pool.Get(type);
            piece.transform.SetParent(Find<PieceTray>().transform, false);
            for (int r = 0; r < 4; r++)
            {
                AlignPiece(piece, board.GetTile(3,3));
                Check(piece.CanPlace(), type + " rotation " + r + " aligns with grid");
                var cells = (List<Tile>)Get(piece, "candidates");
                int minX = 8, minY = 8;
                foreach (var cell in cells) { minX = Mathf.Min(minX,cell.Coordinates.x); minY = Mathf.Min(minY,cell.Coordinates.y); }
                var actual = new HashSet<Vector2Int>();
                foreach (var cell in cells) actual.Add(cell.Coordinates - new Vector2Int(minX,minY));
                bool solverAgrees = false;
                foreach (var shape in piece.GetAllRotations()) solverAgrees |= actual.SetEquals(shape);
                Check(solverAgrees, type + " visual footprint agrees with game-over solver at rotation " + r);
                for (int i = 0; i < 100; i++) piece.HighlightTiles();
                Check(((List<Tile>)Get(piece,"highlighted")).Count == piece.Shape.Count, "Preview remains bounded for " + type);
                piece.Rotate90();
                piece.CompleteRotation();
            }
            pool.Release(piece);
            piece = pool.Get(type);
            Check(!piece.IsRotating && piece.transform.localRotation == Quaternion.identity && (int)Get(piece,"rotationIndex") == 0, "Pool resets rotation for " + type);
            pool.Release(piece);
            pool.Release(piece); // duplicate release must not duplicate a pooled instance
        }
    }
    private static void TestDragAndBomb()
    {
        var tray = Find<PieceTray>();
        var board = Find<BoardView>();
        var piece = tray.GetPiece(0);
        var drag = piece.GetComponent<PieceDrag>();
        var e = new PointerEventData(EventSystem.current) { pointerId = 0, position = Vector2.zero };
        drag.OnPointerClick(e);
        Check(piece.IsRotating, "Tapping a tray piece rotates it");
        piece.CompleteRotation();
        Check(piece.transform.localRotation != Quaternion.identity, "Tap rotation settles on an exact quarter turn");
        drag.OnBeginDrag(e);
        var shuffles = Find<ShuffleManager>();
        int count = shuffles.RemainingShuffleCount;
        shuffles.Shuffle();
        Check(shuffles.RemainingShuffleCount == count, "Shuffle is blocked during a drag");
        piece.Rotate90();
        AlignPiece(piece, board.GetTile(3,3));
        drag.OnEndDrag(e);
        Check(GameSession.DragOwner == null && !piece.IsRotating, "Release during rotation leaves no stale rotation or drag lock");
        GameSession.StartNewGame();
        var bombs = Find<BombManager>();
        int remaining = bombs.RemainingBombCount;
        var camera = Find<Canvas>().rootCanvas.worldCamera;
        e.position = RectTransformUtility.WorldToScreenPoint(camera, board.GetTile(3,3).transform.position);
        var bombRoot = (RectTransform)bombs.transform;
        var bombHome = bombRoot.anchoredPosition;
        var icon = (RectTransform)Get(bombs,"dragIcon");
        var countLabel = (TMPro.TMP_Text)Get(bombs,"bombCountText");
        var countParent = countLabel.transform.parent;
        bombs.OnBeginDrag(e);
        bombs.OnDrag(e);
        Check(bombRoot.anchoredPosition == bombHome, "Dragging a bomb leaves its button stationary");
        Check(countLabel.transform.parent == countParent, "Bomb count badge stays on its button");
        Check(icon.parent != bombRoot, "Only the bomb icon moves to the drag layer");
        bombs.OnEndDrag(e);
        Check(bombs.RemainingBombCount == remaining, "Bomb on empty cells does not consume a charge");
        board.GetTile(3,3).Occupy(PieceType.L);
        bombs.OnBeginDrag(e);
        bombs.OnEndDrag(e);
        Check(bombs.RemainingBombCount == remaining - 1 && !board.GetTile(3,3).IsOccupied,
            "Bomb release consumes exactly one charge and clears its target");
        GameSession.StartNewGame();
        Check(GameSession.DragOwner == null && bombs.RemainingBombCount == remaining, "Restart resets bomb and pointer ownership");
        Check(icon.parent == bombRoot && icon.localScale == Vector3.one, "Restart restores the dragged bomb icon to its button");
    }

    private static void TestRestartAndAds()
    {
        var score = Find<ScoreManager>();
        var tray = Find<PieceTray>();
        for (int i = 0; i < 20; i++)
        {
            Find<GameOverPanel>().OnRetryClick();
            Check(score.Score == 0 && tray.GetPiece(0) != null && tray.GetPiece(1) != null && tray.GetPiece(2) != null,
                "In-game retry fully resets run " + i);
        }
        var sound = Find<SoundManager>();
        var clips = (AudioClip[])Get(sound,"clips");
        foreach(var clip in clips) Check(clip != null && clip.length > .05f, "Polished sound clip is assigned and playable");
        bool hadSound = PlayerPrefs.HasKey("SoundEnabled");
        bool beforeSound = (bool)Get(sound,"soundOn");
        sound.OnSoundButtonClicked();
        Check((bool)Get(sound,"soundOn") != beforeSound && PlayerPrefs.GetInt("SoundEnabled") == (beforeSound ? 0 : 1), "Sound toggle persists its setting");
        sound.OnSoundButtonClicked();
        if(!hadSound)PlayerPrefs.DeleteKey("SoundEnabled");
        Check(Find<SoundManager>().GetComponents<AudioSource>().Length <= 1, "No ambient music source remains");
        Check(GameObject.Find("MusicToggle") == null, "No music button remains in the HUD");
        var soundIcon = (GameIcon)Get(sound,"soundIcon");
        Check(soundIcon != null && soundIcon.Kind == (beforeSound ? GameIcon.Symbol.SoundOn : GameIcon.Symbol.SoundOff), "Sound state is reflected by its icon");
        var confirmation=Find<RestartConfirmation>();
        confirmation.Show();
        Check(confirmation.panel.activeSelf, "New-game button opens confirmation before clearing the board");
        confirmation.Hide();
        Check(!confirmation.panel.activeSelf && GameSession.CanInteract, "Cancelling new game preserves the current run");
        var ads = Find<InterstitialAds>();
        var fake = new FakeAds();
        ads.Client = fake;
        // Start may have requested a real ad before the test; reset component state for the fake.
        Set(ads, "<State>k__BackingField", InterstitialAds.AdState.Idle);
        Set(ads, "retryAt", 0f);
        ads.LoadAd(); ads.ShowAd();
        Check(fake.Loads == 0 && fake.Shows == 0, "Ads cannot load before initialization or show before ready");
        fake.Initialized = true;
        ads.LoadAd(); ads.LoadAd();
        Check(fake.Loads == 1, "Repeated preload requests only load once");
        string id = (string)Get(ads,"adUnitId");
        ads.OnUnityAdsAdLoaded("wrong");
        Check(ads.State == InterstitialAds.AdState.Loading, "Unrelated ad callbacks are ignored");
        ads.OnUnityAdsAdLoaded(id);
        ads.ShowAd(); ads.ShowAd();
        Check(fake.Shows == 1 && ads.IsShowing, "Ready ad is shown exactly once");
        ads.OnUnityAdsShowComplete(id, UnityAdsShowCompletionState.COMPLETED);
        Check(fake.Loads == 2 && ads.State == InterstitialAds.AdState.Loading, "Completed ad preloads its replacement");
        ads.OnUnityAdsFailedToLoad(id, UnityAdsLoadError.NO_FILL, "test no fill");
        ads.LoadAd();
        Check(fake.Loads == 2 && !ads.IsShowing, "No-fill uses backoff and leaves gameplay available");
        Set(ads,"retryAt", 0f);
        ads.LoadAd(); ads.OnUnityAdsAdLoaded(id); ads.ShowAd();
        ads.OnUnityAdsShowFailure(id, UnityAdsShowError.NOT_READY, "test failure");
        Check(!ads.IsShowing && ads.State == InterstitialAds.AdState.Idle, "Show failure releases showing state");
        ads.enabled = false;
    }
    private static void TestSubscriptions()
    {
        GameSession.StartNewGame();
        var score = Find<ScoreManager>();
        Object.DestroyImmediate(score);
        EventBus.Publish(new ComboEvent(1));
        var events = (Dictionary<Type, Delegate>)typeof(EventBus).GetField("Events", BindingFlags.Static|BindingFlags.NonPublic).GetValue(null);
        foreach (var entry in events)
            foreach (var callback in entry.Value.GetInvocationList())
                Check(!ReferenceEquals(callback.Target, score), "Destroyed ScoreManager has no event subscriptions");
    }
    private static object Get(object target, string name) => target.GetType().GetField(name, BindingFlags.Instance|BindingFlags.NonPublic).GetValue(target);
    private static void Set(object target, string name, object value) => target.GetType().GetField(name, BindingFlags.Instance|BindingFlags.NonPublic).SetValue(target,value);
    private static void Finish(int code)
    {
        EditorApplication.update -= Tick;
        Application.logMessageReceived -= OnLog;
        if (runtimeErrors > 0) code = 1;
        PlayerPrefs.DeleteKey("BlockBlast.Validation.HighScore");
        PlayerPrefs.Save();
        SessionState.SetBool(Key, false);
        string report = string.Join("\n", results) + "\nChecks: " + checks + "\nExit: " + code;
        System.IO.File.WriteAllText("/tmp/blockblast-validation-results.txt", report);
        Debug.Log(report);
        EditorApplication.Exit(code);
    }
    private sealed class FakeAds : IInterstitialAdClient
    {
        public bool Initialized;
        public int Loads, Shows;
        public bool IsInitialized => Initialized;
        public bool IsSupported => true;
        public void Load(string id, IUnityAdsLoadListener listener) => Loads++;
        public void Show(string id, IUnityAdsShowListener listener) => Shows++;
    }
}
