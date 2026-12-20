// Title: Merge multiple Publisher documents into a single XPS file
// Description: This example merges three local Publisher (.pub) files into one XPS document using Aspose.Pub's package conversion API.
// Category-Description: The example belongs to the Aspose.PUB package operations category, illustrating how to work with PubFactory, IPubPackageConverter, PackageDocumentCollection, and PackageFileItem to combine several Publisher files. Typical scenarios include creating a single printable XPS from multiple source documents, batch processing, or preparing documents for archival. Developers often need to order inputs, validate files, and obtain a merged file reference without creating an editable Publisher document.
// Prompt: Merge 3 local Publisher documents into one XPS result in the specified input order. Order subfolder inputs by their relative paths using ordinal comparison before adding them. Use PackageFileItem references with absolute output paths in PackageDocumentCollection and call PubFactory.CreatePubPackageConverter().ConvertToFormat with mergeFiles=true, PubExportFormats.Xps, and PubDocumentType.File; retain the returned merged file reference. Do not construct a merged editable Publisher Document.
// Tags: merge, xps, publisher, aspose.pub, package-conversion, file

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Demonstrates merging multiple Publisher documents into a single XPS file using Aspose.Pub.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Validates input files, prepares a package collection, merges them, and writes the XPS output.
    /// </summary>
    static void Main()
    {
        // Define relative paths for the source Publisher files
        string[] inputPaths = new string[]
        {
            "Doc1.pub",
            "Subfolder/Doc2.pub",
            "Doc3.pub"
        };

        // Sort the input paths alphabetically using ordinal comparison to enforce the required order
        Array.Sort(inputPaths, StringComparer.Ordinal);

        // Resolve the absolute path for the merged XPS output file
        string outputPath = Path.GetFullPath("MergedResult.xps");

        // Validate each input file exists by attempting to parse it (no further processing needed)
        foreach (string inputPath in inputPaths)
        {
            try
            {
                IPubParser parser = PubFactory.CreateParser(inputPath);
                Document doc = parser.Parse();
                // The parsed document is not used; parsing ensures the file is a valid Publisher document
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
                Environment.Exit(1);
            }
        }

        // Build a collection of package items, each pointing to the same absolute output XPS file
        var collection = new PackageDocumentCollection();
        foreach (string inputPath in inputPaths)
        {
            var item = new PackageFileItem(inputPath, outputPath);
            collection.AddItem(item);
        }

        // Perform the merge and conversion to XPS using the package converter
        IPubPackageConverter packageConverter = PubFactory.CreatePubPackageConverter();
        PackageDocumentCollection result = packageConverter.ConvertToFormat(
            collection,
            mergeFiles: true,
            outputFormat: PubExportFormats.Xps,
            outputType: PubDocumentType.File);

        // Output the location of the merged XPS file if the operation succeeded
        if (result.ItemsCount > 0)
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