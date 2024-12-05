using System.Runtime.InteropServices;
using System.Text;
using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;
using SimplexNoise;

namespace TTITCraft.WorldRelated;

public class TestWorldGenCLI
{
    public struct NoiseLayer
    {
        public bool  Enabled;
        public float Scale;
        public float Divisor;
        public float HeightOffset;

        public NoiseLayer()
        {
            Enabled      = true;
            Scale        = 0.1f;
            Divisor      = 64f;
            HeightOffset = 0f;
        }
    }

    public List<NoiseLayer> Layers = new List<NoiseLayer>(){ new NoiseLayer() { HeightOffset = 62f } };

    private World _world;

    private int _startCursorTop;
    private int _startCursorLeft;

    public void InitCLI(World world)
    {
        _world           = world;
        _startCursorTop  = Console.CursorTop;
        _startCursorLeft = Console.CursorLeft;
        RewriteLayers();
    }

    private int   _selectedParameter;
    private float _holdTime;
    private float _holdRepeatTime;
    
    public void UpdateCLI(KeyboardState key, float deltaTime)
    {
        if (key.IsKeyPressed(Keys.Enter))
        {
            Console.SetCursorPosition(_startCursorLeft, _startCursorTop);
        }

        if (key.IsKeyPressed(Keys.Up))
        {
            UpdateSelection(-1);
        }
        if (key.IsKeyPressed(Keys.Down))
        {
            UpdateSelection(1);
        }

        if (key.IsKeyPressed(Keys.Equal))
        {
            Layers.Add(new NoiseLayer());
            RewriteLayers();
            UpdateChunks();
        }
        if (key.IsKeyPressed(Keys.Minus) && Layers.Count > 1)
        {
            EraseLayer(Layers.Count - 1);
            Layers.RemoveAt(_selectedParameter / 4);
            RewriteLayers();
            UpdateChunks();
        }

        if (key.IsKeyPressed(Keys.Left))
        {
            _holdTime       = 0f;
            _holdRepeatTime = 0f;
            UpdateParameter(-1);
        }
        if (key.IsKeyDown(Keys.Left))
        {
            _holdTime       += deltaTime;
            _holdRepeatTime += deltaTime;
            if (_holdRepeatTime > 0.25f / MathF.Floor(_holdTime + 1f))
            {
                _holdRepeatTime = 0f;
                UpdateParameter(-1);
            }
        }
        
        if (key.IsKeyPressed(Keys.Right))
        {
            _holdTime       = 0f;
            _holdRepeatTime = 0f;
            UpdateParameter(1);
        }
        if (key.IsKeyDown(Keys.Right))
        {
            _holdTime       += deltaTime;
            _holdRepeatTime += deltaTime;
            if (_holdRepeatTime > 0.25f / MathF.Floor(_holdTime + 1f))
            {
                _holdRepeatTime = 0f;
                UpdateParameter(1);
            }
        }
        
        if (key.IsKeyReleased(Keys.Left) || key.IsKeyReleased(Keys.Right))
            UpdateChunks();
        
        if (key.IsKeyPressed(Keys.F)) Serialize();
    }

    private void RewriteLayers()
    {
        for (int i = 0; i < Layers.Count; i++)
            WriteLayer(Layers[i], i);
    }

    private void UpdateSelection(int offset)
    {
        Console.SetCursorPosition(_startCursorLeft, Console.CursorTop);
        Console.Write('-');
        _selectedParameter += offset;
        if (_selectedParameter < 0) _selectedParameter                    = 0;
        if (_selectedParameter > Layers.Count * 4 - 1) _selectedParameter = Layers.Count * 4 - 1;
        Console.SetCursorPosition(_startCursorLeft, _startCursorTop + _selectedParameter);
        Console.Write('>');
        Console.CursorVisible = true;
    }

    private void UpdateParameter(int offset)
    {
        int            parameter = _selectedParameter % 4;
        int            layer     = _selectedParameter / 4;
        var            listSpan  = CollectionsMarshal.AsSpan(Layers);
        ref NoiseLayer curLayer  = ref listSpan[layer];
        switch (parameter)
        {
            case 0: curLayer.Enabled      ^= true; break;
            case 1: curLayer.Scale        += 0.005f * offset; break;
            case 2: curLayer.Divisor      += 1f * offset; break;
            case 3: curLayer.HeightOffset += 0.5f * offset; break;
        }
        WriteLayer(curLayer, layer);
        Console.SetCursorPosition(_startCursorLeft, _startCursorTop + _selectedParameter);
        Console.CursorVisible = true;
    }

    private void UpdateChunks()
    {
        foreach (KeyValuePair<Vector2i, Chunk> chunk in _world.Chunks)
        {
            chunk.Value.GenerateBlockData(chunk.Key, true, this);
        }
    }

    private void Serialize()
    {
        StringBuilder sb = new StringBuilder();
        foreach (var layer in Layers)
        {
            sb.AppendLine(
                $"noise += Noise.CalcPixel2D(x, z, {layer.Scale}f) * {1f / layer.Divisor}f + {layer.HeightOffset}f;");
        }

        const string fileName = "genOptions.txt";
        File.WriteAllText(fileName, sb.ToString());
        
        Console.WriteLine($"Serialized to {fileName}");
    }
    
    private void WriteLayer(NoiseLayer layer, int layerIndex)
    {
        Console.SetCursorPosition(_startCursorLeft, _startCursorTop + layerIndex * 4);
        Console.WriteLine($"- Layer {layerIndex} : {layer.Enabled}            ");
        Console.WriteLine($"--- Scale:         {layer.Scale.ToString("F3")}            ");
        Console.WriteLine($"--- Divisor:       {layer.Divisor.ToString()}            ");
        Console.WriteLine($"--- Height Offset: {layer.HeightOffset.ToString()}            ");
    }
    private void EraseLayer(int layerIndex)
    {
        Console.SetCursorPosition(_startCursorLeft, _startCursorTop + layerIndex * 4);
        Console.WriteLine("                                                                    ");
        Console.WriteLine("                                                                    ");
        Console.WriteLine("                                                                    ");
        Console.WriteLine("                                                                    ");
    }
    
    private void MoveCursor(int x, int y) => Console.SetCursorPosition(Console.CursorLeft + x, Console.CursorTop + y);

    public float GetNoise(int x, int z)
    {
        float noise = 0f;
        foreach (var layer in Layers)
        {
            if (layer.Enabled)
                noise += Noise.CalcPixel2D(x, z, layer.Scale) / layer.Divisor + layer.HeightOffset;
        }
        return noise;
    }
}