// Title: Merge two Publisher documents into a single PDF using Aspose.PUB package converter
// Description: Demonstrates how to combine two local Publisher (.pub) files into one PDF file while preserving a specific input order.
// Category-Description: This example belongs to the Aspose.PUB package conversion category, illustrating the use of PackageDocumentCollection, PackageFileItem, and PubFactory.CreatePubPackageConverter() to merge and export Publisher documents. Typical scenarios include batch processing of Publisher assets, automated report generation, and server‑side document publishing where developers need to combine multiple source files into a single output format such as PDF.
/// Prompt: Merge 2 local Publisher documents into one PDF result in the specified input order. Read inputs from different directories using Path.Combine. Use PackageFileItem references with absolute output paths in PackageDocumentCollection and call PubFactory.CreatePubPackageConverter().ConvertToFormat with mergeFiles=true, PubExportFormats.Pdf, and PubDocumentType.File; retain the returned merged file reference. Do not construct a merged editable Publisher Document.
/// Tags: merge, pdf, aspose.pub, packageconverter, packagefileitem, pubfactory

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Example program that merges two Publisher documents into a single PDF file
/// using Aspose.PUB's package conversion API.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Performs file validation, prepares the
    /// package collection, executes the merge, and reports the result.
    /// </summary>
    static void Main()
    {
        // ------------------------------------------------------------
        // Define input file paths located in different directories
        // ------------------------------------------------------------
        string inputPath1 = Path.Combine("InputDir1", "doc1.pub");
        string inputPath2 = Path.Combine("InputDir2", "doc2.pub");

        // ------------------------------------------------------------
        // Define absolute output path for the merged PDF
        // ------------------------------------------------------------
        string outputPath = Path.Combine("OutputDir", "merged.pdf");
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        // ------------------------------------------------------------
        // Verify that both input files exist before proceeding
        // ------------------------------------------------------------
        if (!File.Exists(inputPath1))
        {
            Console.WriteLine($"Input file not found: {inputPath1}");
            Environment.Exit(1);
        }

        if (!File.Exists(inputPath2))
        {
            Console.WriteLine($"Input file not found: {inputPath2}");
            Environment.Exit(1);
        }

        // ------------------------------------------------------------
        // Build a collection of package items, each referencing the same
        // output path (the converter will merge them in the order added)
        // ------------------------------------------------------------
        var collection = new PackageDocumentCollection();
        collection.AddItem(new PackageFileItem(inputPath1, outputPath));
        collection.AddItem(new PackageFileItem(inputPath2, outputPath));

        // ------------------------------------------------------------
        // Create the package converter and perform the merge + PDF export
        // ------------------------------------------------------------
        IPubPackageConverter converter = PubFactory.CreatePubPackageConverter();
        PackageDocumentCollection result = converter.ConvertToFormat(
            collection,
            true,                       // mergeFiles = true
            PubExportFormats.Pdf,       // target format
            PubDocumentType.File);      // source type

        // ------------------------------------------------------------
        // Output the location of the generated PDF or report failure
        // ------------------------------------------------------------
        if (result != null && result.ItemsCount > 0)
        {
            var mergedItem = result[0];
            Console.WriteLine($"Merged PDF created at: {mergedItem.OutputFileName}");
        }
        else
        {
            Console.WriteLine("Merging failed: no result returned.");
        }
    }
}