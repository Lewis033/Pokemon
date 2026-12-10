using System.IO;
using UnityEditor;
using UnityEngine;

public static class TitleBackgroundGenerator
{
    const string OutputPath = "Assets/Game/UI/TitleBackground.png";

    const int Width = 1920;
    const int Height = 1080;

    const int Spacing = 160;      // distance entre deux balles
    const int Radius = 50;        // rayon d'une balle
    const int Outline = 5;        // épaisseur du contour
    const int BandHalf = 5;       // demi-épaisseur de la bande centrale
    const int ButtonOuter = 16;   // rayon de l'anneau du bouton
    const int ButtonInner = 10;   // rayon du bouton
    const float BallOpacity = 0.35f; // balles discrètes pour que le titre ressorte

    static readonly Color Background = Hex("898989"); // bleu nuit
    static readonly Color TopColor = Hex("DC143C"); // bleu ciel
    static readonly Color BottomColor = Hex("F2F2F2"); // blanc cassé
    static readonly Color LineColor = Hex("14193A"); // contour / bande

    [MenuItem("Tools/Générer le fond de l'écran titre")]
    static void Generate()
    {
        Color32[] pixels = new Color32[Width * Height];

        for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
                pixels[y * Width + x] = ShadePixel(x, y);

        Texture2D tex = new Texture2D(Width, Height, TextureFormat.RGBA32, false);
        tex.SetPixels32(pixels);
        tex.Apply();

        File.WriteAllBytes(OutputPath, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);

        // Import en Sprite pixel art net
        AssetDatabase.ImportAsset(OutputPath);
        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(OutputPath);
        importer.textureType = TextureImporterType.Sprite;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled = false;
        importer.SaveAndReimport();

        Selection.activeObject = AssetDatabase.LoadAssetAtPath<Sprite>(OutputPath);
        Debug.Log($"Fond généré : {OutputPath}");
    }

    static Color32 ShadePixel(int x, int y)
    {
        // Grille en quinconce : une ligne sur deux est décalée d'une demi-case
        int row = Mathf.FloorToInt((float)y / Spacing);
        float offsetX = (row % 2 == 0) ? 0f : Spacing / 2f;

        float cx = Mathf.Floor((x - offsetX) / Spacing) * Spacing + offsetX + Spacing / 2f;
        float cy = row * Spacing + Spacing / 2f;

        float dx = x + 0.5f - cx;
        float dy = y + 0.5f - cy;          // y monte vers le haut dans une texture Unity
        float d = Mathf.Sqrt(dx * dx + dy * dy);

        Color ball;
        if (d > Radius) return Background;               // hors de la balle
        else if (d > Radius - Outline) ball = LineColor; // contour
        else if (d < ButtonInner) ball = BottomColor;    // bouton
        else if (d < ButtonOuter) ball = LineColor;      // anneau du bouton
        else if (Mathf.Abs(dy) < BandHalf) ball = LineColor; // bande
        else ball = (dy > 0) ? TopColor : BottomColor;   // moitié haute / basse

        return Color.Lerp(Background, ball, BallOpacity);
    }

    static Color Hex(string hex)
    {
        ColorUtility.TryParseHtmlString("#" + hex, out Color c);
        return c;
    }
}