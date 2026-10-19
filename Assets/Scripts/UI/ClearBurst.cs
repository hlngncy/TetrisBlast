using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// All bursts, shockwaves and light streaks reuse a fixed pool; no per-clear objects or tweens.
public class ClearBurst : MonoBehaviour
{
    [SerializeField] private Sprite sprite;
    private static ClearBurst instance;
    private enum Kind { Spark, Ring, Glow, Beam }
    private struct Particle
    {
        public RectTransform rect;
        public Image image;
        public Vector2 velocity, size;
        public float life, duration, spin, delay;
        public Color color;
        public Kind kind;
    }
    private readonly Particle[] particles = new Particle[320];
    private Sprite ring, glow;
    private int cursor;
    public int ActiveCount { get; private set; }
    private void Awake()
    {
        instance = this;
        ring = MakeSprite(true);
        glow = MakeSprite(false);
        for (int i = 0; i < particles.Length; i++)
        {
            var go = new GameObject("Clear FX", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(transform, false);
            var image = go.GetComponent<Image>();
            image.raycastTarget = false;
            image.enabled = false;
            particles[i] = new Particle { rect = (RectTransform)go.transform, image = image };
        }
        EventBus.Subscribe<GameStartedEvent>(ResetParticles);
        EventBus.Subscribe<GameOverEvent>(FinishParticles);
    }
    private static Sprite MakeSprite(bool outline)
    {
        const int side = 128;
        var texture = new Texture2D(side, side, TextureFormat.RGBA32, false);
        texture.name = outline ? "Shockwave" : "Soft light";
        texture.wrapMode = TextureWrapMode.Clamp;
        var pixels = new Color[side * side];
        for (int y = 0; y < side; y++) for (int x = 0; x < side; x++)
        {
            float distance = new Vector2((x + .5f) / side * 2 - 1, (y + .5f) / side * 2 - 1).magnitude;
            float alpha = outline ? Mathf.Clamp01(1 - Mathf.Abs(distance - .84f) / .065f)
                : Mathf.Pow(Mathf.Clamp01(1 - distance), 2);
            pixels[y * side + x] = new Color(1, 1, 1, alpha);
        }
        texture.SetPixels(pixels);
        texture.Apply(false, true);
        return Sprite.Create(texture, new Rect(0, 0, side, side), Vector2.one * .5f, side);
    }
    private void OnDestroy()
    {
        EventBus.Unsubscribe<GameStartedEvent>(ResetParticles);
        EventBus.Unsubscribe<GameOverEvent>(FinishParticles);
        if (instance == this) instance = null;
        if (ring != null) { Destroy(ring.texture); Destroy(ring); }
        if (glow != null) { Destroy(glow.texture); Destroy(glow); }
    }
    private void OnDisable() => ResetParticles(default);
    private void FinishParticles(GameOverEvent e) => ResetParticles(default);
    private void ResetParticles(GameStartedEvent e)
    {
        ActiveCount = cursor = 0;
        for (int i = 0; i < particles.Length; i++)
        {
            particles[i].life = 0;
            if (particles[i].image != null) particles[i].image.enabled = false;
        }
    }
    public static void Emit(Vector3 position, Color color)
    {
        if (instance == null || !instance.isActiveAndEnabled) return;
        instance.transform.SetAsLastSibling();
        instance.Radial(position, color, 9, 140, 370);
        instance.Spawn(position, Color.Lerp(color, Color.white, .65f), Kind.Glow, new Vector2(150, 150), .28f);
    }
    public static void Bomb(Vector3 position)
    {
        if (instance == null || !instance.isActiveAndEnabled) return;
        var fx = instance;
        fx.transform.SetAsLastSibling();
        var gold = new Color(1, .68f, .22f);
        fx.Spawn(position, new Color(1, .9f, .65f), Kind.Glow, Vector2.one * 620, .42f);
        fx.Spawn(position, gold, Kind.Ring, Vector2.one * 700, .62f);
        fx.Spawn(position, new Color(.65f, .83f, 1), Kind.Ring, Vector2.one * 540, .55f, .08f);
        fx.Radial(position, gold, 48, 280, 720);
        fx.Radial(position, Color.white, 16, 130, 430);
    }
    public static void Lines(BoardView board, IReadOnlyList<Tile> tiles, int lineCount, int combo)
    {
        if (instance == null || !instance.isActiveAndEnabled) return;
        var fx = instance;
        fx.transform.SetAsLastSibling();
        float power = Mathf.Min(1.8f, 1 + .12f * (lineCount - 1) + .06f * combo);
        for (int y = 0; y < board.Height; y++)
        {
            int count = 0;
            for (int i = 0; i < tiles.Count; i++) if (tiles[i].Coordinates.y == y) count++;
            if (count == board.Width) fx.Beam(board.GetTile(0, y).transform.position, board.GetTile(board.Width - 1, y).transform.position, power);
        }
        for (int x = 0; x < board.Width; x++)
        {
            int count = 0;
            for (int i = 0; i < tiles.Count; i++) if (tiles[i].Coordinates.x == x) count++;
            if (count == board.Height) fx.Beam(board.GetTile(x, 0).transform.position, board.GetTile(x, board.Height - 1).transform.position, power);
        }
    }
    private void Beam(Vector3 from, Vector3 to, float power)
    {
        Vector2 delta = transform.InverseTransformPoint(to) - transform.InverseTransformPoint(from);
        var middle = (from + to) * .5f;
        float angle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;
        Spawn(middle, new Color(.3f, .65f, 1, .8f), Kind.Beam, new Vector2(delta.magnitude + 110, 100 * power), .42f, 0, angle);
        Spawn(middle, new Color(.9f, .96f, 1), Kind.Beam, new Vector2(delta.magnitude + 100, 25 * power), .3f, .025f, angle);
        Spawn(middle, new Color(.5f, .76f, 1, .85f), Kind.Ring, Vector2.one * (240 * power), .48f);
        Radial(from, new Color(.6f, .82f, 1), 10, 150, 380);
        Radial(to, new Color(.6f, .82f, 1), 10, 150, 380);
    }
    private void Radial(Vector3 position, Color color, int count, float minSpeed, float maxSpeed)
    {
        for (int i = 0; i < count; i++)
        {
            float angle = (i + Random.value) * Mathf.PI * 2 / count;
            int index = Spawn(position, i % 4 == 0 ? Color.white : color, Kind.Spark,
                new Vector2(Random.Range(7f, 14f), Random.Range(16f, 32f)), Random.Range(.4f, .75f));
            particles[index].velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * Random.Range(minSpeed, maxSpeed);
            particles[index].spin = Random.Range(-260, 260);
        }
    }
    private int Spawn(Vector3 world, Color color, Kind kind, Vector2 size, float duration, float delay = 0, float angle = 0)
    {
        int index = cursor++ % particles.Length;
        var p = particles[index];
        p.rect.localPosition = transform.InverseTransformPoint(world);
        p.rect.localRotation = Quaternion.Euler(0, 0, angle);
        p.rect.localScale = Vector3.one;
        p.rect.sizeDelta = kind == Kind.Ring ? size * .15f : size;
        p.velocity = Vector2.zero;
        p.life = p.duration = duration;
        p.delay = delay; p.spin = 0; p.color = color; p.size = size; p.kind = kind;
        p.image.sprite = kind == Kind.Ring ? ring : kind == Kind.Glow || kind == Kind.Beam ? glow : sprite;
        p.image.color = color; p.image.enabled = delay <= 0;
        p.rect.SetAsLastSibling();
        particles[index] = p;
        return index;
    }
    private void Update() => Advance(Time.deltaTime);
    private void Advance(float dt)
    {
        ActiveCount = 0;
        for (int i = 0; i < particles.Length; i++)
        {
            var p = particles[i];
            if (p.life <= 0) continue;
            ActiveCount++;
            if (p.delay > 0) { p.delay -= dt; particles[i] = p; continue; }
            p.life = Mathf.Max(0, p.life - dt);
            float t = 1 - p.life / p.duration;
            if (p.kind == Kind.Spark)
            {
                p.velocity *= Mathf.Exp(-1.5f * dt);
                p.velocity.y -= 380 * dt;
                p.rect.anchoredPosition += p.velocity * dt;
                p.rect.Rotate(0, 0, p.spin * dt);
                p.rect.sizeDelta = p.size * Mathf.Lerp(1, .25f, t);
            }
            else if (p.kind == Kind.Ring) p.rect.sizeDelta = p.size * Mathf.Lerp(.15f, 1, 1 - Mathf.Pow(1 - t, 3));
            else if (p.kind == Kind.Beam) p.rect.sizeDelta = new Vector2(p.size.x * Mathf.Lerp(.25f, 1, Mathf.Min(1, t * 6)), p.size.y * (1 - t));
            else p.rect.sizeDelta = p.size * Mathf.Lerp(.7f, 1.25f, t);
            var c = p.color; c.a *= Mathf.Pow(1 - t, 1.5f);
            p.image.color = c; p.image.enabled = p.life > 0;
            particles[i] = p;
        }
    }
}
