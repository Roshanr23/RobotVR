using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class MinimapController : MonoBehaviour
{
    [Header("Minimap Settings")]
    public RawImage minimapImage;
    public int mapSize = 256;
    public float scale = 20f;

    private Texture2D mapTexture;
    private Vector2 robotPos;
    private float robotAngle = 0f;
    private List<Vector2> trail = new List<Vector2>();

    private Color backgroundColor = new Color(0.1f, 0.1f, 0.1f, 0.9f);
    private Color trailColor = new Color(0.2f, 0.6f, 1f, 0.8f);
    private Color robotColor = Color.white;
    private Color gridColor = new Color(0.3f, 0.3f, 0.3f, 1f);

    void Start()
    {
        mapTexture = new Texture2D(mapSize, mapSize);
        minimapImage.texture = mapTexture;
        robotPos = new Vector2(mapSize / 2, mapSize / 2);
        trail.Add(robotPos);
        DrawMap();
    }

    public void UpdatePosition(string command)
    {
        float step = scale;
        float angleStep = 45f;

        switch (command)
        {
            case "FORWARD":
                robotPos += new Vector2(
                    Mathf.Sin(robotAngle * Mathf.Deg2Rad),
                    Mathf.Cos(robotAngle * Mathf.Deg2Rad)) * step;
                break;
            case "BACKWARD":
                robotPos -= new Vector2(
                    Mathf.Sin(robotAngle * Mathf.Deg2Rad),
                    Mathf.Cos(robotAngle * Mathf.Deg2Rad)) * step;
                break;
            case "LEFT":
                robotAngle -= angleStep;
                break;
            case "RIGHT":
                robotAngle += angleStep;
                break;
        }

        robotPos.x = Mathf.Clamp(robotPos.x, 5, mapSize - 5);
        robotPos.y = Mathf.Clamp(robotPos.y, 5, mapSize - 5);

        trail.Add(robotPos);
        DrawMap();
    }

    void DrawMap()
    {
        // Background
        Color[] pixels = new Color[mapSize * mapSize];
        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = backgroundColor;

        // Grid lines
        for (int x = 0; x < mapSize; x += 32)
            for (int y = 0; y < mapSize; y++)
                pixels[y * mapSize + x] = gridColor;
        for (int y = 0; y < mapSize; y += 32)
            for (int x = 0; x < mapSize; x++)
                pixels[y * mapSize + x] = gridColor;

        // Trail
        for (int i = 1; i < trail.Count; i++)
        {
            float alpha = (float)i / trail.Count;
            Color c = new Color(trailColor.r, trailColor.g, trailColor.b, alpha * 0.8f);
            DrawLine(pixels, trail[i - 1], trail[i], c);
        }

        // Robot dot
        DrawDot(pixels, robotPos, robotColor, 4);

        // Direction indicator
        Vector2 dir = new Vector2(
            Mathf.Sin(robotAngle * Mathf.Deg2Rad),
            Mathf.Cos(robotAngle * Mathf.Deg2Rad)) * 8;
        DrawLine(pixels, robotPos, robotPos + dir, Color.yellow);

        mapTexture.SetPixels(pixels);
        mapTexture.Apply();
    }

    void DrawDot(Color[] pixels, Vector2 pos, Color color, int radius)
    {
        for (int dx = -radius; dx <= radius; dx++)
            for (int dy = -radius; dy <= radius; dy++)
                if (dx * dx + dy * dy <= radius * radius)
                {
                    int px = (int)pos.x + dx;
                    int py = (int)pos.y + dy;
                    if (px >= 0 && px < mapSize && py >= 0 && py < mapSize)
                        pixels[py * mapSize + px] = color;
                }
    }

    void DrawLine(Color[] pixels, Vector2 from, Vector2 to, Color color)
    {
        int steps = (int)Vector2.Distance(from, to) * 2;
        for (int i = 0; i <= steps; i++)
        {
            Vector2 p = Vector2.Lerp(from, to, (float)i / steps);
            int px = (int)p.x;
            int py = (int)p.y;
            if (px >= 0 && px < mapSize && py >= 0 && py < mapSize)
                pixels[py * mapSize + px] = color;
        }
    }

    public void ResetMap()
    {
        trail.Clear();
        robotPos = new Vector2(mapSize / 2, mapSize / 2);
        robotAngle = 0f;
        trail.Add(robotPos);
        DrawMap();
    }
}