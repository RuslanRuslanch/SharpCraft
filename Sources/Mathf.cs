using OpenTK.Mathematics;

namespace SharpCraft
{
    public static class Mathf
    {
        public static int GetIndex(int x, int y, int z)
        {
            return x + y * Chunk.Width + z * Chunk.Width * Chunk.Height;
        }

        public static int GetIndex(Vector3i position)
        {
            return GetIndex(position.X, position.Y, position.Z);
        }

        public static Vector3i GetPosition(int index)
        {
            int x = index % Chunk.Width;
            int y = (index / Chunk.Width) % Chunk.Height;
            int z = index / (Chunk.Width * Chunk.Height);

            return new Vector3i(x, y, z);
        }

        public static bool IsInChunkBorder(int x, int y, int z)
        {
            if (x >= 0 && x < Chunk.Width &&
                y >= 0 && y < Chunk.Height &&
                z >= 0 && z < Chunk.Width)
            {
                return true;
            }

            return false;
        }

        public static bool IsInChunkBorder(Vector3i position)
        {
            return IsInChunkBorder(position.X, position.Y, position.Z);
        }
    }
}
