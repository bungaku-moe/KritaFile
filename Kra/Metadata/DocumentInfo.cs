using System.Xml.Linq;

namespace Kra.Metadata;

/// <summary>
/// Document Info. Contains the metadata about the file such as Author, etc.
/// </summary>
public sealed class DocumentInfo
{
    private static readonly XNamespace Ns =
        "http://www.calligra.org/DTD/document-info";

    public About About = new();
    public Author Author = new();
    
    public string ToXml()
    {
        var doc =
            new XDocument(
                new XDeclaration("1.0", "UTF-8", null),
                new XDocumentType(
                    "document-info",
                    "-//KDE//DTD document-info 1.1//EN",
                    "http://www.calligra.org/DTD/document-info-1.1.dtd",
                    null
                ),
                new XElement(
                    Ns + "document-info",
                    // new XAttribute(XNamespace.Xmlns + "", Ns),
                    new XElement(Ns + "about",
                        new XElement(Ns + "title", About.Title),
                        new XElement(Ns + "description", About.Description),
                        new XElement(Ns + "subject", About.Subject),
                        new XElement(Ns + "abstract", new XCData(About.Abstract)),
                        new XElement(Ns + "keyword", About.Keyword),
                        new XElement(Ns + "initial-creator", About.InitialCreator),
                        new XElement(Ns + "editing-cycles", About.EditingCycles),
                        new XElement(Ns + "editing-time", About.EditingTime),
                        new XElement(Ns + "date", About.Date.ToString("s")),
                        new XElement(Ns + "creation-date", About.CreationDate.ToString("s")),
                        new XElement(Ns + "language", About.Language),
                        new XElement(Ns + "license", About.License)
                    ),
                    new XElement(Ns + "author",
                        new XElement(Ns + "full-name", Author.FullName),
                        new XElement(Ns + "creator-first-name", Author.CreatorFirstName),
                        new XElement(Ns + "creator-last-name", Author.CreatorLastName),
                        new XElement(Ns + "initial", Author.Initial),
                        new XElement(Ns + "author-title", Author.AuthorTitle),
                        new XElement(Ns + "position", Author.Position),
                        new XElement(Ns + "company", Author.Company)
                    )
                )
            );

        return doc.ToString(SaveOptions.None);
    }
}

public struct About()
{
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Subject { get; set; } = "";
    public string Abstract { get; set; } = "";
    public string Keyword { get; set; } = "";
    public string InitialCreator { get; set; } = "Unknown";
    public string EditingCycles { get; set; } = "";
    public string EditingTime { get; set; } = "";
    public DateTime Date { get; set; } = DateTime.UtcNow.Date;
    public DateTime CreationDate { get; set; } = DateTime.UtcNow.Date;
    public string Language { get; set; } = "English";
    public string License { get; set; } = "";
}

public struct Author()
{
    public string FullName { get; set; } = "";
    public string CreatorFirstName  { get; set; } = "";
    public string CreatorLastName  { get; set; } = "";
    public string Initial { get; set; } = "";
    public string AuthorTitle { get; set; } = "";
    public string Position { get; set; } = "";
    public string Company { get; set; } = "";
}