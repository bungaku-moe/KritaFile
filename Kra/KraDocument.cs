using Kra.Metadata;
using System.IO;
using System.IO.Compression;
using System.Text;

namespace Kra;

public sealed class KraDocument : IDisposable
{
    private readonly MemoryStream _memoryStream;
    private readonly ZipArchive _zip;

    public DocumentInfo DocumentInfo = new();
    public MainDocument MainDocument = new();
    public string Mime => "application/x-krita";

    // public Image? MergedImage { get; set; }
    // public Image? Preview { get; set; }

    private static readonly Encoding Utf8NoBom =
        new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

    public KraDocument()
    {
        _memoryStream = new MemoryStream();
        _zip = new ZipArchive(
            _memoryStream,
            ZipArchiveMode.Create,
            leaveOpen: true
        );

        AddEntry(
            "mimetype",
            Mime,
            CompressionLevel.NoCompression
        );
    }

    /// <summary>
    /// Save file to <paramref name="filePath"/>.
    /// </summary>
    /// <param name="filePath"></param>
    public void Save(string filePath)
    {

        // if (MergedImage != null)
        //     AddEntry("mergedimage.png", MergedImage.Data);
        //
        // if (Preview != null)
        //     AddEntry("preview.png", Preview.Data);
        
        AddEntry("documentinfo.xml", DocumentInfo.ToXml());
        AddEntry("maindoc.xml", MainDocument.ToXml());

        _zip.Dispose();
        File.WriteAllBytes(filePath, _memoryStream.ToArray());
    }

    private void AddEntry(
        string path,
        string content,
        CompressionLevel compression = CompressionLevel.Optimal
    )
    {
        var entry = _zip.CreateEntry(path, compression);
        using var stream = entry.Open();
        using var writer = new StreamWriter(stream, Utf8NoBom);
        writer.Write(content);
    }

    private void AddEntry(
        string path,
        byte[] data,
        CompressionLevel compression = CompressionLevel.Optimal
    )
    {
        var entry = _zip.CreateEntry(path, compression);
        using var stream = entry.Open();
        stream.Write(data, 0, data.Length);
    }

    public void Dispose()
    {
        _zip.Dispose();
        _memoryStream.Dispose();
    }
}
