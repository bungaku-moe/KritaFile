namespace Kra.Layers;

public class FileLayer : BaseLayer
{
    public string Source = string.Empty;
    public bool Scale;
    public ScalingMethod ScalingMethod;
    public ScalingFilter ScalingFilter;
}

public enum ScalingMethod
{
    ImageToPpi,
    None
}

public enum ScalingFilter
{
    Bicubic
}
