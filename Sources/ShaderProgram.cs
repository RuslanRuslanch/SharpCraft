using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;

namespace SharpCraft
{
    public struct ShaderProgram : IDisposable
    {
        public readonly int ID;

        private readonly int VertexID;
        private readonly int FragmentID;

        public ShaderProgram(string vertexFile, string fragmentFile)
        {
            ID = GL.CreateProgram();

            VertexID = CreateShader(vertexFile, ShaderType.VertexShader);
            FragmentID = CreateShader(fragmentFile, ShaderType.FragmentShader);

            GL.AttachShader(ID, VertexID);
            GL.AttachShader(ID, FragmentID);

            GL.LinkProgram(ID);

            GL.GetProgram(ID, GetProgramParameterName.LinkStatus, out int error);
            GL.GetProgramInfoLog(ID, out var info);

            if (error != (int)All.True)
            {
                throw new Exception($"Шейдерная программа не слинкована. ID: {ID}, Логи: {info}");
            }
        }

        public void Dispose()
        {
            GL.UseProgram(0);
            GL.DeleteProgram(ID);
            GL.DeleteShader(VertexID);
            GL.DeleteShader(FragmentID);
        }

        private int CreateShader(string fileName, ShaderType type)
        {
            var id = GL.CreateShader(type);
            var source = File.ReadAllText(fileName);

            GL.ShaderSource(id, source);
            GL.CompileShader(id);

            GL.GetShader(id, ShaderParameter.CompileStatus, out int error);
            GL.GetShaderInfoLog(id, out var info);

            if (error != (int)All.True)
            {
                throw new Exception($"Шейдер не скомпилирован. ID: {id}, Логи: {info}");
            }

            return id;
        }

        public void LoadMatrix(string location, ref Matrix4 matrix)
        {
            var locationId = GL.GetUniformLocation(ID, location);

            GL.UniformMatrix4(locationId, false, ref matrix);
        }

        public void LoadInt(string location, int value)
        {
            var locationId = GL.GetUniformLocation(ID, location);

            GL.Uniform1(locationId, value);
        }

        public void Bind()
        {
            GL.UseProgram(ID);
        }

        public void Unbind()
        {
            GL.UseProgram(0);
        }
    }
}
