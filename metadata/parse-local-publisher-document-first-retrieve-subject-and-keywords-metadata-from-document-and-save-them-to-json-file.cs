// Title: Extract Publisher document Subject and Keywords metadata to JSON
// Description: Demonstrates how to parse a local Microsoft Publisher (.pub) file using Aspose.PUB, retrieve its Subject and Keywords metadata, and save the information as a formatted JSON file.
// Category-Description: This example belongs to the Aspose.PUB document processing category, illustrating common tasks such as opening a Publisher file, accessing its SummaryInfo properties, and exporting metadata. Key API classes include PubFactory, IPubParser, Document, and SummaryInfo. Developers often need to extract document properties for indexing, search, or migration purposes.
// Prompt: Parse a local Publisher document first. Retrieve Subject and Keywords metadata from the Document and save them to a JSON file.
// Tags: metadata extraction, json, aspose.pub, publisher, csharp

using System;
using System.IO;
using System.Text.Json;
using Aspose.Pub;

namespace PubMetadataExtractor
{
    /// <summary>
    /// Program that extracts Subject and Keywords metadata from a Publisher document and writes them to a JSON file.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Entry point of the application.
        /// </summary>
        /// <param name="args">Command‑line arguments (not used).</param>
        static void Main(string[] args)
        {
            // Define input Publisher file and output JSON file paths.
            string inputPath = "document.pub";
            string outputPath = "metadata.json";

            Document document = null;

            try
            {
                // Create a parser for the specified Publisher file.
                IPubParser parser = PubFactory.CreateParser(inputPath);
                // Parse the file into a Document object.
                document = parser.Parse();
            }
            catch (IOException ex)
            {
                // Handle missing or inaccessible input file.
                Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
                Environment.Exit(1);
            }

            // Retrieve Subject and Keywords from the document's summary information.
            string subject = document!.SummaryInfo.Subject;
            string keywords = document.SummaryInfo.Keywords;

            // Prepare an anonymous object to hold the metadata.
            var metadata = new
            {
                Subject = subject,
                Keywords = keywords
            };

            // Serialize the metadata object to a formatted JSON string.
            string json = JsonSerializer.Serialize(metadata, new JsonSerializerOptions { WriteIndented = true });

            // Write the JSON string to the output file.
            using (var writer = new StreamWriter(outputPath))
            {
                writer.Write(json);
            }

            // Inform the user that the operation completed successfully.
            Console.WriteLine($"Metadata saved to {outputPath}");
        }
    }
}