using System.Runtime.CompilerServices;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using TTITCraft.Data;
using TTITCraft.Renderers;

namespace TTITCraft.WorldRelated;

public class Chunk
{
    public enum FaceDirection { Left, Right, Down, Up, Back, Front }
    
    private ChunkData                   _blockData;
    private BufferDataList<ChunkVertex> _vertexBuffer = new ();
    private BufferDataList<int>         _indexBuffer  = new ();
    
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

    public void GenerateMeshData()
    {
        _vertexBuffer.Clear();
        _indexBuffer.Clear();
        
        const int chunkWidth  = WorldUtils.ChunkWidth;
        const int chunkHeight = WorldUtils.ChunkHeight;
        const int chunkDepth  = WorldUtils.ChunkDepth;
        
        for (int x = 0; x < WorldUtils.ChunkWidth;  x++)
        for (int y = 0; y < WorldUtils.ChunkHeight; y++)
        for (int z = 0; z < WorldUtils.ChunkDepth;  z++)
        {
            BlockType blockType = _blockData[x, y, z];
            if (blockType == BlockType.Air) continue;
            
            if (x == chunkWidth - 1 || _blockData[x + 1, y, z] == BlockType.Air) PlaceFace(x, y, z, blockType, FaceDirection.Right);
            if (x == 0              || _blockData[x - 1, y, z] == BlockType.Air) PlaceFace(x, y, z, blockType, FaceDirection.Left);
            
            if (y == chunkHeight - 1 || _blockData[x, y + 1, z] == BlockType.Air) PlaceFace(x, y, z, blockType, FaceDirection.Up);
            if (y == 0               || _blockData[x, y - 1, z] == BlockType.Air) PlaceFace(x, y, z, blockType, FaceDirection.Down);
            
            if (z == chunkDepth - 1 || _blockData[x, y, z + 1] == BlockType.Air) PlaceFace(x, y, z, blockType, FaceDirection.Front);
            if (z == 0              || _blockData[x, y, z - 1] == BlockType.Air) PlaceFace(x, y, z, blockType, FaceDirection.Back);
        }

        if (!_meshReady)
        {
            _vertexArrayObject   = GL.GenVertexArray();
            _vertexBufferObject  = GL.GenBuffer();
            _elementBufferObject = GL.GenBuffer();
        }
        
        GL.BindVertexArray(_vertexArrayObject);
        
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vertexBufferObject);
        GL.BufferData(BufferTarget.ArrayBuffer, _vertexBuffer.Count * ChunkVertex.Size, _vertexBuffer.Buffer, BufferUsageHint.DynamicDraw);
        
        GL.BindBuffer(BufferTarget.ElementArrayBuffer, _elementBufferObject);
        GL.BufferData(BufferTarget.ElementArrayBuffer, _indexBuffer.Count * sizeof(int), _indexBuffer.Buffer, BufferUsageHint.DynamicDraw);
        
        _meshReady = true;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        void PlaceFace(int x, int y, int z, BlockType blockType, FaceDirection direction)
        {
            int vertex1 = -1, vertex2 = -1, vertex3 = -1, vertex4 = -1;
            int baseOffset = (int)direction & 1;

            switch (direction)
            {
                case FaceDirection.Left:
                case FaceDirection.Right:
                    int baseX = x + baseOffset;
                    vertex1 = _vertexBuffer.AddAndGetIndex(new ChunkVertex(baseX, y,     z,     blockType.GetFaceUV(1, 1, direction)));
                    vertex2 = _vertexBuffer.AddAndGetIndex(new ChunkVertex(baseX, y + 1, z,     blockType.GetFaceUV(1, 0, direction)));
                    vertex3 = _vertexBuffer.AddAndGetIndex(new ChunkVertex(baseX, y + 1, z + 1, blockType.GetFaceUV(0, 0, direction)));
                    vertex4 = _vertexBuffer.AddAndGetIndex(new ChunkVertex(baseX, y,     z + 1, blockType.GetFaceUV(0, 1, direction)));
                    break;
                case FaceDirection.Down:
                case FaceDirection.Up:
                    int baseY = y + baseOffset;
                    vertex1 = _vertexBuffer.AddAndGetIndex(new ChunkVertex(x,     baseY, z,     blockType.GetFaceUV(1, 1, direction)));
                    vertex2 = _vertexBuffer.AddAndGetIndex(new ChunkVertex(x,     baseY, z + 1, blockType.GetFaceUV(1, 0, direction)));
                    vertex3 = _vertexBuffer.AddAndGetIndex(new ChunkVertex(x + 1, baseY, z + 1, blockType.GetFaceUV(0, 0, direction)));
                    vertex4 = _vertexBuffer.AddAndGetIndex(new ChunkVertex(x + 1, baseY, z,     blockType.GetFaceUV(0, 1, direction)));
                    break;
                case FaceDirection.Back:
                case FaceDirection.Front:
                    int baseZ = z + baseOffset;
                    vertex1 = _vertexBuffer.AddAndGetIndex(new ChunkVertex(x,     y,     baseZ, blockType.GetFaceUV(1, 1, direction)));
                    vertex2 = _vertexBuffer.AddAndGetIndex(new ChunkVertex(x + 1, y,     baseZ, blockType.GetFaceUV(0, 1, direction)));
                    vertex3 = _vertexBuffer.AddAndGetIndex(new ChunkVertex(x + 1, y + 1, baseZ, blockType.GetFaceUV(0, 0, direction)));
                    vertex4 = _vertexBuffer.AddAndGetIndex(new ChunkVertex(x,     y + 1, baseZ, blockType.GetFaceUV(1, 0, direction)));
                    break;
            }

            if (baseOffset == 1)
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
    
    public void RenderMesh(Vector2i chunkIndex, int positionLocation)
    {
        if (!_meshReady) return;
        
        GL.BindVertexArray(_vertexArrayObject);

        Vector2i chunkPos = WorldUtils.GetChunkPosition(chunkIndex);
        
        GL.Uniform3(positionLocation, chunkPos.X, 0f, chunkPos.Y);
        
        GL.DrawElements(PrimitiveType.Triangles, _indexBuffer.Count, DrawElementsType.UnsignedInt, 0);
    }
}