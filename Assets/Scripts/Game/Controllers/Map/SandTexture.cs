using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Project.Game.Controllers.Map
{
    public static class SandTexture
    {
        public static Texture2D Build(Texture2D tile, Texture2D starfish, float artPixelsPerUnit,
            float starfishPerSquareUnit, Rect area, Vector2 patternOrigin, float pixelsPerUnit)
        {
            var scale = pixelsPerUnit / artPixelsPerUnit;
            var scaledTile = Scaled(tile, scale);
            var scaledStarfish = Scaled(starfish, scale);

            var width = Mathf.RoundToInt(area.width * pixelsPerUnit);
            var height = Mathf.RoundToInt(area.height * pixelsPerUnit);
            var pixels = new Color32[width * height];
            FillWithTile(pixels, width, height, scaledTile,
                Vector2Int.RoundToInt((area.min - patternOrigin) * pixelsPerUnit));

            var starfishPixels = scaledStarfish.GetPixels32();
            var starfishCount = Mathf.RoundToInt(area.width * area.height * starfishPerSquareUnit);
            for (var i = 0; i < starfishCount; i++)
                Stamp(pixels, width, height, starfishPixels, scaledStarfish.width, scaledStarfish.height,
                    Random.Range(0, width - scaledStarfish.width), Random.Range(0, height - scaledStarfish.height));

            if (scaledTile != tile) UnityEngine.Object.Destroy(scaledTile);
            if (scaledStarfish != starfish) UnityEngine.Object.Destroy(scaledStarfish);

            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
                { wrapMode = TextureWrapMode.Clamp, name = "Sand" };
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return texture;
        }

        // GPU blit, so pixels are filtered rather than skipped.
        private static Texture2D Scaled(Texture2D source, float scale)
        {
            if (Mathf.Approximately(scale, 1f)) return source;
            var width = Mathf.Max(1, Mathf.RoundToInt(source.width * scale));
            var height = Mathf.Max(1, Mathf.RoundToInt(source.height * scale));
            var target = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32);
            Graphics.Blit(source, target);
            var previous = RenderTexture.active;
            RenderTexture.active = target;
            var copy = new Texture2D(width, height, TextureFormat.RGBA32, false);
            copy.ReadPixels(new Rect(0, 0, width, height), 0, 0, false);
            copy.Apply(false);
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(target);
            return copy;
        }

        // Millions of pixels: copy whole runs, and past the first tile height copy whole rows.
        private static void FillWithTile(Color32[] pixels, int width, int height, Texture2D tile, Vector2Int offset)
        {
            var tilePixels = tile.GetPixels32();
            for (var y = 0; y < height; y++)
            {
                var row = y * width;
                if (y >= tile.height)
                {
                    Array.Copy(pixels, row - tile.height * width, pixels, row, width);
                    continue;
                }

                var tileRow = Mod(y + offset.y, tile.height) * tile.width;
                var tileX = Mod(offset.x, tile.width);
                for (var x = 0; x < width;)
                {
                    var run = Mathf.Min(tile.width - tileX, width - x);
                    Array.Copy(tilePixels, tileRow + tileX, pixels, row + x, run);
                    x += run;
                    tileX = 0;
                }
            }
        }

        private static void Stamp(Color32[] target, int targetWidth, int targetHeight, Color32[] source,
            int sourceWidth, int sourceHeight, int left, int bottom)
        {
            for (var y = 0; y < sourceHeight && bottom + y < targetHeight; y++)
            for (var x = 0; x < sourceWidth && left + x < targetWidth; x++)
            {
                var top = source[y * sourceWidth + x];
                if (top.a == 0) continue;
                var index = (bottom + y) * targetWidth + left + x;
                target[index] = Color32.Lerp(target[index], top, top.a / 255f);
            }
        }

        private static int Mod(int value, int divisor) => (value % divisor + divisor) % divisor;
    }
}
