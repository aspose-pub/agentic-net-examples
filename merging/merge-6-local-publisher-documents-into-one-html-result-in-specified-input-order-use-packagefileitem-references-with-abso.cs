// Title: Merge multiple Publisher files into a single HTML document
// Description: Demonstrates how to combine six local Aspose.Publisher documents into one HTML file using package conversion without creating an editable Publisher document.
// Category-Description: This example belongs to the Aspose.PUB package conversion category, illustrating the use of PubFactory, IPubPackageConverter, PackageDocumentCollection, and PackageFileItem to merge files. Typical scenarios include batch publishing, automated report generation, and consolidating multiple publications into a single web‑friendly output. Developers often need to preserve the original order and specify absolute output paths for each source file.
// Prompt: Merge 6 local Publisher documents into one HTML result in the specified input order. Use PackageFileItem references with absolute output paths in PackageDocumentCollection and call PubFactory.CreatePubPackageConverter().ConvertToFormat with mergeFiles=true, PubExportFormats.Html, and PubDocumentType.File; retain the returned merged file reference. Do not construct a merged editable Publisher Document.
// Tags: merge, html, aspose.pub, packageconverter, packagefileitem, publisher

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Example program that merges several Publisher documents into a single HTML file
/// using Aspose.PUB's package conversion API.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Builds a collection of source files, configures temporary output paths,
    /// runs the package converter with merge enabled, and reports the location of the merged HTML.
    /// </summary>
    static void Main()
    {
        // Define the input Publisher files in the required order.
        string[] inputFiles = new string[]
        {
            "doc1.pub",
            "doc2.pub",
            "doc3.pub",
            "doc4.pub",
            "doc5.pub",
            "doc6.pub"
        };

        // Prepare the output folder and the final merged HTML path.
        string outputFolder = Path.GetFullPath("output");
        Directory.CreateDirectory(outputFolder);
        string mergedOutputPath = Path.Combine(outputFolder, "merged.html");

        // Create a collection that will hold PackageFileItem entries.
        var collection = new PackageDocumentCollection();

        // Iterate over each input file, verify it can be parsed, and add it to the collection.
        for (int i = 0; i < inputFiles.Length; i++)
        {
            string inputPath = inputFiles[i];
            try
            {
                // Validate that the file can be parsed by Aspose.PUB.
                IPubParser parser = PubFactory.CreateParser(inputPath);
                Document doc = parser.Parse();
            }
            catch (IOException ex)
            {
                // Report missing file and abort execution.
                Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
                Environment.Exit(1);
            }

            // Define a temporary HTML output for the current source file.
            string tempOutput = Path.Combine(outputFolder, $"temp_{i + 1}.html");

            // Add the source file and its corresponding output path to the collection.
            collection.AddItem(new PackageFileItem(inputPath, tempOutput));
        }

        // Create the package converter and perform the merge operation.
        IPubPackageConverter packageConverter = PubFactory.CreatePubPackageConverter();
        PackageDocumentCollection result = packageConverter.ConvertToFormat(
            collection,
            true,                     // mergeFiles = true
            PubExportFormats.Html,    // target format
            PubDocumentType.File);    // source type

        // Output the result of the merge operation.
        if (result != null && result.ItemsCount > 0)
        {
            var mergedItem = result[0];
            Console.WriteLine($"Merged HTML file created at: {mergedItem.OutputFileName}");
        }
        else
        {
            Console.WriteLine("Merging failed: no result returned.");
        }
    }
}