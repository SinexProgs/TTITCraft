using System.Runtime.InteropServices;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace TTITCraft.Renderers;

public static class LineRenderer
{
    private static readonly LineVertex[] Vertices = new LineVertex[2];

    private static int _vertexShader;
    private static int _fragmentShader;
    private static int _shaderProgram;
    private static int _vertexBufferObject;
    private static int _vertexArrayObject;

    private static int _viewLocation;
    private static int _projectionLocation;
    
    private static int _positionLocation;
    private static int _colorLocation;
    
    public static void OnLoad()
    {
        _vertexShader = GL.CreateShader(ShaderType.VertexShader);
        GL.ShaderSource(_vertexShader, ShaderLibrary.LineVert);
        GL.CompileShader(_vertexShader);
        GL.GetShader(_vertexShader, ShaderParameter.CompileStatus, out var code);
        if (code != (int)All.True)
        {
            // We can use `GL.GetShaderInfoLog(shader)` to get information about the error.
            var infoLog = GL.GetShaderInfoLog(_vertexShader);
            throw new Exception($"Error occurred whilst compiling Shader({_vertexShader}).\n\n{infoLog}");
        }

        _fragmentShader = GL.CreateShader(ShaderType.FragmentShader);
        GL.ShaderSource(_fragmentShader, ShaderLibrary.LineFrag);
        GL.CompileShader(_fragmentShader);
        GL.GetShader(_fragmentShader, ShaderParameter.CompileStatus, out var code2);
        if (code2 != (int)All.True)
        {
            // We can use `GL.GetShaderInfoLog(shader)` to get information about the error.
            var infoLog = GL.GetShaderInfoLog(_fragmentShader);
            throw new Exception($"Error occurred whilst compiling Shader({_fragmentShader}).\n\n{infoLog}");
        }

        _shaderProgram = GL.CreateProgram();
        GL.AttachShader(_shaderProgram, _vertexShader);
        GL.AttachShader(_shaderProgram, _fragmentShader);
        GL.LinkProgram(_shaderProgram);
        GL.GetProgram(_shaderProgram, GetProgramParameterName.LinkStatus, out var code3);
        if (code3 != (int)All.True)
        {
            // We can use `GL.GetProgramInfoLog(program)` to get information about the error.
            throw new Exception($"Error occurred whilst linking Program({_shaderProgram})");
        }
        
        GL.DetachShader(_shaderProgram, _vertexShader);
        GL.DetachShader(_shaderProgram, _fragmentShader);
        GL.DeleteShader(_vertexShader);
        GL.DeleteShader(_fragmentShader);
        
        _vertexArrayObject = GL.GenVertexArray();
        GL.BindVertexArray(_vertexArrayObject);
        
        _vertexBufferObject = GL.GenBuffer();
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vertexBufferObject);
        
        _positionLocation = GL.GetAttribLocation(_shaderProgram, "aPosition");
        GL.EnableVertexAttribArray(_positionLocation);
        GL.VertexAttribPointer(_positionLocation, 3, VertexAttribPointerType.Float, false, LineVertex.Size, 0);
        
        _colorLocation = GL.GetAttribLocation(_shaderProgram, "aColor");
        GL.EnableVertexAttribArray(_colorLocation);
        GL.VertexAttribPointer(_colorLocation, 4, VertexAttribPointerType.Float, false, LineVertex.Size, LineVertex.PositionSize);
        
        _viewLocation = GL.GetUniformLocation(_shaderProgram, "view");
        _projectionLocation = GL.GetUniformLocation(_shaderProgram, "projection");
    }
    
    public static void OnUnload()
    {
        GL.BindVertexArray(0);
        GL.UseProgram(0);

        GL.DeleteBuffer(_vertexBufferObject);
        GL.DeleteVertexArray(_vertexArrayObject);
        GL.DeleteProgram(_shaderProgram);
    }

    public static void DrawLine(
        Camera camera,
        Vector3 start,
        Vector3 end,
        Color4 startColor,
        Color4 endColor,
        bool depthTest = true,
        bool transparent = true)
    {
        Vertices[0] = new LineVertex(start, startColor);
        Vertices[1] = new LineVertex(end, endColor);
        
        GL.BindVertexArray(_vertexArrayObject);
        
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vertexBufferObject);
        GL.BufferData(BufferTarget.ArrayBuffer, 2 * LineVertex.Size, Vertices, BufferUsageHint.DynamicDraw);

        GL.UseProgram(_shaderProgram);

        var viewMatrix = camera.GetViewMatrix();
        var projectionMatrix = camera.GetProjectionMatrix();
        
        GL.UniformMatrix4(_viewLocation, true, ref viewMatrix);
        GL.UniformMatrix4(_projectionLocation, true, ref projectionMatrix);
        
        if (startColor.A >= 1f || endColor.A >= 1f) transparent = false;

        if (depthTest) 
            GL.Enable(EnableCap.DepthTest);
        else
            GL.Disable(EnableCap.DepthTest);
        
        if (transparent)
        {
            //GL.Enable(EnableCap.Blend);
            GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);
        }
        else
            GL.Disable(EnableCap.Blend);
        
        GL.DrawArrays(PrimitiveType.LineLoop, 0, 2);
    }
    public static void DrawLine(
        Camera camera,
        Vector3 start,
        Vector3 end,
        Color4 color,
        bool depthTest = true,
        bool transparent = true) => DrawLine(camera, start, end, color, color, depthTest, transparent);
    
    public static void DrawRay(
        Camera camera,
        Vector3 origin,
        Vector3 direction,
        Color4 startColor,
        Color4 endColor,
        bool depthTest = true,
        bool transparent = true)
    {
        DrawLine(camera, origin, origin + direction, startColor, endColor, depthTest, transparent);
    }
    public static void DrawRay(
        Camera camera,
        Vector3 origin,
        Vector3 direction,
        Color4 color,
        bool depthTest = true,
        bool transparent = true) => DrawRay(camera, origin, direction, color, color, depthTest, transparent);

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    private struct LineVertex(Vector3 position, Color4 color)
    {
        public const int PositionSize = sizeof(float) * 3;
        public const int ColorSize    = sizeof(float) * 4;
        public const int Size         = PositionSize + ColorSize;
        
        public float X = position.X;
        public float Y = position.Y;
        public float Z = position.Z;
        
        public float R = color.R;
        public float G = color.G;
        public float B = color.B;
        public float A = color.A;
    }
}