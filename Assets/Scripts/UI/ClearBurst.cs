using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// All bursts, shockwaves and light streaks reuse a fixed pool; no per-clear objects or tweens.
public class ClearBurst : MonoBehaviour
{
    private static ClearBurst instance;
    private enum Kind { Spark, Ring, Glow, Beam }
    private struct Particle
    {
        public Vector2 position, renderedSize;
        public float angle;
        public Color renderedColor;
        public Vector2 velocity, size;
        public float life, duration, spin, delay;
        public Color color;
        public Kind kind;
    }
    private readonly Particle[] particles = new Particle[320];
    private Texture2D atlas;
    private BurstGraphic graphic;
    private readonly UIVertex[] quad = new UIVertex[4];
    public int ParticleCapacity => particles.Length;
    public int RenderedQuadCount { get; private set; }
    private int cursor;
    public int ActiveCount { get; private set; }
    private void Awake()
    {
        instance = this;
        atlas = MakeAtlas();
        var go = new GameObject("Batched effects", typeof(RectTransform), typeof(Canvas), typeof(CanvasRenderer), typeof(BurstGraphic));
        var rect = (RectTransform)go.transform;
        rect.SetParent(transform, false);
        rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        graphic = go.GetComponent<BurstGraphic>();
        graphic.raycastTarget = false;
        graphic.Owner = this; graphic.Atlas = atlas;
        for (int i = 0; i < quad.Length; i++) quad[i] = UIVertex.simpleVert;
        EventBus.Subscribe<GameStartedEvent>(ResetParticles);
        EventBus.Subscribe<GameOverEvent>(FinishParticles);
    }
    private static Texture2D MakeAtlas()
    {
        const int side = 128;
        var texture = new Texture2D(side * 3, side, TextureFormat.RGBA32, false);
        texture.name = "Shared VFX atlas";
        texture.wrapMode = TextureWrapMode.Clamp;
        var pixels = new Color[side * side * 3];
        for (int y = 0; y < side; y++) for (int x = 0; x < side; x++)
        {
            var point = new Vector2((x + .5f) / side * 2 - 1, (y + .5f) / side * 2 - 1);
            float distance = point.magnitude;
            float roundBox = new Vector2(Mathf.Max(0, Mathf.Abs(point.x) - .65f), Mathf.Max(0, Mathf.Abs(point.y) - .65f)).magnitude;
            float spark = Mathf.Clamp01((.28f - roundBox) / .04f);
            float ring = Mathf.Clamp01(1 - Mathf.Abs(distance - .84f) / .065f);
            float glow = Mathf.Pow(Mathf.Clamp01(1 - distance), 2);
            pixels[y * side * 3 + x] = new Color(1, 1, 1, spark);
            pixels[y * side * 3 + side + x] = new Color(1, 1, 1, ring);
            pixels[y * side * 3 + side * 2 + x] = new Color(1, 1, 1, glow);
        }
        texture.SetPixels(pixels);
        texture.Apply(false, true);
        return texture;
    }
    private void OnDestroy()
    {
        EventBus.Unsubscribe<GameStartedEvent>(ResetParticles);
        EventBus.Unsubscribe<GameOverEvent>(FinishParticles);
        if (instance == this) instance = null;
        if (atlas != null) Destroy(atlas);
    }
    private void OnDisable() => ResetParticles(default);
    private void FinishParticles(GameOverEvent e) => ResetParticles(default);
    private void ResetParticles(GameStartedEvent e)
    {
        ActiveCount = cursor = RenderedQuadCount = 0;
        for (int i = 0; i < particles.Length; i++)
        {
            particles[i].life = 0;

        }
        if (graphic != null) graphic.SetVerticesDirty();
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
        if (p.life <= 0) ActiveCount++;
        p.position = transform.InverseTransformPoint(world);
        p.angle = angle;
        p.renderedSize = kind == Kind.Ring ? size * .15f : size;
        p.velocity = Vector2.zero;
        p.life = p.duration = duration;
        p.delay = delay; p.spin = 0; p.color = color; p.size = size; p.kind = kind;
        p.renderedColor = color;
        graphic.SetVerticesDirty();
        particles[index] = p;
        return index;
    }
    private void Update() => Advance(Time.deltaTime);
    private void Advance(float dt)
    {
        if (ActiveCount == 0) return;
        ActiveCount = 0;
        float drag = Mathf.Exp(-1.5f * dt);
        for (int i = 0; i < particles.Length; i++)
        {
            var p = particles[i];
            if (p.life <= 0) continue;
            float elapsed = dt;
            if (p.delay > 0)
            {
                elapsed = Mathf.Max(0, dt - p.delay);
                p.delay = Mathf.Max(0, p.delay - dt);
            }
            p.life = Mathf.Max(0, p.life - elapsed);
            if (p.life > 0) ActiveCount++;
            float t = 1 - p.life / p.duration;
            if (p.kind == Kind.Spark)
            {
                p.velocity *= drag;
                p.velocity.y -= 380 * elapsed;
                p.position += p.velocity * elapsed;
                p.angle += p.spin * elapsed;
                p.renderedSize = p.size * Mathf.Lerp(1, .25f, t);
            }
            else if (p.kind == Kind.Ring) p.renderedSize = p.size * Mathf.Lerp(.15f, 1, 1 - Mathf.Pow(1 - t, 3));
            else if (p.kind == Kind.Beam) p.renderedSize = new Vector2(p.size.x * Mathf.Lerp(.25f, 1, Mathf.Min(1, t * 6)), p.size.y * (1 - t));
            else p.renderedSize = p.size * Mathf.Lerp(.7f, 1.25f, t);
            var c = p.color; c.a *= Mathf.Pow(1 - t, 1.5f);
            p.renderedColor = c;
            particles[i] = p;
        }
        graphic.SetVerticesDirty();
    }
    public void PopulateMesh(VertexHelper vh)
    {
        RenderedQuadCount = 0;
        // Oldest first preserves alpha ordering even when the pool wraps.
        for (int n = 0; n < particles.Length; n++)
        {
            var p = particles[(cursor + n) % particles.Length];
            if (p.life <= 0 || p.delay > 0) continue;
            float radians = p.angle * Mathf.Deg2Rad;
            Vector2 right = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians)) * (p.renderedSize.x * .5f);
            Vector2 up = new Vector2(-Mathf.Sin(radians), Mathf.Cos(radians)) * (p.renderedSize.y * .5f);
            int slot = p.kind == Kind.Spark ? 0 : p.kind == Kind.Ring ? 1 : 2;
            float left = (slot * 128 + .5f) / 384f, rightUV = (slot * 128 + 127.5f) / 384f;
            SetVertex(0, p.position - right - up, left, .5f / 128, p.renderedColor);
            SetVertex(1, p.position - right + up, left, 127.5f / 128, p.renderedColor);
            SetVertex(2, p.position + right + up, rightUV, 127.5f / 128, p.renderedColor);
            SetVertex(3, p.position + right - up, rightUV, .5f / 128, p.renderedColor);
            vh.AddUIVertexQuad(quad);
            RenderedQuadCount++;
        }
    }
    private void SetVertex(int index, Vector2 position, float u, float v, Color color)
    {
        quad[index].position = position;
        quad[index].uv0 = new Vector2(u, v);
        quad[index].color = color;
    }
}
