using System.Runtime.CompilerServices;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using SimplexNoise;
using TTITCraft.Data;
using TTITCraft.Renderers;
using TTITCraft.Renderers.ChunkRenderer;
using TTITCraft.Utils;

namespace TTITCraft.WorldRelated;

public class Chunk
{
    public enum FaceDirection { Left, Right, Down, Up, Back, Front }
    
    private          ChunkData                   _blockData;
    private readonly BufferDataList<ChunkVertex> _vertexBuffer = new();
    private readonly BufferDataList<int>         _indexBuffer  = new();
    
    private int _elementBufferObject;
    private int _vertexBufferObject;
    private int _vertexArrayObject;
    
    private bool _meshReady = false;
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public BlockType GetBlock(int x, int y, int z) => _blockData[x, y, z];
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public BlockType GetBlock(Vector3i pos) => _blockData[pos.X, pos.Y, pos.Z];
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetBlock(int x, int y, int z, BlockType block) => _blockData[x, y, z] = block;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetBlock(Vector3i pos, BlockType block) => _blockData[pos.X, pos.Y, pos.Z] = block;

    public void GenerateBlockData(Vector2i chunkIndex, bool generateMesh, TestWorldGenCLI gen)
    {
        Vector2i chunkPos = WorldUtils.GetChunkPosition(chunkIndex);
        for (int x = 0; x < WorldUtils.ChunkWidth;  x++)
        for (int z = 0; z < WorldUtils.ChunkDepth;  z++)
        {
            //float height = Noise.CalcPixel2D(x + chunkPos.X, z + chunkPos.Y, 0.1f);
            float height = gen.GetNoise(x + chunkPos.X, z + chunkPos.Y);
            int intHeight = (int)height;
            for (int y = 0; y < WorldUtils.ChunkHeight; y++)
            {
                _blockData[x, y, z] = y == intHeight ? BlockType.Grass : y < intHeight ? BlockType.Dirt : BlockType.Air;
            }
        }
        
        if (generateMesh)
            GenerateMeshData(chunkIndex);
    }
    
    public void GenerateMeshData(Vector2i chunkIndex)
    {
        Vector2i chunkPos = WorldUtils.GetChunkPosition(chunkIndex);
        
        if (_meshReady)
        {
            _vertexBuffer.Clear();
            _indexBuffer.Clear();
        }

        for (int x = 0; x < WorldUtils.ChunkWidth;  x++)
        for (int y = 0; y < WorldUtils.ChunkHeight; y++)
        for (int z = 0; z < WorldUtils.ChunkDepth;  z++)
        {
            BlockType blockType = _blockData[x, y, z];
            if (blockType == BlockType.Air) continue;
            
            if (x == WorldUtils.ChunkWidth - 1 || _blockData[x + 1, y, z] == BlockType.Air)
                PlaceFace(x, y, z, chunkPos, blockType, FaceDirection.Right);
            
            if (x == 0                         || _blockData[x - 1, y, z] == BlockType.Air)
                PlaceFace(x, y, z, chunkPos, blockType, FaceDirection.Left);
            
            if (y == WorldUtils.ChunkHeight - 1 || _blockData[x, y + 1, z] == BlockType.Air)
                PlaceFace(x, y, z, chunkPos, blockType, FaceDirection.Up);
            
            if (y == 0                          || _blockData[x, y - 1, z] == BlockType.Air)
                PlaceFace(x, y, z, chunkPos, blockType, FaceDirection.Down);
            
            if (z == WorldUtils.ChunkDepth - 1 || _blockData[x, y, z + 1] == BlockType.Air)
                PlaceFace(x, y, z, chunkPos, blockType, FaceDirection.Front);
            
            if (z == 0                         || _blockData[x, y, z - 1] == BlockType.Air)
                PlaceFace(x, y, z, chunkPos, blockType, FaceDirection.Back);
        }

        if (!_meshReady)
        {
            _vertexArrayObject   = GL.GenVertexArray();
            _vertexBufferObject  = GL.GenBuffer();
            _elementBufferObject = GL.GenBuffer();
        
            GL.BindVertexArray(_vertexArrayObject);
            GL.BindBuffer(BufferTarget.ArrayBuffer, _vertexBufferObject);
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, _elementBufferObject);
        
            GL.EnableVertexAttribArray(ChunkRenderer.VertexPositionLocation);
            GL.VertexAttribPointer(ChunkRenderer.VertexPositionLocation, 3, VertexAttribPointerType.UnsignedShort,
                false, ChunkVertex.Size, 0);
        
            GL.EnableVertexAttribArray(ChunkRenderer.TexCoordLocation);
            GL.VertexAttribPointer(ChunkRenderer.TexCoordLocation, 2, VertexAttribPointerType.Float,
                false, ChunkVertex.Size, ChunkVertex.PositionSize);
        }
        else
        {
            GL.BindVertexArray(_vertexArrayObject);
            GL.BindBuffer(BufferTarget.ArrayBuffer, _vertexBufferObject);
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, _elementBufferObject);
        }
        
        GL.BufferData(BufferTarget.ArrayBuffer, _vertexBuffer.Count * ChunkVertex.Size, _vertexBuffer.Buffer,
            BufferUsageHint.StaticDraw);
        
        GL.BufferData(BufferTarget.ElementArrayBuffer, _indexBuffer.Count * sizeof(int), _indexBuffer.Buffer,
            BufferUsageHint.StaticDraw);
        
        _meshReady = true;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        void PlaceFace(int x, int y, int z, Vector2i chunkPosOffset, BlockType blockType, FaceDirection direction)
        {
            int  vertex1      = -1, vertex2 = -1, vertex3 = -1, vertex4 = -1;
            int  baseOffset   = (int)direction & 1;
            bool positiveFace = baseOffset == 1;

            FaceUV faceUV = blockType.GetFaceUV(direction);

            if (faceUV.RandomRotation)
            {
                unchecked
                {
                    int seed = (x + chunkPosOffset.X) + y * WorldUtils.ChunkWidth +
                               (z + chunkPosOffset.Y) * (WorldUtils.ChunkWidth * WorldUtils.ChunkHeight) +
                               (int)direction * (WorldUtils.ChunkWidth * WorldUtils.ChunkHeight * WorldUtils.ChunkDepth);
                    faceUV.Rotate((FaceUV.Rotation)MathUtils.PseudoRandom(seed));
                }
            }

            switch (direction)
            {
                case FaceDirection.Right:
                case FaceDirection.Back:
                    faceUV.FlipHorizontally(); break;
                case FaceDirection.Up:
                    faceUV.FlipVertically(); break;
            }
            
            switch (direction)
            {
                case FaceDirection.Left:
                case FaceDirection.Right:
                    int baseX = x + baseOffset;
                    vertex1 = _vertexBuffer.AddAndGetIndex(new ChunkVertex(baseX, y,     z,     faceUV.UV00));
                    vertex2 = _vertexBuffer.AddAndGetIndex(new ChunkVertex(baseX, y + 1, z,     faceUV.UV01));
                    vertex3 = _vertexBuffer.AddAndGetIndex(new ChunkVertex(baseX, y + 1, z + 1, faceUV.UV11));
                    vertex4 = _vertexBuffer.AddAndGetIndex(new ChunkVertex(baseX, y,     z + 1, faceUV.UV10));
                    break;
                case FaceDirection.Down:
                case FaceDirection.Up:
                    int baseY = y + baseOffset;
                    vertex1 = _vertexBuffer.AddAndGetIndex(new ChunkVertex(x,     baseY, z,     faceUV.UV00));
                    vertex2 = _vertexBuffer.AddAndGetIndex(new ChunkVertex(x,     baseY, z + 1, faceUV.UV01));
                    vertex3 = _vertexBuffer.AddAndGetIndex(new ChunkVertex(x + 1, baseY, z + 1, faceUV.UV11));
                    vertex4 = _vertexBuffer.AddAndGetIndex(new ChunkVertex(x + 1, baseY, z,     faceUV.UV10));
                    break;
                case FaceDirection.Back:
                case FaceDirection.Front:
                    int baseZ = z + baseOffset;
                    vertex1 = _vertexBuffer.AddAndGetIndex(new ChunkVertex(x,     y,     baseZ, faceUV.UV00));
                    vertex2 = _vertexBuffer.AddAndGetIndex(new ChunkVertex(x + 1, y,     baseZ, faceUV.UV10));
                    vertex3 = _vertexBuffer.AddAndGetIndex(new ChunkVertex(x + 1, y + 1, baseZ, faceUV.UV11));
                    vertex4 = _vertexBuffer.AddAndGetIndex(new ChunkVertex(x,     y + 1, baseZ, faceUV.UV01));
                    break;
            }

            if (positiveFace)
            {
                _indexBuffer.Add(vertex1);
                _indexBuffer.Add(vertex2);
                _indexBuffer.Add(vertex3);
                
                _indexBuffer.Add(vertex3);
                _indexBuffer.Add(vertex4);
                _indexBuffer.Add(vertex1);
            }
            else
            {
                _indexBuffer.Add(vertex3);
                _indexBuffer.Add(vertex2);
                _indexBuffer.Add(vertex1);
                
                _indexBuffer.Add(vertex1);
                _indexBuffer.Add(vertex4);
                _indexBuffer.Add(vertex3);
            }
        }
    }

    public void UnloadMesh()
    {
        if (!_meshReady) return;
        
        _vertexBuffer.Clear();
        _indexBuffer.Clear();
        
        GL.DeleteBuffer(_vertexBufferObject);
        GL.DeleteBuffer(_elementBufferObject);
        GL.DeleteVertexArray(_vertexArrayObject);

        _meshReady = false;
    }
    
    public void RenderMesh(Vector2i chunkIndex)
    {
        if (!_meshReady) return;

        Vector2i chunkPos = WorldUtils.GetChunkPosition(chunkIndex);
        
        GL.Uniform3(ChunkRenderer.ChunkPositionLocation, chunkPos.X, 0f, chunkPos.Y);
        
        GL.BindVertexArray(_vertexArrayObject);
        GL.DrawElements(PrimitiveType.Triangles, _indexBuffer.Count, DrawElementsType.UnsignedInt, 0);
    }
}
