using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace SharpCraft
{
    public class Program
    {
        private static void Main(string[] args)
        {
            var gameSettings = new GameWindowSettings();
            var nativeSettings = new NativeWindowSettings();

            nativeSettings.Profile = ContextProfile.Core;
            nativeSettings.APIVersion = new Version(3, 3);

            using (var window = new Window(gameSettings, nativeSettings))
            {
                window.Run();
            }
        }
    }

    public class Window : GameWindow
    {
        public readonly Engine Engine;

        public Window(GameWindowSettings gameWindowSettings, NativeWindowSettings nativeWindowSettings) : base(gameWindowSettings, nativeWindowSettings)
        {
            Engine = new Engine(this);
        }

        protected override void OnLoad()
        {
            CursorState = CursorState.Grabbed;

            Engine.Load();
        }

        protected override void OnUnload()
        {
            Engine.Unload();
        }

        protected override void OnRenderFrame(FrameEventArgs args)
        {
            GL.Enable(EnableCap.Texture2D);
            GL.Enable(EnableCap.CullFace);
            GL.Enable(EnableCap.DepthTest);

            GL.ClearColor(Color4.SkyBlue);
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            Engine.Render();

            GL.Disable(EnableCap.Texture2D);
            GL.Disable(EnableCap.CullFace);
            GL.Disable(EnableCap.DepthTest);

            SwapBuffers();
        }

        protected override void OnUpdateFrame(FrameEventArgs args)
        {
            Engine.Update((float)args.Time);
            Engine.Tick((float)args.Time);
        }

        protected override void OnResize(ResizeEventArgs e)
        {
            GL.Viewport(0, 0, e.Width, e.Height);
        }
    }

    public class ResourceManager
    {
        public readonly Texture BlockAtlasTexture;
        public readonly ShaderProgram ChunkShader;

        public ResourceManager()
        {
            BlockAtlasTexture = new Texture(@"Resources/blockAtlas.jpg");
            ChunkShader = new ShaderProgram(@"Resources/chunkShader.vert", @"Resources/chunkShader.frag");
        }
    }

    public class Input
    {
        public readonly KeyboardState Keyboard;
        public readonly MouseState Mouse;

        public Input(Window window)
        {
            Keyboard = window.KeyboardState;
            Mouse = window.MouseState;
        }
    }

    public class Engine
    {
        public const int TPS = 20;
        public const float TickDelta = 1f / TPS;

        public readonly World World;

        public readonly Window Window;
        public readonly Input Input;
        public readonly ResourceManager Resources;

        private float _tickTimer;

        public Engine(Window window)
        {
            World = new World(this);
            Input = new Input(window);
            Resources = new ResourceManager();
            Window = window;
        }

        public void Load()
        {
            World.Load();
        }

        public void Unload()
        {
            
        }

        public void Update(float deltaTime)
        {
            World.Update(deltaTime);
        }

        public void Tick(float deltaTime)
        {
            _tickTimer += deltaTime;

            while (_tickTimer >= TickDelta)
            {
                World.Tick();

                _tickTimer -= TickDelta;
            }
        }

        public void Render()
        {
            World.Render();
        }
    }

    public class World
    {
        public readonly List<PlayerEntity> AllPlayers = new List<PlayerEntity>();

        public readonly ChunkSystem ChunkSystem;
        public readonly Engine Engine;

        public World(Engine engine)
        {
            Engine = engine;
            ChunkSystem = new ChunkSystem(this);
        }

        public PlayerEntity NewPlayerEntity(Vector3 position)
        {
            var entity = new PlayerEntity(this);

            entity.OnSpawn();

            AllPlayers.Add(entity);

            return entity;
        }

        public void Load()
        {
            NewPlayerEntity(Vector3.UnitZ);
        }

        public void Update(float deltaTime)
        {
            for (int i = 0; i < AllPlayers.Count; i++)
            {
                AllPlayers[i].OnUpdate(deltaTime);
            }

            ChunkSystem.Update();
        }

        public void Tick()
        {
            for (int i = 0; i < AllPlayers.Count; i++)
            {
                AllPlayers[i].OnTick();
            }

            ChunkSystem.Tick();
        }

        public void Render()
        {
            for (int i = 0; i < AllPlayers.Count; i++)
            {
                AllPlayers[i].OnRender();
            }


            ChunkSystem.Render();
        }
    }

    public class Entity
    {
        public readonly World World;
        public readonly Transform Transform;

        public Vector3 Position => Transform.Position;
        public Vector3 Rotation => Transform.Rotation;
        public Vector3 Scale => Transform.Scale;

        public Entity(World world)
        {
            Transform = new Transform();
            World = world;
        }

        public virtual void OnUpdate(float deltaTime) { }
        public virtual void OnTick() { }
        public virtual void OnRender() { }

        public virtual void OnSpawn() { }
        public virtual void OnDespawn() { }
    }

    public class PlayerEntity : Entity
    {
        public Vector2i ChunkPosition => new Vector2i((int)Position.X, (int)Position.Z) / Chunk.Width;

        public readonly PlayerEntityMovement Movement;
        public readonly Camera Camera;

        public PlayerEntity(World world) : base(world)
        {
            Camera = new Camera(Transform);
            Movement = new PlayerEntityMovement(this);
        }

        public override void OnUpdate(float deltaTime)
        {
            Camera.Update();
            Movement.Update(deltaTime);
        }
    }

    public class PlayerEntityMovement
    {
        public readonly PlayerEntity Entity;

        private Input Input => Entity.World.Engine.Input;

        public PlayerEntityMovement(PlayerEntity entity)
        {
            Entity = entity;
        }

        public void Update(float deltaTime)
        {
            Rotate(deltaTime);
            Move(deltaTime);
        }

        private void Rotate(float deltaTime)
        {
            var mouseDelta = Input.Mouse.Delta;

            mouseDelta *= 20f * deltaTime;

            var rotation = Entity.Rotation;

            rotation.X -= mouseDelta.Y;
            rotation.Y += mouseDelta.X;

            rotation.X = Math.Clamp(rotation.X, -89.9f, 89.9f);

            Entity.Transform.SetRotation(rotation);
        }

        private void Move(float deltaTime)
        {
            var velocity = Vector3.Zero;

            if (Input.Keyboard.IsKeyDown(Keys.W))
            {
                velocity += Entity.Transform.Forward;
            }
            if (Input.Keyboard.IsKeyDown(Keys.S))
            {
                velocity += -Entity.Transform.Forward;
            }

            if (Input.Keyboard.IsKeyDown(Keys.D))
            {
                velocity += Entity.Transform.Right;
            }
            if (Input.Keyboard.IsKeyDown(Keys.A))
            {
                velocity += -Entity.Transform.Right;
            }

            if (Input.Keyboard.IsKeyDown(Keys.Space))
            {
                velocity += Entity.Transform.Up;
            }
            if (Input.Keyboard.IsKeyDown(Keys.LeftShift))
            {
                velocity += -Entity.Transform.Up;
            }

            velocity *= 5f * deltaTime;

            Entity.Transform.MovePosition(velocity);
        }
    }

    public class Camera
    {
        public const float ZNear = 0.01f;
        public const float ZFar = 1000.0f;

        public readonly Transform Transform;

        public Matrix4 ViewMatrix;
        public Matrix4 ProjectionMatrix;
        public Matrix4 ViewProjectionMatrix;

        public int FOV = 60;

        public Camera(Transform transform)
        {
            Transform = transform;
        }

        public void Update()
        {
            ProjectionMatrix = Matrix4.CreatePerspectiveFieldOfView(FOV * MathHelper.DegToRad, 16 / 9f, ZNear, ZFar);
            ViewMatrix = Matrix4.LookAt(Transform.Position, Transform.Position + Transform.Forward, Transform.Up);
            ViewProjectionMatrix = ViewMatrix * ProjectionMatrix; 
        }
    }

    public class Chunk
    {
        public const int Width = 16;
        public const int Height = 256;
        public const int Volume = Width * Height * Width;

        public readonly Transform Transform;
        public readonly ChunkData Data;
        public readonly World World;

        public Chunk(ChunkData data, World world)
        {
            Data = data;
            World = world;
            Transform = new Transform();

            Transform.SetPosition(new Vector3(data.LocalPosition.X, 0, data.LocalPosition.Y) * Width);
        }

        public void Render()
        {
            var texture = World.Engine.Resources.BlockAtlasTexture;
            var shader = World.Engine.Resources.ChunkShader;
            var camera = World.AllPlayers[0].Camera;

            shader.Bind();
            texture.Bind(TextureUnit.Texture0);

            shader.LoadMatrix("u_model", ref Transform.ModelMatrix);
            shader.LoadMatrix("u_view_projection", ref camera.ViewProjectionMatrix);
            shader.LoadInt("u_texture_unit", 0);

            GL.BindVertexArray(Data.Mesh.VAO.ID);
            GL.DrawElements(PrimitiveType.Triangles, Data.Mesh.Indices.Length, DrawElementsType.UnsignedInt, IntPtr.Zero);
            GL.BindVertexArray(0);

            shader.Unbind();
            texture.Unbind();
        }
    }

    public class ChunkData
    {
        public Vector2i LocalPosition;
        public ChunkMesh Mesh;
        public BlockData[] Blocks;
    }

    public struct BlockData
    {
        public MaterialType ID;
        public byte Meta;
    }

    public enum MaterialType
    {
        Air,
        GrassBlock
    }

    public class ChunkSystem
    {
        public const int ViewRadius = 16;

        public readonly Dictionary<Vector2i, Chunk> AllChunks = new Dictionary<Vector2i, Chunk>();
        public readonly Dictionary<Vector2i, ChunkData> AllChunkDatas = new Dictionary<Vector2i, ChunkData>();

        public readonly ChunkBuilder Builder;
        public readonly World World;

        public ChunkSystem(World world)
        {
            World = world;
            Builder = new ChunkBuilder();
        }

        public void Update()
        {
            for (int i = 0; i < World.AllPlayers.Count; i++)
            {
                var player = World.AllPlayers[i];
                var center = player.ChunkPosition;

                LoadChunksAround(center);
            }
        }

        public void Render()
        {
            foreach (var chunk in AllChunks.Values)
            {
                chunk.Render();
            }
        }

        public void Tick()
        {

        }

        private void LoadChunksAround(Vector2i center)
        {
            for (int x = center.X - ViewRadius; x < center.X + ViewRadius; x++)
            {
                for (int y = center.Y - ViewRadius; y < center.Y + ViewRadius; y++)
                {
                    var position = new Vector2i(x, y);

                    if (AllChunks.ContainsKey(position))
                    {
                        continue;
                    }

                    if (AllChunkDatas.ContainsKey(position))
                    {
                        SpawnChunk(position);
                    }
                    else
                    {
                        LoadChunk(position);
                        SpawnChunk(position);
                    }
                }
            }

        }

        private void SpawnChunk(Vector2i position)
        {
            var data = AllChunkDatas[position];
            var chunk = new Chunk(data, World);

            AllChunks.Add(position, chunk);
        }

        private void LoadChunk(Vector2i position)
        {
            var data = new ChunkData();

            data.LocalPosition = position;
            data.Blocks = Builder.GetBlocks(position);
            data.Mesh = Builder.GetMesh(position, data.Blocks);

            AllChunkDatas.Add(position, data);
        }
    }

    public class ChunkBuilder
    {
        private List<Vector3> _vertices = new List<Vector3>();
        private List<Vector2> _uvs = new List<Vector2>();
        private List<Vector3> _normals = new List<Vector3>();
        private List<uint> _indices = new List<uint>();

        public BlockData[] GetBlocks(Vector2i position)
        {
            var blocks = new BlockData[Chunk.Volume];

            for (int i = 0; i < Chunk.Volume; i++)
            {
                var blockPosition = Mathf.GetPosition(i);

                if (blockPosition.Y > 30)
                {
                    continue;
                }

                var block = new BlockData()
                {
                    ID = MaterialType.GrassBlock
                };

                blocks[i] = block;
            }

            return blocks;
        }

        public ChunkMesh GetMesh(Vector2i position, BlockData[] blocks)
        {
            _vertices.Clear();
            _uvs.Clear();
            _normals.Clear();
            _indices.Clear();

            var mesh = new ChunkMesh();

            for (int i = 0; i < Chunk.Volume; i++)
            {
                if (blocks[i].ID == 0)
                {
                    continue;
                }

                GenerateBlock(i, blocks);
            }

            Console.WriteLine(_vertices.Count);

            mesh.Vertices = _vertices.ToArray();
            mesh.UVs = _uvs.ToArray();
            mesh.Normals = _normals.ToArray();
            mesh.Indices = _indices.ToArray();

            mesh.UpdateBuffers();

            return mesh;
        }

        private void GenerateBlock(int index, BlockData[] blocks)
        {
            var position = Mathf.GetPosition(index);

            // Up (Y+)
            if (!IsSolid(position + Vector3i.UnitY, blocks))
                GenerateFace(FaceDirection.Up, position);

            // Down (Y-)
            if (!IsSolid(position - Vector3i.UnitY, blocks))
                GenerateFace(FaceDirection.Down, position);

            // Right / East (X+)
            if (!IsSolid(position + Vector3i.UnitX, blocks))
                GenerateFace(FaceDirection.Right, position);

            // Left / West (X-)
            if (!IsSolid(position - Vector3i.UnitX, blocks))
                GenerateFace(FaceDirection.Left, position);

            // Forward / South (Z+)
            if (!IsSolid(position + Vector3i.UnitZ, blocks))
                GenerateFace(FaceDirection.Front, position);

            // Back / North (Z-)
            if (!IsSolid(position - Vector3i.UnitZ, blocks))
                GenerateFace(FaceDirection.Back, position);
        }

        private bool IsSolid(Vector3i position, BlockData[] blocks)
        {
            if (position.X >= 0 && position.X < Chunk.Width &&
                position.Y >= 0 && position.Y < Chunk.Height &&
                position.Z >= 0 && position.Z < Chunk.Width)
            {
                var index = Mathf.GetIndex(position);

                return blocks[index].ID != MaterialType.Air;
            }

            return false;
        }

        private void GenerateFace(FaceDirection direction, Vector3i position)
        {
            // Преобразуем целочисленные координаты блока в мировые/локальные координаты вершин
            float x = position.X;
            float y = position.Y;
            float z = position.Z;

            Vector3[] vertices = null;
            Vector2[] uvs = null;
            var normal = Vector3.Zero;

            // Up (+Y)
            if (direction == FaceDirection.Up)
            {
                vertices = new Vector3[]
                {
                    new Vector3(x,     y + 1, z + 1),
                    new Vector3(x + 1, y + 1, z + 1),
                    new Vector3(x + 1, y + 1, z),
                    new Vector3(x,     y + 1, z)
                };
                uvs = new Vector2[]
                {
                    new Vector2(0, 1),
                    new Vector2(1, 1),
                    new Vector2(1, 0),
                    new Vector2(0, 0)
                };
                normal = Vector3.UnitY;
            }
            // Down (-Y)
            else if (direction == FaceDirection.Down)
            {
                vertices = new Vector3[]
                {
                    new Vector3(x,     y, z),
                    new Vector3(x + 1, y, z),
                    new Vector3(x + 1, y, z + 1),
                    new Vector3(x,     y, z + 1)
                };
                uvs = new Vector2[]
                {
                    new Vector2(0, 0),
                    new Vector2(1, 0),
                    new Vector2(1, 1),
                    new Vector2(0, 1)
                };
                normal = -Vector3.UnitY;
            }
            // Left (-X) - соответствует West
            else if (direction == FaceDirection.Left)
            {
                vertices = new Vector3[]
                {
                    new Vector3(x, y + 1, z),
                    new Vector3(x, y + 1, z + 1),
                    new Vector3(x, y,     z + 1),
                    new Vector3(x, y,     z)
                };
                uvs = new Vector2[]
                {
                    new Vector2(0, 1),
                    new Vector2(1, 1),
                    new Vector2(1, 0),
                    new Vector2(0, 0)
                };
                normal = -Vector3.UnitX;
            }
            // Right (+X) - соответствует East
            else if (direction == FaceDirection.Right)
            {
                vertices = new Vector3[]
                {
                    new Vector3(x + 1, y + 1, z + 1),
                    new Vector3(x + 1, y + 1, z),
                    new Vector3(x + 1, y,     z),
                    new Vector3(x + 1, y,     z + 1)
                };
                uvs = new Vector2[]
                {
                    new Vector2(0, 1),
                    new Vector2(1, 1),
                    new Vector2(1, 0),
                    new Vector2(0, 0)
                };
                normal = Vector3.UnitX;
            }
            // Back (-Z) - соответствует North
            else if (direction == FaceDirection.Back)
            {
                vertices = new Vector3[]
                {
                    new Vector3(x,     y + 1, z),
                    new Vector3(x + 1, y + 1, z),
                    new Vector3(x + 1, y,     z),
                    new Vector3(x,     y,     z)
                };
                uvs = new Vector2[]
                {
                    new Vector2(0, 1),
                    new Vector2(1, 1),
                    new Vector2(1, 0),
                    new Vector2(0, 0)
                };
                normal = -Vector3.UnitZ;
            }
            // Front (+Z) - соответствует South
            else if (direction == FaceDirection.Front)
            {
                vertices = new Vector3[]
                {
                    new Vector3(x + 1, y + 1, z + 1),
                    new Vector3(x,     y + 1, z + 1),
                    new Vector3(x,     y,     z + 1),
                    new Vector3(x + 1, y,     z + 1)
                };
                uvs = new Vector2[]
                {
                    new Vector2(0, 1),
                    new Vector2(1, 1),
                    new Vector2(1, 0),
                    new Vector2(0, 0)
                };
                normal = Vector3.UnitZ;
            }
            else
            {
                return;
            }

            // Добавляем вершины
            int startIndex = _vertices.Count;
            _vertices.AddRange(vertices);

            // Добавляем UV координаты
            _uvs.AddRange(uvs);

            // Добавляем нормали (4 одинаковые для плоской грани)
            for (int i = 0; i < 4; i++)
            {
                _normals.Add(normal);
            }

            // Добавляем индексы (треугольники)
            _indices.Add((uint)startIndex);
            _indices.Add((uint)startIndex + 1);
            _indices.Add((uint)startIndex + 2);

            _indices.Add((uint)startIndex);
            _indices.Add((uint)startIndex + 2);
            _indices.Add((uint)startIndex + 3);
        }
    }

    public enum FaceDirection : byte
    {
        Up,
        Down,
        Left,
        Right,
        Back,
        Front,
    }

    public class ChunkMesh : IDisposable
    {
        public Vector3[] Vertices = Array.Empty<Vector3>();
        public Vector2[] UVs = Array.Empty<Vector2>();
        public Vector3[] Normals = Array.Empty<Vector3>();
        public uint[] Indices = Array.Empty<uint>();

        public readonly ChunkVAO VAO;
        public readonly VBO VBO;
        public readonly EBO EBO;

        public ChunkMesh()
        {
            VAO = new ChunkVAO();
            VBO = new VBO();
            EBO = new EBO();
        }

        public void UpdateBuffers()
        {
            var packedData = GetPackedData();

            VBO.SetData(packedData, BufferUsageHint.DynamicDraw);
            EBO.SetData(Indices, BufferUsageHint.DynamicDraw);
            VAO.SetData(VBO, EBO);
        }

        private float[] GetPackedData()
        {
            var data = new float[Vertices.Length * 8];

            for (int i = 0; i < Vertices.Length; i++)
            {
                int offset = i * 8;
                data[offset + 0] = Vertices[i].X;
                data[offset + 1] = Vertices[i].Y;
                data[offset + 2] = Vertices[i].Z;
                data[offset + 3] = UVs[i].X;
                data[offset + 4] = UVs[i].Y;
                data[offset + 5] = Normals[i].X;
                data[offset + 6] = Normals[i].Y;
                data[offset + 7] = Normals[i].Z;
            }

            return data;
        }

        public void Dispose()
        {
            VAO.Dispose();
            VBO.Dispose();
            EBO.Dispose();
        }
    }
}
