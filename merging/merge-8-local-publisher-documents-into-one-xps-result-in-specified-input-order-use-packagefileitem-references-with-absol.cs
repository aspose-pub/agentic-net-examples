// Title: Merge multiple Publisher documents into a single XPS file
// Description: Demonstrates merging eight local Publisher (.pub) files into one XPS document using Aspose.PUB package conversion API.
// Category-Description: This example belongs to the Aspose.PUB package conversion category, illustrating how to use PackageDocumentCollection, PackageFileItem, and PubFactory.CreatePubPackageConverter to merge multiple Publisher files into a single output format such as XPS. Typical use cases include batch processing of Publisher documents for archival or distribution, where developers need to combine several files without creating an intermediate editable Publisher document.
// Prompt: Merge 8 local Publisher documents into one XPS result in the specified input order. Use PackageFileItem references with absolute output paths in PackageDocumentCollection and call PubFactory.CreatePubPackageConverter().ConvertToFormat with mergeFiles=true, PubExportFormats.Xps, and PubDocumentType.File; retain the returned merged file reference. Do not construct a merged editable Publisher Document.
// Tags: merge, xps, publisher, aspose.pub, package-conversion, batch-processing

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Example program that merges several Publisher files into a single XPS document
/// using the Aspose.PUB package conversion API.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Builds a <see cref="PackageDocumentCollection"/> from eight input files,
    /// merges them, and converts the result to XPS.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Define the input Publisher files in the required merge order.
        // --------------------------------------------------------------------
        string[] inputFiles = new string[]
        {
            "doc1.pub",
            "doc2.pub",
            "doc3.pub",
            "doc4.pub",
            "doc5.pub",
            "doc6.pub",
            "doc7.pub",
            "doc8.pub"
        };

        // --------------------------------------------------------------------
        // Determine the absolute path for the merged XPS output and ensure
        // the target directory exists.
        // --------------------------------------------------------------------
        string outputFile = Path.GetFullPath("merged.xps");
        string outputDir = Path.GetDirectoryName(outputFile);
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // --------------------------------------------------------------------
        // Verify that each input file exists before proceeding.
        // --------------------------------------------------------------------
        foreach (string input in inputFiles)
        {
            if (!File.Exists(input))
            {
                Console.WriteLine($"Input file not found: {input}");
                Environment.Exit(1);
            }
        }

        // --------------------------------------------------------------------
        // Build the package document collection, associating each source file
        // with the same output path (the merged XPS file).
        // --------------------------------------------------------------------
        var collection = new PackageDocumentCollection();
        foreach (string input in inputFiles)
        {
            var item = new PackageFileItem(Path.GetFullPath(input), outputFile);
            collection.AddItem(item);
        }

        // --------------------------------------------------------------------
        // Perform the merge and conversion to XPS.
        // --------------------------------------------------------------------
        var packageConverter = PubFactory.CreatePubPackageConverter();
        PackageDocumentCollection result = packageConverter.ConvertToFormat(
            collection,
            true,                       // mergeFiles = true
            PubExportFormats.Xps,       // target format
            PubDocumentType.File);      // source type

        // --------------------------------------------------------------------
        // Report the outcome to the console.
        // --------------------------------------------------------------------
        if (result != null && result.ItemsCount > 0)
        {
            var mergedItem = result[0];
            Console.WriteLine($"Merged XPS file created at: {mergedItem.OutputFileName}");
        }
        else
        {
            Console.WriteLine("Merging failed: no result returned.");
        }
    }
}