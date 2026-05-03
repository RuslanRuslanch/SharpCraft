using OpenTK.Mathematics;

namespace SharpCraft
{
    public class Transform
    {
        public Matrix4 ModelMatrix = Matrix4.Identity;

        public Vector3 Position;
        public Vector3 Rotation;
        public Vector3 Scale = Vector3.One;

        public Vector3 Right = Vector3.UnitX;
        public Vector3 Up = Vector3.UnitY;
        public Vector3 Forward = -Vector3.UnitZ;

        public Transform()
        {
            UpdateModel();
        }

        public void MovePosition(Vector3 offset)
        {
            SetPosition(Position + offset);
        }

        public void Rotate(Vector3 offset)
        {
            SetRotation(Rotation + offset);
        }

        public void SetPosition(Vector3 offset)
        {
            Position = offset;

            UpdateModel();
        }

        public void SetRotation(Vector3 rotation)
        {
            Rotation = rotation;

            UpdateModel();
            UpdateDirections();
        }

        public void SetScale(Vector3 scale)
        {
            Scale = scale;

            UpdateModel();
        }

        private void UpdateModel()
        {
            ModelMatrix =
                Matrix4.CreateScale(Scale) *
                Matrix4.CreateRotationZ(Rotation.Z * MathHelper.DegToRad) *
                Matrix4.CreateRotationY(Rotation.Y * MathHelper.DegToRad) *
                Matrix4.CreateRotationX(Rotation.X * MathHelper.DegToRad) *
                Matrix4.CreateTranslation(Position);
        }

        private void UpdateDirections()
        {
            var cosX = (float)Math.Cos(Rotation.X * MathHelper.DegToRad);
            var sinX = (float)Math.Sin(Rotation.X * MathHelper.DegToRad);
            var cosY = (float)Math.Cos(Rotation.Y * MathHelper.DegToRad);
            var sinY = (float)Math.Sin(Rotation.Y * MathHelper.DegToRad);

            var forward = new Vector3(
                sinY * cosX,
                sinX,
                -cosY * cosX
            );

            Forward = forward.Normalized();
            Right = Vector3.Normalize(Vector3.Cross(Forward, Vector3.UnitY));
            Up = Vector3.Normalize(Vector3.Cross(Right, Forward));
        }
    }
}
