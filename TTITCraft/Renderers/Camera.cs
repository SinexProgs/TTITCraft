using OpenTK.Mathematics;

namespace TTITCraft.Renderers;

public class Camera
{
    public Vector3 Position = Vector3.UnitZ * 10f;

    public Vector3 Rotation
    {
        get => _rotation;
        set
        {
            if (_rotation == value) return;
            _rotation = value;
            UpdateVectors();
        }
    }

    public float FOV
    {
        get => MathHelper.RadiansToDegrees(_fov);
        set => _fov = MathHelper.DegreesToRadians(value);
    }

    public Vector3 Front => _front;
    public Vector3 Up    => _up;
    public Vector3 Right => _right;
    
    private Vector3 _rotation;
    private float _fov;
    
    private Vector3 _front;
    private Vector3 _up;
    private Vector3 _right;
    
    public static Camera Instance { get; private set; }

    public Camera()
    {
        Instance = this;
        UpdateVectors();
        FOV = 90f;
    }

    public Matrix4 GetViewMatrix()
    {
        return Matrix4.LookAt(Position, Position + _front, _up);
    }

    public Matrix4 GetProjectionMatrix()
    {
        return Matrix4.CreatePerspectiveFieldOfView(_fov, Game.Instance.CurrentAspectRatio, 0.01f, 100f);
    }
    
    private void UpdateVectors()
    {
        _front.X = MathF.Cos(_rotation.X) * MathF.Cos(_rotation.Y);
        _front.Y = MathF.Sin(_rotation.X);
        _front.Z = MathF.Cos(_rotation.X) * MathF.Sin(_rotation.Y);

        _front = Vector3.Normalize(_front);

        _right = Vector3.Normalize(Vector3.Cross(_front, Vector3.UnitY));
        _up = Vector3.Normalize(Vector3.Cross(_right, _front));
        //_right = Vector3.Cross(_front, Vector3.UnitY);
        //_up = Vector3.Cross(_right, _front);
    }
}