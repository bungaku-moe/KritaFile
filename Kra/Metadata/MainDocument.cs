using System.Xml.Linq;

namespace Kra.Metadata;

/// <summary>
/// The main part of the document. You can add layers, etc.
/// </summary>
public sealed class MainDocument
{
    private static readonly XNamespace Ns =
        "http://www.calligra.org/DTD/krita";

    private int _layerIndex = 1;

    public Document Document = new();
    public Image Image = new();

    public MainDocument()
    {
        Image.Layers = new XElement(Ns + "layers");
    }

    /// <summary>
    /// Add a paint layer.
    /// </summary>
    public XElement AddImageLayer(byte[] image)
    {
        string layerName = $"layer{_layerIndex++}";

        var layer =
            new XElement(Ns + "layer",
                new XAttribute("visible", "1"),
                new XAttribute("locked", "0"),
                new XAttribute("collapsed", "0"),
                new XAttribute("selected", "0"),
                new XAttribute("opacity", "255"),
                new XAttribute("x", "0"),
                new XAttribute("y", "0"),

                new XAttribute("name", layerName),
                new XAttribute("filename", layerName),
                new XAttribute("nodetype", "paintlayer"),
                new XAttribute("compositeop", "normal"),

                new XAttribute("colorspacename", "RGBA"),
                new XAttribute("channelflags", ""),
                new XAttribute("channellockflags", ""),
                new XAttribute("colorlabel", "0"),
                new XAttribute("intimeline", "0"),
                new XAttribute("onionskin", "0"),
                new XAttribute("uuid", $"{{{Guid.NewGuid()}}}")
            );

        Image.Layers.Add(layer);

        // NOTE:
        // You must later write image bytes to:
        // layers/{layerName}
        // This is handled in KraDocument, not here.

        return layer;
    }

    public XElement AddImageLayer(string imagePath)
        => AddImageLayer(File.ReadAllBytes(imagePath));

    public string ToXml()
    {
        var doc =
            new XDocument(
                new XDeclaration("1.0", "UTF-8", null),
                new XDocumentType(
                    "DOC",
                    "-//KDE//DTD krita 2.0//EN",
                    "http://www.calligra.org/DTD/krita-2.0.dtd",
                    null
                ),
                new XElement(
                    Ns + "DOC",
                    new XAttribute("kritaVersion", Document.KritaVersion),
                    new XAttribute("syntaxVersion", Document.SyntaxVersion),
                    new XAttribute("editor", Document.Editor),

                    // force default namespace (no prefixes)
                    // new XAttribute(XNamespace.Xmlns + "", Ns),

                    new XElement(
                        Ns + "IMAGE",
                        new XAttribute("name", Image.Name),
                        new XAttribute("description", Image.Description),
                        new XAttribute("x-res", Image.XResolution),
                        new XAttribute("y-res", Image.YResolution),
                        new XAttribute("width", Image.Width),
                        new XAttribute("height", Image.Height),
                        new XAttribute("mime", Image.Mime),
                        new XAttribute("colorspacename", Image.ColorSpaceName),
                        new XAttribute("profile", Image.Profile),

                        Image.Layers
                    )
                )
            );

        return doc.ToString(SaveOptions.None);
    }
}

public struct Document()
{
    public string KritaVersion = "5.2.13";
    public string SyntaxVersion = "2.0";
    public string Editor => "Krita";
}

public struct Image()
{
    public string Name = "Unnamed";
    public string Description = "";
    public float XResolution = 96f;
    public float YResolution = 96f;
    public int Width = 1024;
    public int Height = 1024;
    public string Mime => "application/x-kra";
    public string ColorSpaceName = "RGBA";
    public string Profile = "sRGB-elle-V2-srgbtrc.icc";

    public XElement Layers;
}
