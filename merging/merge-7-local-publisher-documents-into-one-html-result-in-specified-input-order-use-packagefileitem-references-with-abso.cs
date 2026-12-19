// Title: Merge multiple Publisher documents into a single HTML file
// Description: Demonstrates merging seven local Publisher (.pub) files into one HTML document using Aspose.PUB package conversion.
// Category-Description: This example belongs to the Aspose.PUB package‑based operations collection. It showcases the use of PackageDocumentCollection, PackageFileItem, PubFactory, and IPubPackageConverter to batch‑process Publisher files. Typical scenarios include merging documents, bulk conversion to web‑friendly formats, and generating combined outputs without creating an intermediate editable Publisher document. Developers working with document automation, publishing pipelines, or content aggregation frequently rely on these APIs.
// Prompt: Merge 7 local Publisher documents into one HTML result in the specified input order. Use PackageFileItem references with absolute output paths in PackageDocumentCollection and call PubFactory.CreatePubPackageConverter().ConvertToFormat with mergeFiles=true, PubExportFormats.Html, and PubDocumentType.File; retain the returned merged file reference. Do not construct a merged editable Publisher Document.
// Tags: merge, html, aspose.pub, package, conversion, file, publisher

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Example program that merges several Publisher files into a single HTML document
/// using the Aspose.PUB package conversion API.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Prepares a collection of Publisher files, configures the converter,
    /// and writes the path of the merged HTML output.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Define the input Publisher files in the required order.
        // --------------------------------------------------------------------
        string[] inputFiles = new string[]
        {
            "doc1.pub",
            "doc2.pub",
            "doc3.pub",
            "doc4.pub",
            "doc5.pub",
            "doc6.pub",
            "doc7.pub"
        };

        // --------------------------------------------------------------------
        // Create a package collection that will hold each file together with
        // its corresponding temporary HTML output path.
        // --------------------------------------------------------------------
        var packageCollection = new PackageDocumentCollection();

        // Add each input file to the collection with an absolute output path.
        for (int i = 0; i < inputFiles.Length; i++)
        {
            string inputPath = Path.GetFullPath(inputFiles[i]);
            string tempOutputPath = Path.GetFullPath($"temp_output_{i + 1}.html");
            var item = new PackageFileItem(inputPath, tempOutputPath);
            packageCollection.AddItem(item);
        }

        // --------------------------------------------------------------------
        // Obtain a package converter capable of merging and exporting to HTML.
        // --------------------------------------------------------------------
        IPubPackageConverter converter = PubFactory.CreatePubPackageConverter();

        PackageDocumentCollection resultCollection;
        try
        {
            // Perform the conversion with merging enabled.
            resultCollection = converter.ConvertToFormat(
                packageCollection,
                mergeFiles: true,
                outputFormat: PubExportFormats.Html,
                outputType: PubDocumentType.File);
        }
        catch (IOException ex)
        {
            // Report conversion errors and terminate the program.
            Console.WriteLine($"Conversion failed: {ex.Message}");
            Environment.Exit(1);
            return;
        }

        // --------------------------------------------------------------------
        // Retrieve and display the path of the merged HTML file, if produced.
        // --------------------------------------------------------------------
        if (resultCollection.ItemsCount > 0)
        {
            var mergedItem = resultCollection[0];
            Console.WriteLine($"Merged HTML file created at: {mergedItem.OutputFileName}");
        }
        else
        {
            Console.WriteLine("No merged output was produced.");
        }
    }
}