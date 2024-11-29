using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;
using TTITCraft.Renderers;
using TTITCraft.Utils;
using TTITCraft.WorldRelated;

namespace TTITCraft.Gameplay;

public class Player
{
    public static readonly Vector3 HitBoxSize  = new (0.5f, 1.9f, 0.5f);
    public const           float   WalkSpeed   = 3f;
    public const           float   SprintSpeed = 6f;
    public const           float   AccelerationSpeed = 50f;
    public const           float   JumpForce = 8f;
    public const           float   Gravity = -9.8f;
    public const           float   Sensetivity = 1f / 10f;
    public const           float   CameraHeight = 1.75f;

    public Vector3 Position;
    public Vector2 Rotation;

    private Game   _game;
    private World  _world;
    private Camera _camera;
    
    private Inputs  _inputs;
    private Vector3 _velocity;
    private bool    _isGrounded;

    private Vector2 _front;

    public Camera Camera => _camera;
    
    public Player(Game game, World world, Vector3 position)
    {
        _game  = game;
        _world = world;
        _camera = new Camera(Vector3.Zero, Vector3.Zero);
        Position = position;
    }

    public void Update(float deltaTime)
    {
        UpdateInputs();
        UpdateRotation();
        UpdateCamera(deltaTime);
        UpdateVelocity(deltaTime);
        UpdatePositionAndCollide(deltaTime);
    }

    private void UpdateInputs()
    {
        const float straightMultiplier = 1f;
        const float diagonalMultiplier = 0.707106781187f;
        
        KeyboardState keyboardState = _game.KeyboardState;
        
        _inputs.LookVector = _game.MouseState.Delta;
        if (keyboardState.IsKeyPressed(Keys.Space)) _inputs.Jump = true;
        _inputs.Sprint = keyboardState.IsKeyDown(Keys.LeftShift);
        
        Vector2 moveVector = Vector2.Zero;
        bool w = keyboardState.IsKeyDown(Keys.W), s = keyboardState.IsKeyDown(Keys.S),
             d = keyboardState.IsKeyDown(Keys.D), a = keyboardState.IsKeyDown(Keys.A);
        
        float value = (w || s) && (a || d) ? diagonalMultiplier : straightMultiplier;
        
        if (d) moveVector.X += value;
        if (a) moveVector.X -= value;
        
        if (w) moveVector.Y += value;
        if (s) moveVector.Y -= value;
        
        _inputs.MoveVector = moveVector;
    }

    private void UpdateRotation()
    {
        const float yAngleLimit = 89.9f * MathUtils.Deg2Rad;
        
        Rotation.X = (Rotation.X + _inputs.LookVector.X * (Sensetivity * MathUtils.Deg2Rad)) % MathF.Tau;
        Rotation.Y = Math.Clamp(Rotation.Y + _inputs.LookVector.Y * (Sensetivity * MathUtils.Deg2Rad), -yAngleLimit, yAngleLimit);

        _front.X = -MathF.Cos(Rotation.X);
        _front.Y = -MathF.Sin(Rotation.X);
    }
    
    private void UpdateCamera(float deltaTime)
    {
        Vector3 cameraPos = Position;
        cameraPos.Y      += CameraHeight;
        _camera.Position  = cameraPos;
        _camera.Rotation  = new Vector3(Rotation.Y, Rotation.X, 0f);
    }

    private void UpdateVelocity(float deltaTime)
    {
        GroundCheck();
        Vector2 flatVelocity = _velocity.Xz;
        Vector2 targetVelocity = TransformInput(_inputs.MoveVector) * (_inputs.Sprint ? SprintSpeed : WalkSpeed);
        Vector2 currentVelocity = MoveVector(flatVelocity, targetVelocity, AccelerationSpeed * deltaTime);
        _velocity.Xz = currentVelocity;
        
        if (_isGrounded)
            _velocity.Y = 0f;
        else
            _velocity.Y += Gravity * deltaTime;
    }

    private void GroundCheck()
    {
        _isGrounded = false;
        PlayerBoxPoints boxPoints = new PlayerBoxPoints(Position with {Y = Position.Y - (1f / 10f)});
        for (int i = 0; i < 4; i++)
        {
            Vector3 curPoint        = boxPoints[i];
            var     flooredIntPoint = (Vector3i)VectorUtils.Floor(curPoint);

            if (flooredIntPoint.Y is > WorldUtils.ChunkHeight or < 0) continue;
            if (_world.GetBlock(flooredIntPoint) == BlockType.Air) continue;
            
            _isGrounded = true;
            break;
        }
    }

    private void UpdatePositionAndCollide(float deltaTime)
    {
        PlayerBoxPoints startBoxPoints = new(Position);
        
        Vector3 nextPosition = Position + _velocity * deltaTime;

        Vector3 pushVelocity = Vector3.Zero;

        bool didHit = true;
        int  loops  = 0;
        while (didHit && loops < 256)
        {
            didHit = false;
            PlayerBoxPoints nextBoxPoints = new(nextPosition + pushVelocity);
            for (int p = 0; p < 8; p++)
            {
                Vector3 nextBoxPoint        = nextBoxPoints[p];
                Vector3 flooredNextPoint    = VectorUtils.Floor(nextBoxPoint);
                var     flooredIntNextPoint = (Vector3i)flooredNextPoint;

                if (flooredIntNextPoint.Y is > WorldUtils.ChunkHeight or < 0) continue;
                if (_world.GetBlock(flooredIntNextPoint) == BlockType.Air) continue;
                
                didHit = true;

                Vector3 hitBlockCenter = flooredNextPoint + new Vector3(0.5f, 0.5f, 0.5f);

                Vector3 startBoxPoint        = startBoxPoints[p];
                Vector3 flooredStartPoint    = VectorUtils.Floor(startBoxPoint);
                var     flooredIntStartPoint = (Vector3i)flooredStartPoint;

                Vector3i pointDiff = flooredIntNextPoint - flooredIntStartPoint;

                // Operands are swapped deliberately
                Vector3 nextPointCenterRelative = hitBlockCenter - nextBoxPoint;

                bool pushed = false;
                for (int c = 0; c < 3; c++)
                {
                    int curDiff = pointDiff[c];

                    if (curDiff == 0) continue;
                    //if (Math.Sign(nextPointCenterRelative[c]) != Math.Sign(_velocity[c])) continue;

                    float push = nextBoxPoint[c] - flooredNextPoint[c];
                    if (curDiff < 0)
                        push = 1f - push;

                    pushVelocity[c] += push * -Math.Sign(curDiff);
                    pushed = true;
                }

                if (pushed) break;
            }

            loops++;
        }
        
        Position = nextPosition + pushVelocity;
        _velocity += pushVelocity / deltaTime;
    }

    private Vector2 TransformInput(Vector2 input) => _front * input.Y + _front.PerpendicularLeft * input.X;

    private Vector2 MoveVector(Vector2 current, Vector2 target, float speed)
    {
        Vector2 delta  = target - current;
        float   length = delta.Length;
        
        if (length <= speed) return target;

        return current + delta * (speed / length);
    }

    private readonly struct PlayerBoxPoints
    {
        private readonly Vector3 _p1;
        private readonly Vector3 _p2;
        private readonly Vector3 _p3;
        private readonly Vector3 _p4;
        private readonly Vector3 _p5;
        private readonly Vector3 _p6;
        private readonly Vector3 _p7;
        private readonly Vector3 _p8;

        public PlayerBoxPoints(Vector3 position)
        {
            float boxX = HitBoxSize.X * 0.5f;
            float boxY = HitBoxSize.Y;
            float boxZ = HitBoxSize.Z * 0.5f;
            
            float minX = position.X - boxX;
            float maxX = position.X + boxX;
            float minZ = position.Z - boxZ;
            float maxZ = position.Z + boxZ;
            float minY = position.Y;
            float maxY = position.Y + boxY;
            
            _p1 = new Vector3(minX, minY, minZ);
            _p2 = new Vector3(minX, minY, maxZ);
            _p3 = new Vector3(maxX, minY, minZ);
            _p4 = new Vector3(maxX, minY, maxZ);
            
            _p5 = new Vector3(minX, maxY, minZ);
            _p6 = new Vector3(minX, maxY, maxZ);
            _p7 = new Vector3(maxX, maxY, minZ);
            _p8 = new Vector3(maxX, maxY, maxZ);
        }

        public Vector3 this[int index] => index switch
        {
            0 => _p1,
            1 => _p2,
            2 => _p3,
            3 => _p4,
            4 => _p5,
            5 => _p6,
            6 => _p7,
            7 => _p8,
            _ => default
        };
    }
    
    private struct Inputs(Vector2 moveVector, Vector2 lookVector, bool jump, bool sprint)
    {
        public Vector2 MoveVector = moveVector;
        public Vector2 LookVector = lookVector;
        public bool    Jump       = jump;
        public bool    Sprint     = sprint;
    }
}