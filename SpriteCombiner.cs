namespace HelperExtensions
{
    using System.IO;
    using System.Linq;
    using System.Threading.Tasks;
    using UnityEngine;

    public static class SpriteCombiner
    {

        #region Public Methods

        /// <summary>
        ///  Combines the array of sprites into a single Sprite by merging their textures into a single Sprite.
        /// </summary>
        /// <param name="sprites">An array of Sprites to be combined.</param>
        /// <returns>A new Sprite created from the combination of <paramref name="sprites"/></returns>
        public static Sprite CombineSprites(Sprite[] sprites, bool forceColorToWhite = false)
        {
            if (sprites.Length == 0) return null;
            if (sprites.Length == 1 && !forceColorToWhite) return sprites[0];

            // Determine the common PPU for the final texture
            float finalPPU = 100; // Set a common PPU value for the final texture

            // Calculate the combined bounds in pixels based on the final PPU
            Rect combinedBounds = GetCombinedBounds(sprites, finalPPU);
            int width = Mathf.CeilToInt(combinedBounds.width);
            int height = Mathf.CeilToInt(combinedBounds.height);

            // Create a new Texture2D
            Texture2D combinedTexture = new Texture2D(width, height, TextureFormat.ARGB32, false);

            // Fill the texture with transparent color
            Color[] transparentPixels = new Color[width * height];
            for (int i = 0; i < transparentPixels.Length; i++)
            {
                transparentPixels[i] = Color.clear;
            }
            combinedTexture.SetPixels(transparentPixels);

            // Calculate offset for placing the sprites correctly in the final texture
            Vector2 textureOffset = new Vector2(
                width / 2f - combinedBounds.x - combinedBounds.width / 2f,
                height / 2f - combinedBounds.y - combinedBounds.height / 2f
            );


            // Draw each sprite onto the texture
            foreach (Sprite sprite in sprites)
            {
                // Apply texture offset to each sprite
                DrawSpriteOntoTextureOptimized(sprite, combinedTexture, textureOffset, finalPPU, forceColorToWhite);
            }

            combinedTexture.Apply();

            // Create a new sprite from the combined texture
            Sprite newSprite = Sprite.Create(combinedTexture, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f));

            return newSprite;
        }


        /// <summary>
        /// Draws a single sprite onto a given texture, applying an offset and adjusting for a specified PPU.
        /// </summary>
        /// <param name="sprite">The Sprite to be drawn.</param>
        /// <param name="texture">The final Texture2D onto which the sprite will be drawn.</param>
        /// <param name="offset">A Vector2 specifying the position offset for the sprite.</param>
        /// <param name="finalPPU">The desired Pixels Per Unit for the final texture.</param>
        /// <remarks>Remember, <see cref="Texture2D"/> is a reference type. So when passing the same texture reference on the calling method changes will be applied on the reference texture</remarks>
        private static void DrawSpriteOntoTexture(Sprite sprite, Texture2D texture, Vector2 offset, float finalPPU, bool forceColorToWhite)
        {
            Rect spriteRect = sprite.rect;
            Vector2 pivot = sprite.pivot;
            float spritePPU = sprite.pixelsPerUnit;

            // Calculate sprite size in pixels based on final PPU
            int spriteWidth = Mathf.RoundToInt(spriteRect.width / spritePPU * finalPPU);
            int spriteHeight = Mathf.RoundToInt(spriteRect.height / spritePPU * finalPPU);

            // Convert sprite rect coordinates to texture coordinates
            float spriteX = (spriteRect.x - pivot.x) / spritePPU * finalPPU;
            float spriteY = (spriteRect.y - pivot.y) / spritePPU * finalPPU;

            // Apply offset to position
            spriteX += offset.x;
            spriteY += offset.y;

            // Adjust position to center the sprite correctly (move to the left by half width)
            int x = Mathf.RoundToInt(spriteX - spriteWidth / (finalPPU / 2f));
            int y = Mathf.RoundToInt(spriteY - spriteHeight / (finalPPU / 2f));

            // Ensure we don't draw outside the texture boundaries
            x = Mathf.Clamp(x, 0, texture.width - spriteWidth);
            y = Mathf.Clamp(y, 0, texture.height - spriteHeight);

            // Read the sprite's pixels
            Texture2D spriteTexture = sprite.texture;
            Color32[] spritePixels = spriteTexture.GetPixels32();

            // Create a Color array for the sprite data
            Color32[] texturePixels = texture.GetPixels32();

            // Scale sprite pixels to fit the target area
            for (int i = 0; i < spriteWidth; i++)
            {
                for (int j = 0; j < spriteHeight; j++)
                {
                    // Calculate UV coordinates on the sprite texture
                    float u = (i / (float)spriteWidth) * spriteRect.width + spriteRect.x;
                    float v = (j / (float)spriteHeight) * spriteRect.height + spriteRect.y;

                    int srcX = Mathf.Clamp(Mathf.RoundToInt(u), 0, (int)spriteRect.width - 1);
                    int srcY = Mathf.Clamp(Mathf.RoundToInt(v), 0, (int)spriteRect.height - 1);

                    // Get the color from the sprite texture
                    Color32 color = spritePixels[srcY * (int)spriteRect.width + srcX];

                    // Calculate the destination index in the combined texture
                    int dstIndex = (y + j) * texture.width + (x + i);

                    // Only set non-transparent pixels
                    if (color.a > 0)
                    {
                        if (forceColorToWhite)
                        {
                            color = Color.white;
                        }
                        texturePixels[dstIndex] = color;
                    }
                }
            }

            // Set the pixels back to the texture
            texture.SetPixels32(texturePixels);
            texture.Apply(); // Make sure to apply changes to the texture
        }

        private static void DrawSpriteOntoTextureOptimized(Sprite sprite, Texture2D texture, Vector2 offset, float finalPPU, bool forceColorToWhite)
        {
            Rect spriteRect = sprite.rect;
            Vector2 pivot = sprite.pivot;
            float spritePPU = sprite.pixelsPerUnit;

            // Calculate sprite size in pixels based on final PPU
            int spriteWidth = Mathf.RoundToInt(spriteRect.width / spritePPU * finalPPU);
            int spriteHeight = Mathf.RoundToInt(spriteRect.height / spritePPU * finalPPU);

            // Convert sprite rect coordinates to texture coordinates
            float spriteX = (spriteRect.x - pivot.x) / spritePPU * finalPPU + offset.x;
            float spriteY = (spriteRect.y - pivot.y) / spritePPU * finalPPU + offset.y;

            // Adjust position to center the sprite correctly
            int x = Mathf.RoundToInt(spriteX - spriteWidth / (finalPPU / 2f));
            int y = Mathf.RoundToInt(spriteY - spriteHeight / (finalPPU / 2f));

            // Ensure we don't draw outside the texture boundaries
            x = Mathf.Clamp(x, 0, texture.width - spriteWidth);
            y = Mathf.Clamp(y, 0, texture.height - spriteHeight);

            // Read sprite pixels ONCE
            Texture2D spriteTexture = sprite.texture;
            Color32[] spritePixels = spriteTexture.GetPixels32();
            int spriteTexWidth = spriteTexture.width;

            // Read texture pixels ONCE
            Color32[] texturePixels = texture.GetPixels32();
            int textureWidth = texture.width;

            // Scale and draw the sprite pixels onto the texture
            for (int j = 0; j < spriteHeight; j++)
            {
                // Precompute values that stay the same for the row
                float v = (j / (float)spriteHeight) * spriteRect.height + spriteRect.y;
                int srcY = Mathf.Clamp(Mathf.FloorToInt(v), 0, (int)spriteRect.height - 1);

                for (int i = 0; i < spriteWidth; i++)
                {
                    float u = (i / (float)spriteWidth) * spriteRect.width + spriteRect.x;
                    int srcX = Mathf.Clamp(Mathf.FloorToInt(u), 0, (int)spriteRect.width - 1);

                    // Get the color from the sprite texture
                    int srcIndex = srcY * spriteTexWidth + srcX;
                    Color32 color = spritePixels[srcIndex];

                    // Skip transparent pixels
                    if (color.a == 0) continue;

                    // Optionally force the color to white
                    if (forceColorToWhite)
                    {
                        color = new Color32(255, 255, 255, color.a);
                    }

                    // Calculate destination index
                    int dstIndex = (y + j) * textureWidth + (x + i);

                    // Blend or overwrite the pixel in the destination texture
                    texturePixels[dstIndex] = color;
                }
            }

            // Apply the updated pixels to the texture
            texture.SetPixels32(texturePixels);
            texture.Apply();
        }



        #endregion


        #region Private & Protected Methods


        /// <summary>
        /// Calculates the bounding rectangle that encloses all provided <paramref name="sprites"/>, adjusted for the specified Pixels Per Unit <paramref name="finalPPU"/>.
        /// </summary>
        /// <param name="sprites"> An array of Sprites.</param>
        /// <param name="finalPPU">The desired Pixels Per Unit for the final sprite</param>
        /// <returns>A Rect representing the combined bounds of all <paramref name="sprites"/> in pixel space.</returns>
        private static Rect GetCombinedBounds(Sprite[] sprites, float finalPPU)
        {
            float minX = float.MaxValue;
            float minY = float.MaxValue;
            float maxX = float.MinValue;
            float maxY = float.MinValue;

            foreach (Sprite sprite in sprites)
            {
                Rect spriteRect = sprite.rect;
                Vector2 pivot = sprite.pivot;
                float ppu = sprite.pixelsPerUnit;

                // Convert the sprite rect to world space
                float worldMinX = (spriteRect.x - pivot.x) / ppu;
                float worldMinY = (spriteRect.y - pivot.y) / ppu;
                float worldMaxX = worldMinX + spriteRect.width / ppu;
                float worldMaxY = worldMinY + spriteRect.height / ppu;

                minX = Mathf.Min(minX, worldMinX);
                minY = Mathf.Min(minY, worldMinY);
                maxX = Mathf.Max(maxX, worldMaxX);
                maxY = Mathf.Max(maxY, worldMaxY);
            }

            // Convert world space bounds to pixel space using final PPU
            return new Rect(
                minX * finalPPU,
                minY * finalPPU,
                (maxX - minX) * finalPPU,
                (maxY - minY) * finalPPU
            );
        }

        #endregion

    }

}
