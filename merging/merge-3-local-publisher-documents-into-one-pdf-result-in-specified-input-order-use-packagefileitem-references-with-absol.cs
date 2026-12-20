// Title: Merge multiple Publisher files into a single PDF
// Description: Demonstrates how to merge three local Aspose.Publisher (.pub) documents into one PDF using package conversion without creating an editable Publisher document.
// Category-Description: This example belongs to the Aspose.PUB package conversion category, illustrating the use of PubFactory, IPubPackageConverter, PackageDocumentCollection, and PackageFileItem to combine and convert multiple Publisher files. Typical use cases include batch processing of Publisher documents for archival or distribution, where developers need to merge files and output a single PDF. The snippet shows how to specify absolute input and output paths, enable merging, and retrieve the resulting file reference.
// Prompt: Merge 3 local Publisher documents into one PDF result in the specified input order. Use PackageFileItem references with absolute output paths in PackageDocumentCollection and call PubFactory.CreatePubPackageConverter().ConvertToFormat with mergeFiles=true, PubExportFormats.Pdf, and PubDocumentType.File; retain the returned merged file reference. Do not construct a merged editable Publisher Document.
// Tags: merge, pdf, publisher, aspose.pub, packageconversion, packagefileitem, ipubpackageconverter

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Demonstrates merging three Publisher documents into a single PDF using Aspose.PUB package conversion.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Builds a package collection, merges and converts the documents, and outputs the result path.
    /// </summary>
    static void Main()
    {
        // Resolve the base directory and define absolute input file paths
        string baseDir = Path.GetFullPath(".");
        string inputPath1 = Path.Combine(baseDir, "doc1.pub");
        string inputPath2 = Path.Combine(baseDir, "doc2.pub");
        string inputPath3 = Path.Combine(baseDir, "doc3.pub");

        // Define absolute output paths for individual conversions (required by PackageFileItem)
        string outputPath1 = Path.Combine(baseDir, "doc1_converted.pdf");
        string outputPath2 = Path.Combine(baseDir, "doc2_converted.pdf");
        string outputPath3 = Path.Combine(baseDir, "doc3_converted.pdf");

        // Create the package collection and add items in the required order
        var collection = new PackageDocumentCollection();
        collection.AddItem(new PackageFileItem(inputPath1, outputPath1));
        collection.AddItem(new PackageFileItem(inputPath2, outputPath2));
        collection.AddItem(new PackageFileItem(inputPath3, outputPath3));

        try
        {
            // Perform merge and conversion to a single PDF
            IPubPackageConverter converter = PubFactory.CreatePubPackageConverter();
            PackageDocumentCollection result = converter.ConvertToFormat(
                collection,
                true,                         // mergeFiles
                PubExportFormats.Pdf,
                PubDocumentType.File);

            // Retain and display the merged file reference
            if (result != null && result.ItemsCount > 0)
            {
                var mergedItem = result[0];
                Console.WriteLine($"Merged PDF created at: {mergedItem.OutputFileName}");
            }
            else
            {
                Console.WriteLine("No merged output was produced.");
            }
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Input file error: {ex.Message}");
            Environment.Exit(1);
        }
    }
}