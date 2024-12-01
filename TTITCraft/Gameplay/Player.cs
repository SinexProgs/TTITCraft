using System.Drawing;
using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;
using TTITCraft.Renderers;
using TTITCraft.Utils;
using TTITCraft.WorldRelated;

namespace TTITCraft.Gameplay;

public class Player
{
    public static readonly Vector3 HitBoxSize  = new (0.5f, 1.9f, 0.5f);
    public const           float   WalkSpeed   = 4.317f;
    public const           float   SprintSpeed = WalkSpeed + WalkSpeed * 0.3f;
    public const           float   SneakSpeed  = WalkSpeed * 0.3f;
    public const           float   AccelerationSpeed = 39.2f;
    public const           float   JumpForce = 5.7f;
    public const           float   Gravity = -13f;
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

    public void DrawBox() => DrawBox(Position, Color4.Magenta);
    public void DrawBox(Vector3 position, Color4 color)
    {
        PlayerBoxPoints points = new(position);
        for (int i = 0; i < 4; i++)
        {
            LineRenderer.DrawLine(_camera, points[i], points[i + 8], color);
            LineRenderer.DrawLine(_camera, points[i], points[(i + 1) % 4], color);
            LineRenderer.DrawLine(_camera, points[i + 4], points[(i + 1) % 4 + 4], color);
            LineRenderer.DrawLine(_camera, points[i + 8], points[(i + 1) % 4 + 8], color);
        }
    }
    
    public void Update(float deltaTime)
    {
        UpdateInputs();
        UpdateRotation();
        UpdateVelocity(deltaTime);
        UpdatePositionAndCollide(deltaTime);
        UpdateCamera(deltaTime);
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
        {
            if (_inputs.Jump)
                _velocity.Y = JumpForce;
            else if (_velocity.Y < 0f)
                _velocity.Y = 0f;
        }
        else
            _velocity.Y += Gravity * deltaTime;

        if (_inputs.Jump)
            _inputs.Jump = false;
            
        if (_game.KeyboardState.IsKeyPressed(Keys.R)) Position = new Vector3(8, 16, 8);
    }

    private void GroundCheck()
    {
        _isGrounded = false;
        PlayerBoxPoints boxPoints = new PlayerBoxPoints(Position with {Y = Position.Y - (1f / 50f)});
        for (int i = 0; i < 4; i++)
        {
            Vector3 curPoint        = boxPoints[i];
            var     flooredIntPoint = (Vector3i)VectorUtils.Floor(curPoint);

            if (flooredIntPoint.Y is >= WorldUtils.ChunkHeight or < 0) continue;
            if (_world.GetBlock(flooredIntPoint) == BlockType.Air) continue;
            
            _isGrounded = true;
            break;
        }
    }

    private void UpdatePositionAndCollide(float deltaTime)
    {
        const float maxMoveDist = 0.5f;
        
        PlayerBoxPoints startBoxPoints = new(Position);
        
        Vector3 frameVelocity         = _velocity * deltaTime;
        Vector3 frameVelocityDiagonal = frameVelocity;
        bool    diagonalUsed         = false;

        Vector3 nextPosition = Position + frameVelocity;
        Vector3 pushVelocity = Vector3.Zero;

        for (int c = 0; c < 4; c++)
        {
            int loops = 0;

            if (c == 3)
            {
                if (pushVelocity.LengthSquared > float.Epsilon) break;
                diagonalUsed = true;
            }

            Vector3 axisNextPos = Position;

            while ((c != 3
                       ? MathF.Abs(frameVelocity[c]) > float.Epsilon
                       : frameVelocityDiagonal.LengthSquared > float.Epsilon) && loops < 64)
            {
                loops++;

                if (c != 3)
                {
                    float clampedVelocityComponent = MathUtils.AbsMinBWithASign(frameVelocity[c], maxMoveDist);
                    frameVelocity[c] -= clampedVelocityComponent;
                    axisNextPos[c]   += clampedVelocityComponent;
                }
                else
                {
                    Vector3 clampedVelocity = VectorUtils.ClampIndividual(frameVelocityDiagonal, maxMoveDist);
                    frameVelocityDiagonal -= clampedVelocity;
                    axisNextPos           += clampedVelocity;
                }
                    
                PlayerBoxPoints nextBoxPoints = new(axisNextPos);
                
                DrawBox(axisNextPos, c switch
                {
                    0 => Color4.Red,
                    1 => Color4.Lime,
                    2 => Color4.Blue,
                    3 => Color4.White,
                    _ => Color4.Black
                });

                for (int p = 0; p < 12; p++)
                {
                    Vector3 curNextPoint        = nextBoxPoints[p];
                    Vector3 flooredNextPoint    = VectorUtils.Floor(curNextPoint);
                    var     flooredIntNextPoint = (Vector3i)flooredNextPoint;

                    if (flooredIntNextPoint.Y is >= WorldUtils.ChunkHeight or < 0) continue;
                    if (_world.GetBlock(flooredIntNextPoint) == BlockType.Air)     continue;

                    Vector3 curStartPoint        = startBoxPoints[p];
                    Vector3 flooredStartPoint    = VectorUtils.Floor(curStartPoint);
                    var     flooredIntStartPoint = (Vector3i)flooredStartPoint;
                    
                    if (c != 3)
                    {
                        DoPushVelocity(curNextPoint, flooredNextPoint, flooredIntNextPoint, flooredIntStartPoint, c);
                    }
                    else
                    {
                        for (int iC = 0; iC < 3; iC++)
                        {
                            DoPushVelocity(curNextPoint, flooredNextPoint, flooredIntNextPoint, flooredIntStartPoint, iC);
                        }
                    }
                }
            }
        }
        
        Position = nextPosition + pushVelocity - (diagonalUsed ? frameVelocityDiagonal : frameVelocity);
        _velocity += pushVelocity / deltaTime;
        
        void DoPushVelocity(Vector3 curNextPoint, Vector3 flooredNextPoint, Vector3i flooredIntNextPoint,
            Vector3i flooredIntStartPoint, int component)
        {
            int curDiff = flooredIntNextPoint[component] - flooredIntStartPoint[component];

            if (curDiff == 0) return;
                    
            float distToEdge = curNextPoint[component] - flooredNextPoint[component];
                    
            if (curDiff < 0)
                distToEdge = 1f - distToEdge;
            else
                distToEdge += 0.25f * deltaTime;
                    
            pushVelocity[component] = MathUtils.AbsMax(pushVelocity[component], distToEdge * -Math.Sign(curDiff));
        }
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
        private readonly Vector3 _p9;
        private readonly Vector3 _p10;
        private readonly Vector3 _p11;
        private readonly Vector3 _p12;

        public PlayerBoxPoints(Vector3 position)
        {
            float boxX     = HitBoxSize.X * 0.5f;
            float boxYHalf = HitBoxSize.Y * 0.5f;
            float boxY     = HitBoxSize.Y;
            float boxZ     = HitBoxSize.Z * 0.5f;
            
            float minX  = position.X - boxX;
            float maxX  = position.X + boxX;
            float minZ  = position.Z - boxZ;
            float maxZ  = position.Z + boxZ;
            float minY  = position.Y;
            float halfY = position.Y + boxYHalf;
            float maxY  = position.Y + boxY;
            
            _p1 = new Vector3(minX, minY, minZ);
            _p2 = new Vector3(minX, minY, maxZ);
            _p3 = new Vector3(maxX, minY, maxZ);
            _p4 = new Vector3(maxX, minY, minZ);
            
            _p5 = new Vector3(minX, halfY, minZ);
            _p6 = new Vector3(minX, halfY, maxZ);
            _p7 = new Vector3(maxX, halfY, maxZ);
            _p8 = new Vector3(maxX, halfY, minZ);
            
            _p9  = new Vector3(minX, maxY, minZ);
            _p10 = new Vector3(minX, maxY, maxZ);
            _p11 = new Vector3(maxX, maxY, maxZ);
            _p12 = new Vector3(maxX, maxY, minZ);
        }

        public Vector3 this[int index] => index switch
        {
            0  => _p1,
            1  => _p2,
            2  => _p3,
            3  => _p4,
            
            4  => _p5,
            5  => _p6,
            6  => _p7,
            7  => _p8,
            
            8  => _p9,
            9  => _p10,
            10 => _p11,
            11 => _p12,
            
            _  => default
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