using OpenTK.Graphics.OpenGL;

namespace SharpCraft
{
    public struct ChunkVAO : IDisposable
    {
        public const int VertexLocation = 0;
        public const int UVLocation = 1;
        public const int NormalLocation = 2;

        public const int VertexSize = 8 * sizeof(float);

        public readonly int ID;

        public ChunkVAO()
        {
            GL.GenVertexArrays(1, out ID);
        }

        public void Dispose()
        {
            GL.BindVertexArray(0);
            GL.DeleteVertexArray(ID);

            Console.WriteLine($"Удален VAO чанка. ID: {ID}");
        }

        public void SetData(VBO vbo, EBO ebo)
        {
            GL.BindVertexArray(ID);

            GL.EnableVertexAttribArray(VertexLocation);
            GL.EnableVertexAttribArray(UVLocation);
            GL.EnableVertexAttribArray(NormalLocation);

            GL.BindBuffer(BufferTarget.ArrayBuffer, vbo.ID);
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, ebo.ID);

            GL.VertexAttribPointer(VertexLocation, 3, VertexAttribPointerType.Float, false, VertexSize, 0);
            GL.VertexAttribPointer(UVLocation, 2, VertexAttribPointerType.Float, false, VertexSize, 3 * sizeof(float));
            GL.VertexAttribPointer(NormalLocation, 3, VertexAttribPointerType.Float, false, VertexSize, 5 * sizeof(float));

            GL.BindVertexArray(0);
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, 0);
            GL.BindBuffer(BufferTarget.ArrayBuffer, 0);

            GL.DisableVertexAttribArray(VertexLocation);
            GL.DisableVertexAttribArray(UVLocation);
            GL.DisableVertexAttribArray(NormalLocation);

            var error = GL.GetError();

            if (error != ErrorCode.NoError)
            {
                Console.WriteLine($"Ошибка при создании VAO: {error}");
            }
        }
    }
}
