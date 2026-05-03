using OpenTK.Graphics.OpenGL;

namespace SharpCraft
{
    public struct EBO : IDisposable
    {
        public readonly int ID;

        public EBO()
        {
            GL.GenBuffers(1, out ID);
        }

        public void Dispose()
        {
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, 0);
            GL.DeleteBuffer(ID);

            Console.WriteLine($"Удален EBO. ID: {ID}");
        }

        public void SetData(uint[] data, BufferUsageHint usage)
        {
            if (data.Length == 0)
            {
                throw new ArgumentOutOfRangeException("Вы передали пустые данные");
            }

            GL.BindBuffer(BufferTarget.ElementArrayBuffer, ID);
            GL.BufferData(BufferTarget.ElementArrayBuffer, data.Length * sizeof(uint), data, usage);
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, 0);
            
            #if DEBUG
            var error = GL.GetError();

            if (error != ErrorCode.NoError)
            {
                Console.WriteLine($"Ошибка при создании EBO: {error}");
            }
            #endif
        }

        public void SetSubData(uint[] data, int startInBytes, int sizeInBytes)
        {
            if (data.Length == 0)
            {
                throw new ArgumentOutOfRangeException("Вы передали пустые данные");
            }

            GL.BindBuffer(BufferTarget.ElementArrayBuffer, ID);
            GL.BufferSubData(BufferTarget.ElementArrayBuffer, startInBytes, sizeInBytes, data);
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, 0);

            #if DEBUG
            var error = GL.GetError();

            if (error != ErrorCode.NoError)
            {
                Console.WriteLine($"Ошибка при создании EBO: {error}");
            }
            #endif      
        }
    }
}
