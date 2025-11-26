using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>
/// https://batgen.netlify.app/
/// </summary>

namespace MG_HexGameTBS.MapGeneratorEXPERIMENTAL
{
	public class MG_MapGenerator_Javascript
	{
        private static int randomSeed = 6;

        private void Start()
        {
            int width = 100;
            int height = 100;
            int seed = 6;
            float seaRatio = 0.5f;
            float flatness = 0.5f;
            float noiseSmoothness = 0.5f;
            float tectonicSmoothness = 0.5f;
            float noiseFactor = 0.5f;
            float crustFactor = 0.5f;
            float tectonicFactor = 0.5f;
            float averageTemperature = 0.5f;
            float biomeScrambling = 0.5f;
            float pangaea = 0.5f;
            int erosion = 100;
            bool riversShown = true;
            bool randomiseHumidity = true;
            bool generatePhoto = true;

            int[][] map = GenerateMap(width, height, seed, seaRatio, flatness, noiseSmoothness, tectonicSmoothness, noiseFactor, crustFactor, tectonicFactor, averageTemperature, biomeScrambling, pangaea, erosion, riversShown, randomiseHumidity, generatePhoto);

            // Пример использования сгенерированной карты
            foreach (var row in map)
            {
                foreach (var value in row)
                {
                    Debug.Log(value + " ");
                }
                Debug.Log("");
            }
        }

        private static float Random()
        {
            float x = Mathf.Sin(randomSeed) * 10000;
            randomSeed = (randomSeed + (int)Mathf.Epsilon) % 100000000;
            return x - Mathf.Floor(x);
        }

        private static float Spread(float range)
        {
            return range * (Random() - 0.5f);
        }

        private static int Coord2Ind(Vector2 coord, int width)
        {
            return Mathf.FloorToInt(coord.x) + Mathf.FloorToInt(coord.y * width);
        }

        private static Texture2D GradientNoise(int width, int height, int points = 5000, float radius = 100f, float alpha = 0.01f, bool gradientCircles = true)
        {
            Texture2D texture = new Texture2D(width, height);

            Color fillColor = gradientCircles ? new Color(1f, 1f, 1f, 0f) : new Color(1f, 1f, 1f, alpha);
            Color[] colors = new Color[width * height];
            for (int i = 0; i < colors.Length; i++)
            {
                colors[i] = fillColor;
            }
            texture.SetPixels(colors);

            for (int i = 0; i < points; i++)
            {
                float x = Random() * width;
                float y = Random() * height;
                float r = Mathf.Pow(Random(), 2) * radius;

                DrawCircle(texture, new Vector2(x, y), r, fillColor);
            }

            texture.Apply();
            return texture;
        }

        private static void DrawCircle(Texture2D texture, Vector2 center, float radius, Color color)
        {
            int x0 = Mathf.RoundToInt(center.x);
            int y0 = Mathf.RoundToInt(center.y);
            int r = Mathf.RoundToInt(radius);

            int x = r;
            int y = 0;
            int radiusError = 1 - x;

            while (x >= y)
            {
                DrawPixel(texture, x + x0, y + y0, color);
                DrawPixel(texture, y + x0, x + y0, color);
                DrawPixel(texture, -x + x0, y + y0, color);
                DrawPixel(texture, -y + x0, x + y0, color);
                DrawPixel(texture, -x + x0, -y + y0, color);
                DrawPixel(texture, -y + x0, -x + y0, color);
                DrawPixel(texture, x + x0, -y + y0, color);
                DrawPixel(texture, y + x0, -x + y0, color);
                y++;
                if (radiusError < 0)
                {
                    radiusError += 2 * y + 1;
                }
                else
                {
                    x--;
                    radiusError += 2 * (y - x + 1);
                }
            }
        }

        private static void DrawPixel(Texture2D texture, int x, int y, Color color)
        {
            if (x >= 0 && x < texture.width && y >= 0 && y < texture.height)
            {
                texture.SetPixel(x, y, color);
            }
        }

        private static float ApproximateQuantile(float[] values, float level = 0.5f, int picks = 1000)
        {
            float[] picked = new float[picks];
            for (int i = 0; i < picks; i++)
            {
                picked[i] = values[Mathf.FloorToInt(Random() * values.Length)];
            }
            Array.Sort(picked);
            return picked[Mathf.FloorToInt(level * picked.Length)];
        }

        private static float[] NormalizeValues(float[] values, int picks = 1000)
        {
            float[] picked = new float[picks];
            for (int i = 0; i < picks; i++)
            {
                picked[i] = values[Mathf.FloorToInt(Random() * values.Length)];
            }
            float max = 0;
            foreach (float v in picked)
            {
                if (v > max)
                    max = v;
            }
            return Array.ConvertAll(values, v => v / max);
        }

        private static int[][] GenerateMap(int width, int height, int seed, float seaRatio, float flatness, float noiseSmoothness, float tectonicSmoothness, float noiseFactor, float crustFactor, float tectonicFactor, float averageTemperature, float biomeScrambling, float pangaea, int erosion, bool riversShown, bool randomiseHumidity, bool generatePhoto)
        {
            randomSeed = seed;

            int mapSize = width * height;
            float mapDiagonal = Mathf.Sqrt(width * width + height * height);

            Debug.Log("noise");
            Texture2D noise = GradientNoise(width, height, 3000, mapDiagonal * 0.15f, 0.01f);

            Debug.Log("main");
            Texture2D crust = GradientNoise(width, height, 2000, mapDiagonal * 0.15f, 0.03f);

            Debug.Log("normalize");
            float[] elevation = NormalizeValues(new float[mapSize].Select(_ => Random()).ToArray());

            float tectonicMedian = ApproximateQuantile(Array.ConvertAll(elevation, x => (float)x), 0.5f);
            float[] tectonic = Array.ConvertAll(crust.GetPixels(), x => 0.2f / (Mathf.Abs(tectonicMedian - x.r) + 0.1f) - 0.95f);

            return new int[][] { };
        }
    }
}