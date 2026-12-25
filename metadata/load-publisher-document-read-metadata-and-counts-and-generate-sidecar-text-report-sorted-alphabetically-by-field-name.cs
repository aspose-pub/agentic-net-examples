// Title: Generate Publisher metadata sidecar report
// Description: Demonstrates loading a Microsoft Publisher (.pub) file, reading its summary and document summary metadata, counting fields, fonts, and colors, and writing the information to a plain‑text sidecar report.
// Category-Description: This example belongs to the Aspose.PUB document‑processing category, illustrating how to use the PubFactory, IPubParser, and Document classes to extract core metadata from Publisher files. Typical scenarios include auditing document properties, creating searchable indexes, or generating sidecar files for downstream processing. Developers working with Publisher automation often need to read SummaryInfo, DocumentSummaryInfo, and resource collections such as fonts and colors.
// Prompt: Load a Publisher document, read metadata and counts, and generate a sidecar text report sorted alphabetically by field name.
// Tags: publisher, metadata, report, sidecar, aspose.pub, csharp, text-output

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pub;

/// <summary>
/// Demonstrates extracting metadata from a Publisher document and writing a sorted text report.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Loads the .pub file, gathers metadata, and creates a sidecar report.
    /// </summary>
    static void Main()
    {
        // Input Publisher file and output report paths
        string inputPath = "sample.pub";
        string reportPath = "report.txt";

        Document document;
        try
        {
            // Create a parser for the input file and parse the document
            IPubParser parser = PubFactory.CreateParser(inputPath);
            document = parser.Parse();
        }
        catch (IOException ex)
        {
            // Handle missing or inaccessible input file
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
            return;
        }

        // Dictionary to hold metadata key/value pairs
        var data = new Dictionary<string, string>();

        // Extract SummaryInfo properties
        var si = document.SummaryInfo;
        data["Author"] = si.Author ?? "";
        data["AppName"] = si.AppName ?? "";
        data["Comments"] = si.Comments ?? "";
        data["DocSecurity"] = si.DocSecurity.ToString();
        data["Keywords"] = si.Keywords ?? "";
        data["LastAuthor"] = si.LastAuthor ?? "";
        data["PageCount"] = si.PageCount.ToString();
        data["RevNumber"] = si.RevNumber ?? "";
        data["Subject"] = si.Subject ?? "";
        data["Template"] = si.Template ?? "";
        data["Title"] = si.Title ?? "";
        data["WordCount"] = si.WordCount.ToString();
        data["CharCount"] = si.CharCount.ToString();

        // Extract DocumentSummaryInfo properties
        var dsi = document.DocumentSummaryInfo;
        data["Category"] = dsi.Category ?? "";
        data["Company"] = dsi.Company ?? "";
        data["Language"] = dsi.Language ?? "";

        // Additional document counts
        data["FieldCount"] = document.FieldCount.ToString();

        // List of fonts used in the document
        data["FontNames"] = document.FontNames != null
            ? string.Join(", ", document.FontNames)
            : "";

        // List of colors used in the document
        data["Colors"] = document.Colors != null
            ? string.Join(", ", document.Colors)
            : "";

        // Sort the metadata keys alphabetically (case‑insensitive)
        var keys = new List<string>(data.Keys);
        keys.Sort(StringComparer.OrdinalIgnoreCase);

        // Write the sorted metadata to the sidecar text file
        using (var writer = new StreamWriter(reportPath))
        {
            foreach (var key in keys)
            {
                writer.WriteLine($"{key}: {data[key]}");
            }
        }

        // Inform the user that the report has been generated
        Console.WriteLine($"Report generated: {reportPath}");
    }
}