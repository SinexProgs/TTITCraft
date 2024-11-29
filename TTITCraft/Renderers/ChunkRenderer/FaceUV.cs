namespace TTITCraft.Renderers.ChunkRenderer;

public struct FaceUV
{
    public enum Rotation { None, ClockWise, Turnaround, CounterClockWise }
    
    public ChunkVertex.UV UV00;
    public ChunkVertex.UV UV10;
    public ChunkVertex.UV UV01;
    public ChunkVertex.UV UV11;
    public bool           RandomRotation;
    
    public void Rotate(Rotation rotation)
    {
        rotation &= Rotation.CounterClockWise;
        switch (rotation)
        {
            case Rotation.ClockWise:
                (UV00, UV10, UV01, UV11) = (UV10, UV11, UV00, UV01);
                break;
            case Rotation.Turnaround:
                (UV00, UV10, UV01, UV11) = (UV11, UV01, UV10, UV00);
                break;
            case Rotation.CounterClockWise:
                (UV00, UV10, UV01, UV11) = (UV01, UV00, UV11, UV10);
                break;
        }
    }
    public void FlipHorizontally()
    {
        (UV00, UV01, UV10, UV11) = (UV10, UV11, UV00, UV01);
    }
    public void FlipVertically()
    {
        (UV00, UV10, UV01, UV11) = (UV01, UV11, UV00, UV10);
    }
}