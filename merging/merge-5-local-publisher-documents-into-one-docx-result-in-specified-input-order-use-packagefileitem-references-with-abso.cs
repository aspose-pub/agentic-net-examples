// Title: Merge multiple Publisher files into a single DOCX document
// Description: Demonstrates merging five local Publisher (.pub) files into one DOCX file using Aspose.Pub's package conversion API.
// Category-Description: This example belongs to the Aspose.PUB package conversion category, illustrating how to combine several Publisher documents without creating an intermediate editable Publisher file. It showcases the use of PackageDocumentCollection, PackageFileItem, PubFactory, IPubPackageConverter, PubExportFormats, and PubDocumentType—common APIs for batch processing, merging, and format conversion tasks that developers frequently need when automating document workflows.
// Prompt: Merge 5 local Publisher documents into one DOCX result in the specified input order. Use PackageFileItem references with absolute output paths in PackageDocumentCollection and call PubFactory.CreatePubPackageConverter().ConvertToFormat with mergeFiles=true, PubExportFormats.Docx, and PubDocumentType.File; retain the returned merged file reference. Do not construct a merged editable Publisher Document.
// Tags: merge, publisher, docx, aspose.pub, packageconversion, batch, file

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Example program that merges multiple Publisher (.pub) files into a single DOCX document
/// using the Aspose.Pub package conversion API.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Performs the merge operation and writes the result to disk.
    /// </summary>
    static void Main()
    {
        // Define the input Publisher files in the desired merge order.
        string[] inputFiles = { "doc1.pub", "doc2.pub", "doc3.pub", "doc4.pub", "doc5.pub" };
        // Define the name of the merged output DOCX file.
        string outputFile = "merged.docx";

        // Resolve the absolute path for the output file.
        string outputPath = Path.GetFullPath(outputFile);
        // Create a collection that will hold references to the source files.
        var collection = new PackageDocumentCollection();

        // Iterate over each input file, validate its existence, and add it to the collection.
        foreach (string file in inputFiles)
        {
            // Resolve the absolute path for the current input file.
            string inputPath = Path.GetFullPath(file);
            // Verify that the file exists; abort if any file is missing.
            if (!File.Exists(inputPath))
            {
                Console.WriteLine($"Input file not found: {inputPath}");
                Environment.Exit(1);
            }

            // Add a PackageFileItem linking the source file to the desired output location.
            collection.AddItem(new PackageFileItem(inputPath, outputPath));
        }

        // Create a package converter instance via the factory.
        IPubPackageConverter converter = PubFactory.CreatePubPackageConverter();
        // Convert the collection to DOCX, merging the files into a single document.
        PackageDocumentCollection result = converter.ConvertToFormat(
            collection,
            true,                       // mergeFiles = true
            PubExportFormats.Docx,      // target format
            PubDocumentType.File);      // source type

        // Inform the user where the merged DOCX was created.
        Console.WriteLine($"Merged DOCX created at: {outputPath}");
    }
}