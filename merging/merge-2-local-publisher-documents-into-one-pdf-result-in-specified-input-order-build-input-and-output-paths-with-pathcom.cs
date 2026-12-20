// Title: Merge multiple Publisher files into a single PDF
// Description: Demonstrates merging two local Publisher (.pub) documents into one PDF file using Aspose.PUB package conversion.
// Category-Description: This example belongs to the Aspose.PUB package conversion category, illustrating how to combine several Publisher documents into a single output format. It showcases key API classes such as PubFactory, IPubParser, Document, PackageDocumentCollection, PackageFileItem, IPubPackageConverter, PubExportFormats, and PubDocumentType. Typical use cases include batch merging, automated publishing pipelines, and generating consolidated PDFs from multiple source files.
// Prompt: Merge 2 local Publisher documents into one PDF result in the specified input order. Build input and output paths with Path.Combine. Use PackageFileItem references with absolute output paths in PackageDocumentCollection and call PubFactory.CreatePubPackageConverter().ConvertToFormat with mergeFiles=true, PubExportFormats.Pdf, and PubDocumentType.File; retain the returned merged file reference. Do not construct a merged editable Publisher Document.
// Tags: merge, pdf, publisher, aspose.pub, package-conversion, file, conversion

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Provides an entry point that merges two Publisher documents into a single PDF file
/// using Aspose.PUB's package conversion API.
/// </summary>
class Program
{
    /// <summary>
    /// Executes the merge and conversion process.
    /// </summary>
    static void Main()
    {
        // Determine the base directory for input and output files
        string baseDir = Directory.GetCurrentDirectory();

        // Build absolute paths for the two source Publisher files and the target PDF
        string inputPath1 = Path.Combine(baseDir, "doc1.pub");
        string inputPath2 = Path.Combine(baseDir, "doc2.pub");
        string outputPath = Path.Combine(baseDir, "merged.pdf");

        // Verify that the first input file exists and can be parsed
        try
        {
            IPubParser parser1 = PubFactory.CreateParser(inputPath1);
            Document doc1 = parser1.Parse();
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Input file not found: {inputPath1} ({ex.Message})");
            Environment.Exit(1);
        }

        // Verify that the second input file exists and can be parsed
        try
        {
            IPubParser parser2 = PubFactory.CreateParser(inputPath2);
            Document doc2 = parser2.Parse();
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Input file not found: {inputPath2} ({ex.Message})");
            Environment.Exit(1);
        }

        // Prepare a collection that references each source file and the common output path
        var collection = new PackageDocumentCollection();
        collection.AddItem(new PackageFileItem(inputPath1, outputPath));
        collection.AddItem(new PackageFileItem(inputPath2, outputPath));

        // Create a package converter and merge the files while converting to PDF
        IPubPackageConverter packageConverter = PubFactory.CreatePubPackageConverter();
        PackageDocumentCollection mergedResult = packageConverter.ConvertToFormat(
            collection,
            true,                         // mergeFiles = true
            PubExportFormats.Pdf,         // target format
            PubDocumentType.File          // source type
        );

        // mergedResult holds references to the generated PDF; report its location
        Console.WriteLine($"Merged PDF created at: {outputPath}");
    }
}