// Title: Merge multiple Publisher documents into a single PDF
// Description: Demonstrates merging two local Publisher (.pub) files into one PDF using Aspose.PUB package conversion.
// Category-Description: This example belongs to the Aspose.PUB package conversion category, illustrating how to combine several Publisher documents into a single output file. It showcases the PubFactory, IPubPackageConverter, PackageDocumentCollection, and PackageFileItem classes, which are commonly used for batch processing, merging, and format conversion of Publisher assets. Developers frequently need to automate creation of combined PDFs from multiple source files without editing the original Publisher documents.
// Prompt: Merge 2 local Publisher documents into one PDF result in the specified input order. Use PackageFileItem references with absolute output paths in PackageDocumentCollection and call PubFactory.CreatePubPackageConverter().ConvertToFormat with mergeFiles=true, PubExportFormats.Pdf, and PubDocumentType.File; retain the returned merged file reference. Do not construct a merged editable Publisher Document.
// Tags: merge, pdf, publisher, aspose.pub, package-conversion, file

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Example program that merges two Publisher files into a single PDF using Aspose.PUB package conversion.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Validates input files, builds a package collection, merges and converts to PDF, and reports the result.
    /// </summary>
    static void Main()
    {
        // Input Publisher files (relative to the executable directory)
        string inputPath1 = "doc1.pub";
        string inputPath2 = "doc2.pub";

        // Absolute path for the merged PDF output
        string outputPath = Path.GetFullPath("merged.pdf");

        // ------------------------------------------------------------
        // Validate first input file – ensures the file exists and is parsable
        // ------------------------------------------------------------
        try
        {
            IPubParser parser1 = PubFactory.CreateParser(inputPath1);
            Document _ = parser1.Parse();
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Input file not found: {inputPath1} ({ex.Message})");
            Environment.Exit(1);
        }

        // ------------------------------------------------------------
        // Validate second input file – same validation as above
        // ------------------------------------------------------------
        try
        {
            IPubParser parser2 = PubFactory.CreateParser(inputPath2);
            Document _ = parser2.Parse();
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Input file not found: {inputPath2} ({ex.Message})");
            Environment.Exit(1);
        }

        // ------------------------------------------------------------
        // Build a package collection with absolute output paths for each source file
        // ------------------------------------------------------------
        var collection = new PackageDocumentCollection();
        collection.AddItem(new PackageFileItem(inputPath1, outputPath));
        collection.AddItem(new PackageFileItem(inputPath2, outputPath));

        // ------------------------------------------------------------
        // Perform merge and conversion to PDF
        // ------------------------------------------------------------
        IPubPackageConverter converter = PubFactory.CreatePubPackageConverter();
        PackageDocumentCollection result = converter.ConvertToFormat(
            collection,
            true,                     // mergeFiles = true
            PubExportFormats.Pdf,    // target format
            PubDocumentType.File);   // source type

        // ------------------------------------------------------------
        // Report the location of the merged PDF, if creation succeeded
        // ------------------------------------------------------------
        if (result.ItemsCount > 0)
        {
            var mergedItem = result[0];
            Console.WriteLine($"Merged PDF created at: {mergedItem.OutputFileName}");
        }
        else
        {
            Console.WriteLine("No merged file was created.");
        }
    }
}