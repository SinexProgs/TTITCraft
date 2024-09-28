using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using TTITCraft.Data;

namespace TTITCraft.Renderers;

public class TestRenderer
{
    private readonly Vertex[] _vertices =
    [
        (0.5f, 0.5f, 0.0f, 1.0f, 1.0f), // top right
        (0.5f, -0.5f, 0.0f, 1.0f, 0.0f), // bottom right
        (-0.5f, -0.5f, 0.0f, 0.0f, 0.0f), // bottom left
        (0.0f, 0.5f, 0.0f, 0.0f, 1.0f), // top left
        
        (0.5f, 1.0f, 0.0f, 1.0f, 1.0f), // top right
        (0.5f, -0.0f, 0.0f, 1.0f, 0.0f), // bottom right
        (0.0f, 0.75f, 0.0f, 0.0f, 1.0f) // top left
    ];
    private readonly uint[] _indices =
    [
        0, 1, 3,
        1, 2, 3,
        4, 5, 6,
    ];
    /*private readonly Vertex[] _vertices =
    [
        (0.0f, 0.0f, 0.0f, 0.125f, 0.5f),
        (1.0f, 0.0f, 0.0f, 0.125f + 0.25f, 0.5f),
        (0.0f, 1.0f, 0.0f, 0.125f + 0.5f, 0.5f),
        (0.0f, 0.0f, 1.0f, 0.125f + 0.75f, 0.5f),
    ];
    private readonly uint[] _indices =
    [
        0, 1, 0,
        0, 2, 0,
        0, 3, 0,
    ];*/

    private int _vertexShader;
    private int _fragmentShader;
    private int _shaderProgram;
    private int _elementBufferObject;
    private int _vertexBufferObject;
    private int _vertexArrayObject;

    private int _timeLocation;
    private int _viewLocation;
    private int _projectionLocation;
    
    public void OnLoad()
    {
        _vertexShader = GL.CreateShader(ShaderType.VertexShader);
        GL.ShaderSource(_vertexShader, ShaderLibrary.TerrainVert);
        GL.CompileShader(_vertexShader);

        _fragmentShader = GL.CreateShader(ShaderType.FragmentShader);
        GL.ShaderSource(_fragmentShader, ShaderLibrary.TerrainFrag);
        GL.CompileShader(_fragmentShader);

        _shaderProgram = GL.CreateProgram();
        GL.AttachShader(_shaderProgram, _vertexShader);
        GL.AttachShader(_shaderProgram, _fragmentShader);
        GL.LinkProgram(_shaderProgram);
        
        _vertexArrayObject = GL.GenVertexArray();
        GL.BindVertexArray(_vertexArrayObject);
        
        _vertexBufferObject = GL.GenBuffer();
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vertexBufferObject);
        GL.BufferData(BufferTarget.ArrayBuffer, _vertices.Length * Vertex.Size, _vertices, BufferUsageHint.StaticDraw);
        
        _elementBufferObject = GL.GenBuffer();
        GL.BindBuffer(BufferTarget.ElementArrayBuffer, _elementBufferObject);
        GL.BufferData(BufferTarget.ElementArrayBuffer, _indices.Length * sizeof(uint), _indices, BufferUsageHint.StaticDraw);
        
        var positionLocation = GL.GetAttribLocation(_shaderProgram, "aPosition");
        GL.EnableVertexAttribArray(positionLocation);
        GL.VertexAttribPointer(positionLocation, 3, VertexAttribPointerType.Float, false, Vertex.Size, 0);
        
        var texCoordLocation = GL.GetAttribLocation(_shaderProgram, "aTexCoord");
        GL.EnableVertexAttribArray(texCoordLocation);
        GL.VertexAttribPointer(texCoordLocation, 2, VertexAttribPointerType.Float, false, Vertex.Size, Vertex.PositionSize);
        
        _timeLocation = GL.GetUniformLocation(_shaderProgram, "time");
        _viewLocation = GL.GetUniformLocation(_shaderProgram, "view");
        _projectionLocation = GL.GetUniformLocation(_shaderProgram, "projection");
        
        GL.ActiveTexture(TextureUnit.Texture0);
        GL.BindTexture(TextureTarget.Texture2D, TextureLibrary.TerrainTextureHandle);
    }
    
    public void OnUnload()
    {
        GL.BindVertexArray(0);
        GL.UseProgram(0);

        GL.DeleteBuffer(_vertexBufferObject);
        GL.DeleteVertexArray(_vertexArrayObject);
        GL.DeleteProgram(_shaderProgram);
        GL.DeleteShader(_fragmentShader);
        GL.DeleteShader(_vertexShader);
    }

    public void OnRender()
    {
        GL.Clear(ClearBufferMask.ColorBufferBit);
        
        GL.BindVertexArray(_vertexArrayObject);
        
        GL.ActiveTexture(TextureUnit.Texture0);
        GL.BindTexture(TextureTarget.Texture2D, TextureLibrary.TerrainTextureHandle);

        var viewMatrix = Camera.Instance.GetViewMatrix();
        var projectionMatrix = Camera.Instance.GetProjectionMatrix();
        
        GL.UniformMatrix4(_viewLocation, true, ref viewMatrix);
        GL.UniformMatrix4(_projectionLocation, true, ref projectionMatrix);
        
        GL.UseProgram(_shaderProgram);
        
        GL.DrawElements(PrimitiveType.Triangles, _indices.Length, DrawElementsType.UnsignedInt, 0);
    }

    public void SetTime(float time)
    {
        GL.Uniform1(_timeLocation, time);
        //_vertices[7] = MathF.Sin(time);
    }
}