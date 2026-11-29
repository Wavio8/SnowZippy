using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

internal static partial class FrostlineInterface
{
    const string Art = FrostlineArt.Root + "/GameAssets/";
    static readonly Color Ink = FrostlineArt.C("102E48");
    static readonly Color Panel = FrostlineArt.C("214C68");
    static readonly Color Frost = FrostlineArt.C("CBE7F5");
    static readonly Color Gold = FrostlineArt.C("FFC875");
    static readonly Dictionary<string, Sprite> Sprites = new();
    static Font Heading => AssetDatabase.LoadAssetAtPath<Font>(FrostlineArt.Root + "/Art/Fonts/Rubik-Display.ttf");
    static Font Body => AssetDatabase.LoadAssetAtPath<Font>(FrostlineArt.Root + "/Art/Fonts/Rubik-Text.ttf") ?? Heading;

    internal static void Reflow(Canvas canvas)
    {
        canvas.pixelPerfect = true;
        var scaler = canvas.GetComponent<CanvasScaler>();
        if (scaler == null) scaler = canvas.gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = .5f;
    }

    internal static void StyleStock(GameObject root)
    {
        foreach (Text text in root.GetComponentsInChildren<Text>(true))
        {
            text.font = text.fontSize >= 40 ? Heading : Body;
            if (text.color.a > 0.01f)
                text.color = text.color.grayscale < .37f ? Ink : Color.white;
            text.lineSpacing = 1.03f;
        }

        foreach (Button button in root.GetComponentsInChildren<Button>(true))
        {
            if (button.GetComponentInChildren<Text>(true) == null) continue;
            if (button.image != null && button.image.transform == button.transform)
            {
                button.image.sprite = Rounded();
                button.image.type = Image.Type.Sliced;
                button.image.color = Panel;
                StyleColors(button);
            }

            foreach (Text label in button.GetComponentsInChildren<Text>(true))
                label.color = Color.white;
        }

        foreach (Image image in root.GetComponentsInChildren<Image>(true))
        {
            RestyleCurrency(image);
            if (image.name != "Background" && image.name != "Shadow" && image.name != "Divider")
                continue;
            if (image.name == "Divider")
            {
                image.sprite = null;
                image.color = new Color(.37f, .65f, .8f, .38f);
                continue;
            }
            image.sprite = Rounded();
            image.type = Image.Type.Sliced;
            image.color = image.name == "Shadow" ? new Color(.02f, .09f, .14f, .34f) : Ink;
        }
    }

    static void RestyleCurrency(Image image)
    {
        if (image.sprite == null) return;
        if (image.sprite.name == "FishboneIcone" || image.sprite.name == "Sun Shard")
            image.sprite = StorySprite("Coin");
        else if (image.sprite.name == "PremiumIcone" || image.sprite.name == "Aurora Shard")
            image.sprite = StorySprite("Crystal");
    }

    static void Remove(Transform parent, params string[] names)
    {
        foreach (string name in names)
        {
            var child = parent.Find(name);
            if (child != null) Object.DestroyImmediate(child.gameObject);
        }
    }

    static void ButtonLook(Button button, string text, Color fill, Color ink, Vector2 anchor, Vector2 offset, Vector2 size)
    {
        var rect = (RectTransform)button.transform;
        if (button.TryGetComponent(out LayoutElement layout))
            layout.ignoreLayout = true;
        Place(rect, anchor, offset, size);
        button.transition = Selectable.Transition.ColorTint;
        Image image = button.GetComponent<Image>();
        if (image == null) image = button.gameObject.AddComponent<Image>();
        image.enabled = true;
        image.sprite = Rounded();
        image.type = Image.Type.Sliced;
        image.pixelsPerUnitMultiplier = 1.9f;
        image.color = fill;
        button.targetGraphic = image;
        StyleColors(button);
        Text label = button.GetComponentInChildren<Text>(true);
        if (label == null)
            label = Label(rect, "Label", text, Heading, 22, ink, TextAnchor.MiddleCenter,
                new Vector2(.5f, .5f), Vector2.zero, size);
        foreach (Graphic child in button.GetComponentsInChildren<Graphic>(true))
            child.enabled = child == label || child == image;
        label.gameObject.SetActive(true);
        label.text = text;
        label.font = Heading;
        label.fontSize = size.y > 50 ? 27 : 20;
        label.color = ink;
        label.alignment = TextAnchor.MiddleCenter;
        label.resizeTextForBestFit = false;
        label.raycastTarget = false;
        foreach (BaseMeshEffect effect in label.GetComponents<BaseMeshEffect>())
            effect.enabled = false;
        Stretch(label.rectTransform);
    }

    static void StyleColors(Button button)
    {
        ColorBlock colors = ColorBlock.defaultColorBlock;
        colors.highlightedColor = new Color(.88f, .94f, 1f);
        colors.selectedColor = new Color(.91f, .97f, 1f);
        colors.pressedColor = new Color(.68f, .78f, .87f);
        colors.disabledColor = new Color(.62f, .69f, .75f, .7f);
        colors.colorMultiplier = 1f;
        button.colors = colors;
    }

    static Text Label(Transform parent, string name, string text, Font font, int size, Color color,
        TextAnchor align, Vector2 anchor, Vector2 position, Vector2 dimensions, float spacing = 1f)
    {
        var obj = new GameObject(name, typeof(RectTransform));
        obj.transform.SetParent(parent, false);
        var label = obj.AddComponent<Text>();
        label.font = font;
        label.text = text;
        label.fontSize = size;
        label.color = color;
        label.alignment = align;
        label.lineSpacing = spacing;
        label.raycastTarget = false;
        label.verticalOverflow = VerticalWrapMode.Overflow;
        Place(label.rectTransform, anchor, position, dimensions);
        return label;
    }

    static Image Block(Transform parent, string name, Color tint, Sprite sprite = null, bool round = true)
    {
        var obj = new GameObject(name, typeof(RectTransform));
        obj.transform.SetParent(parent, false);
        var image = obj.AddComponent<Image>();
        image.sprite = sprite != null ? sprite : round ? Rounded() : null;
        image.type = round ? Image.Type.Sliced : Image.Type.Simple;
        image.pixelsPerUnitMultiplier = 1.9f;
        image.color = tint;
        image.raycastTarget = false;
        return image;
    }

    static void AddShadow(Text label, float offset)
    {
        var shadow = label.GetComponent<Shadow>();
        if (shadow == null) shadow = label.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(.015f, .06f, .14f, .75f);
        shadow.effectDistance = new Vector2(offset, -offset);
    }

    internal static void Place(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size)
    {
        rect.anchorMin = rect.anchorMax = anchor;
        rect.pivot = new Vector2(.5f, .5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        rect.localScale = Vector3.one;
    }

    static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        rect.localScale = Vector3.one;
    }

    static Sprite Rounded() => Make("Rounded Panel", 64, new Vector4(24,24,24,24), (u, v) =>
    {
        var p = new Vector2(Mathf.Max(0, Mathf.Abs(u - .5f) - .279f), Mathf.Max(0, Mathf.Abs(v - .5f) - .279f));
        float alpha = Mathf.Clamp01((.216f - p.magnitude) * 64f + .5f);
        Color tint = Color.Lerp(new Color(.90f,.94f,.98f), Color.white, v);
        tint.a = alpha;
        return tint;
    });

    internal static Sprite Icon(string name, Color tint) => Make(name, 64, Vector4.zero, (u, v) =>
    {
        var p = new Vector2((u - .5f) * 2f, (v - .5f) * 2f);
        float mask;
        if (name == "Heart")
        {
            float xx = p.x * 1.25f;
            float yy = p.y * 1.25f - .11f;
            float t = xx * xx + yy * yy - .63f;
            mask = Mathf.Clamp01(.5f - (t*t*t - xx*xx*yy*yy*yy) * 29f);
        }
        else if (name.Contains("Suit"))
        {
            Vector2 dome = new Vector2(p.x, p.y + .035f);
            float border = Mathf.Max(0f, dome.magnitude - .77f);
            mask = Mathf.Clamp01(1f - border * 32f);
            if (dome.sqrMagnitude < .42f && p.y > -.33f && p.y < .37f)
                tint = Color.Lerp(Ink, FrostlineArt.C("407392"), Mathf.Clamp01(p.y + .43f));
        }
        else
        {
            float angle = Mathf.Atan2(p.y, p.x);
            float radius = p.magnitude;
            float arm = Mathf.Abs(Mathf.Sin(angle * 3)) * radius;
            mask = Mathf.Clamp01((.069f - arm) * 30 + .5f) * Mathf.Clamp01((.82f - radius) * 40 + .5f);
            if (radius < .15f) mask = 1f;
        }
        tint.a = mask;
        return tint;
    });

    internal static Texture2D ParticleTexture() => Make("Snow Mote", 32, Vector4.zero, (u,v) =>
    {
        float distance = new Vector2(u - .5f, v - .5f).magnitude;
        return new Color(1, 1, 1, 1 - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(.12f, .47f, distance)));
    }).texture;

    static Sprite Make(string name, int size, Vector4 border, System.Func<float,float,Color> getColor)
    {
        if (Sprites.TryGetValue(name, out Sprite sprite) && sprite != null)
            return sprite;
        string path = Art + name + ".png";
        sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sprite == null)
        {
            var bitmap = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                bitmap.SetPixel(x, y, getColor((x + .5f) / size, (y + .5f) / size));
            bitmap.Apply();
            File.WriteAllBytes(path, bitmap.EncodeToPNG());
            Object.DestroyImmediate(bitmap);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spriteBorder = border;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
            sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
        Sprites[name] = sprite;
        return sprite;
    }
}
