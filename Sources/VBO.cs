using OpenTK.Graphics.OpenGL;

namespace SharpCraft
{
    public struct VBO : IDisposable
    {
        public readonly int ID;

        public VBO()
        {
            GL.GenBuffers(1, out ID);
        }

        public void Dispose()
        {
            GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
            GL.DeleteBuffer(ID);

            Console.WriteLine($"Удален VBO. ID: {ID}");
        }

        public void SetData(float[] data, BufferUsageHint usage)
        {
            if (data.Length == 0)
            {
                throw new ArgumentOutOfRangeException("Вы передали пустые данные");
            }

            GL.BindBuffer(BufferTarget.ArrayBuffer, ID);
            GL.BufferData(BufferTarget.ArrayBuffer, data.Length * sizeof(float), data, usage);
            GL.BindBuffer(BufferTarget.ArrayBuffer, 0);

            #if DEBUG
            var error = GL.GetError();

            if (error != ErrorCode.NoError)
            {
                Console.WriteLine($"Ошибка при создании VBO: {error}");
            }
            #endif
        }

        public void SetSubData(float[] data, int startInBytes, int sizeInBytes)
        {
            if (data.Length == 0)
            {
                throw new ArgumentOutOfRangeException("Вы передали пустые данные");
            }

            GL.BindBuffer(BufferTarget.ArrayBuffer, ID);
            GL.BufferSubData(BufferTarget.ArrayBuffer, startInBytes, sizeInBytes, data);
            GL.BindBuffer(BufferTarget.ArrayBuffer, 0);

            #if DEBUG
            var error = GL.GetError();

            if (error != ErrorCode.NoError)
            {
                Console.WriteLine($"Ошибка при создании VBO: {error}");
            }
            #endif
        }
    }
}
