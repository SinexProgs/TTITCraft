using System.Runtime.CompilerServices;
using OpenTK.Mathematics;

namespace TTITCraft.Renderers;

public class Camera
{
    public Vector3 Position;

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

    public Camera(Vector3 position, Vector3 rotation, float fov = 90f)
    {
        UpdateVectors();
        Position = position;
        Rotation = rotation;
        FOV = fov;
    }

    public Matrix4 GetViewMatrix()
    {
        // Modified OpenTK Matrix4.LookAt code
        
        var x = Vector3.Normalize(Vector3.Cross(_up, _front));
        var y = Vector3.Normalize(Vector3.Cross(_front, x));

        Matrix4 result;

        result.Row0.X = x.X;
        result.Row0.Y = y.X;
        result.Row0.Z = _front.X;
        result.Row0.W = 0f;
        result.Row1.X = x.Y;
        result.Row1.Y = y.Y;
        result.Row1.Z = _front.Y;
        result.Row1.W = 0f;
        result.Row2.X = x.Z;
        result.Row2.Y = y.Z;
        result.Row2.Z = _front.Z;
        result.Row2.W = 0f;
        result.Row3.X = -((x.X * Position.X) + (x.Y * Position.Y) + (x.Z * Position.Z));
        result.Row3.Y = -((y.X * Position.X) + (y.Y * Position.Y) + (y.Z * Position.Z));
        result.Row3.Z = -((_front.X * Position.X) + (_front.Y * Position.Y) + (_front.Z * Position.Z));
        result.Row3.W = 1f;

        return result;
    }

    public Matrix4 GetProjectionMatrix()
    {
        return Matrix4.CreatePerspectiveFieldOfView(_fov, Game.Instance.CurrentAspectRatio, 0.01f, 100f);
    }
    
    public void SetRotationDegrees(Vector3 rotation) => Rotation = rotation;
    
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
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Matrix4 LookAt(Vector3 eye, Vector3 front, Vector3 up)
    {
        var x = Vector3.Normalize(Vector3.Cross(up, front));
        var y = Vector3.Normalize(Vector3.Cross(front, x));

        Matrix4 result;

        result.Row0.X = x.X;
        result.Row0.Y = y.X;
        result.Row0.Z = front.X;
        result.Row0.W = 0f;
        result.Row1.X = x.Y;
        result.Row1.Y = y.Y;
        result.Row1.Z = front.Y;
        result.Row1.W = 0f;
        result.Row2.X = x.Z;
        result.Row2.Y = y.Z;
        result.Row2.Z = front.Z;
        result.Row2.W = 0f;
        result.Row3.X = -((x.X * eye.X) + (x.Y * eye.Y) + (x.Z * eye.Z));
        result.Row3.Y = -((y.X * eye.X) + (y.Y * eye.Y) + (y.Z * eye.Z));
        result.Row3.Z = -((front.X * eye.X) + (front.Y * eye.Y) + (front.Z * eye.Z));
        result.Row3.W = 1f;

        return result;
    }
}