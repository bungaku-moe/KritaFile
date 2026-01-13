namespace Kra.Layers;

public abstract class BaseLayer
{
    public string Name = "Unnamed";
    public string FileName => $"layer{_layerCount}";
    public string Uuid => "{" + Guid.NewGuid() + "}";
    public NodeType NodeType;
    
    public int X = 0;
    public int Y = 0;

    public string ColorSpaceName = "RGBA";
    public string CompositeOp = "normal";
    public int Opacity = 255;
    public bool Visible = true;
    public bool Locked;
    public bool Collapsed;
    public bool ColorLabel;
    public bool OnionSkin; // FileLayer not include
    public bool InTimeline;
    public string ChannelLockFlags = "1111"; // Not locked Layer
    
    private int _layerCount = 1;
}

public enum NodeType
{
    PaintLayer,
    FileLayer
}
