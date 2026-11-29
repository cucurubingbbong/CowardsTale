
using UnityEngine;
using UnityEngine.UI;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class TitleParticles : MonoBehaviour
{
    [Header("기본 흰 불씨")]
    [SerializeField, Range(1, 100)]
    private int emberCount = 40;

    [Header("마우스 효과")]
    [SerializeField]
    private float mouseSensitivity = 3f;

    [SerializeField]
    private float burstInterval = 0.06f;

    private const int SparkPoolSize = 60;

    private Canvas canvas;
    private RectTransform layer;
    private Sprite glowSprite;

    private Particle[] embers;
    private Particle[] sparks;

    private int sparkCursor;
    private Vector2 previousMouse;
    private bool hasPreviousMouse;
    private float lastBurstTime;

    private class Particle
    {
        public RectTransform rect;
        public Image image;
        public Vector2 start;
        public Vector2 travel;
        public float age;
        public float lifetime;
        public float opacity;
        public float phase;
        public float flash;
    }

    private void Start()
    {
        canvas = GetComponent<Canvas>();

        if (canvas == null)
        {
            Debug.LogError(
                "TitleParticles는 Canvas에 추가해야 합니다."
            );
            enabled = false;
            return;
        }

        CreateLayer();
        glowSprite = CreateGlowSprite();

        embers = new Particle[emberCount];

        for (int i = 0; i < embers.Length; i++)
        {
            embers[i] = CreateParticle("White Ember");
            ResetEmber(embers[i], true);
        }

        sparks = new Particle[SparkPoolSize];

        for (int i = 0; i < sparks.Length; i++)
        {
            sparks[i] = CreateParticle("Mouse Spark");
            sparks[i].image.gameObject.SetActive(false);
        }
    }

    private void CreateLayer()
    {
        GameObject obj = new GameObject(
            "TitleVFX",
            typeof(RectTransform)
        );

        layer = obj.GetComponent<RectTransform>();
        layer.SetParent(transform, false);

        layer.anchorMin = Vector2.zero;
        layer.anchorMax = Vector2.one;
        layer.offsetMin = Vector2.zero;
        layer.offsetMax = Vector2.zero;

        Transform shade = transform.Find("DarkShade");

        if (shade != null)
        {
            layer.SetSiblingIndex(
                shade.GetSiblingIndex() + 1
            );
        }
    }

    private Sprite CreateGlowSprite()
    {
        int size = 32;

        Texture2D texture = new Texture2D(
            size, size, TextureFormat.RGBA32, false
        );

        texture.filterMode = FilterMode.Bilinear;
        texture.wrapMode = TextureWrapMode.Clamp;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x - 15.5f) / 15.5f;
                float dy = (y - 15.5f) / 15.5f;

                float distance = Mathf.Sqrt(
                    dx * dx + dy * dy
                );

                float alpha = Mathf.Pow(
                    Mathf.Clamp01(1f - distance), 2f
                );

                texture.SetPixel(
                    x, y,
                    new Color(1f, 1f, 1f, alpha)
                );
            }
        }

        texture.Apply();

        return Sprite.Create(
            texture,
            new Rect(0, 0, size, size),
            new Vector2(0.5f, 0.5f)
        );
    }

    private Particle CreateParticle(string name)
    {
        GameObject obj = new GameObject(
            name,
            typeof(RectTransform),
            typeof(Image)
        );

        RectTransform rect =
            obj.GetComponent<RectTransform>();

        rect.SetParent(layer, false);
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);

        Image image = obj.GetComponent<Image>();
        image.sprite = glowSprite;
        image.raycastTarget = false;

        return new Particle
        {
            rect = rect,
            image = image
        };
    }

    private void ResetEmber(Particle p, bool randomAge)
    {
        float w = layer.rect.width;
        float h = layer.rect.height;

        p.start = new Vector2(
            Random.Range(-w / 2f, w / 2f),
            Random.Range(-h / 2f, h / 2f)
        );

        p.travel = new Vector2(
            Random.Range(-90f, 90f),
            Random.Range(140f, 300f)
        );

        p.lifetime = Random.Range(5f, 11f);
        p.age = randomAge
            ? Random.Range(0f, p.lifetime)
            : 0f;

        p.opacity = Random.Range(0.45f, 0.75f);
        p.phase = Random.Range(0f, 6.28f);
        p.flash = 0f;

        float size = Random.Range(8f, 14f);
        p.rect.sizeDelta = new Vector2(
            size * 3f, size * 5f
        );
        p.image.gameObject.SetActive(true);
    }

    private void Update()
    {
        float dt = Time.unscaledDeltaTime;

        UpdateEmbers(dt);
        UpdateSparks(dt);
        UpdateMouse();
    }


    private void UpdateEmbers(float dt)
    {
        if (embers == null)
        {
            Debug.LogError("불씨 배열이 생성되지 않았습니다.");
            enabled = false;
            return;
        }

        foreach (Particle p in embers)
        {
            if (p == null)
            {
                Debug.LogError("불씨 객체가 생성되지 않았습니다.");
                enabled = false;
                return;
            }

            p.age += dt;

            p.flash = Mathf.Max(0f, p.flash - dt);

            if (p.age >= p.lifetime)
            {
                ResetEmber(p, false);
            }

            float t = p.age / p.lifetime;

            p.rect.anchoredPosition =
                p.start + p.travel * t;

            float fadeIn = Mathf.Clamp01(t / 0.15f);
            float fadeOut = Mathf.Clamp01(
                (1f - t) / 0.25f
            );

            float pulse = 0.8f + 0.2f *
                Mathf.Sin(Time.unscaledTime * 3f + p.phase);

            float alpha = p.opacity *
                fadeIn * fadeOut * pulse;

            if (p.flash > 0f)
            {
                alpha = Mathf.Max(alpha, 0.95f);
            }

            p.image.color = new Color(
    1f, 0.92f, 0.78f, alpha
);
        }
    }

    private void UpdateSparks(float dt)
    {
        foreach (Particle p in sparks)
        {
            if (!p.image.gameObject.activeSelf)
                continue;

            p.age += dt;

            float t = Mathf.Clamp01(
                p.age / p.lifetime
            );

            float eased = 1f -
                (1f - t) * (1f - t);

            p.rect.anchoredPosition =
                p.start + p.travel * eased;

            float alpha = (1f - t) * (1f - t);

            p.image.color = new Color(
    1f, 0.9f, 0.75f, alpha
);

            if (t >= 1f)
            {
                p.image.gameObject.SetActive(false);
            }
        }
    }

    private void UpdateMouse()
    {
        if (!TryGetMouse(out Vector2 mouse))
        {
            hasPreviousMouse = false;
            return;
        }

        if (mouse.x < 0 || mouse.y < 0 ||
            mouse.x > Screen.width ||
            mouse.y > Screen.height)
        {
            hasPreviousMouse = false;
            return;
        }

        if (!hasPreviousMouse)
        {
            previousMouse = mouse;
            hasPreviousMouse = true;
            return;
        }

        Vector2 delta = mouse - previousMouse;
        previousMouse = mouse;

        if (delta.magnitude < mouseSensitivity)
            return;

        if (Time.unscaledTime - lastBurstTime <
            burstInterval)
            return;

        lastBurstTime = Time.unscaledTime;

        Camera uiCamera =
            canvas.renderMode == RenderMode.ScreenSpaceOverlay
            ? null
            : canvas.worldCamera;

        RectTransformUtility
            .ScreenPointToLocalPointInRectangle(
                layer,
                mouse,
                uiCamera,
                out Vector2 localPosition
            );

        Vector2 scaledDelta =
            delta / Mathf.Max(1f, canvas.scaleFactor);

        for (int i = 0; i < 3; i++)
        {
            SpawnSpark(localPosition, scaledDelta);
        }

        // 주변 불씨가 순간적으로 빛남
        for (int i = 0; i < 3; i++)
        {
            int index = Random.Range(0, embers.Length);
            embers[index].flash = 0.2f;
        }
    }

    private void SpawnSpark(
        Vector2 position, Vector2 delta)
    {
        Particle p = sparks[sparkCursor];

        sparkCursor =
            (sparkCursor + 1) % sparks.Length;

        p.start = position;

        p.travel = new Vector2(
            delta.x * 5f + Random.Range(-55f, 55f),
            delta.y * 5f + Random.Range(35f, 115f)
        );

        p.lifetime = Random.Range(0.55f, 1f);
        p.age = 0f;

        float size = Random.Range(2f, 5f);

        p.rect.sizeDelta = new Vector2(
            size * 3f, size * 5f
        );

        p.rect.anchoredPosition = position;
        p.image.color = Color.white;
        p.image.gameObject.SetActive(true);
    }

    private bool TryGetMouse(out Vector2 position)
    {
        position = Vector2.zero;

#if ENABLE_INPUT_SYSTEM
        if (Mouse.current == null)
            return false;

        position = Mouse.current.position.ReadValue();
        return true;

#elif ENABLE_LEGACY_INPUT_MANAGER
        position = Input.mousePosition;
        return true;
#else
        return false;
#endif
    }

    private void OnDestroy()
    {
        if (glowSprite != null)
        {
            Destroy(glowSprite.texture);
            Destroy(glowSprite);
        }
    }
}
