// Title: Read Publisher document title metadata and generate a text report
// Description: Demonstrates loading a .pub file with Aspose.PUB, extracting the Title from its SummaryInfo, and writing it to a simple text file.
// Category-Description: This example belongs to the Aspose.PUB metadata extraction category, illustrating how to use PubFactory, IPubParser, and Document classes to access document properties such as Title, Author, and Subject. Typical use cases include generating reports, indexing documents, or migrating metadata to other systems. Developers working with Publisher files often need to read or modify these properties programmatically.
// Prompt: Load a Publisher document, read the Title metadata, and write it to a text report.
// Tags: publisher, metadata, title, report, aspose.pub, document, summaryinfo

using System;
using System.IO;
using Aspose.Pub;

namespace PubMetadataReport
{
    /// <summary>
    /// Program that extracts the Title metadata from a Publisher document and writes it to a text report.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Entry point. Loads the .pub file, retrieves the Title, and saves it to a report file.
        /// </summary>
        /// <param name="args">Command‑line arguments (not used).</param>
        static void Main(string[] args)
        {
            // Define input and output file paths
            string inputPath = "input.pub";
            string outputPath = "report.txt";

            Document document;
            try
            {
                // Create a parser for the Publisher file and parse it into a Document object
                IPubParser parser = PubFactory.CreateParser(inputPath);
                document = parser.Parse();
            }
            catch (IOException ex)
            {
                // Handle missing input file and exit with an error code
                Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
                Environment.Exit(1);
                return;
            }

            // Retrieve the Title metadata safely, defaulting to an empty string if unavailable
            string title = document.SummaryInfo?.Title ?? string.Empty;

            // Write the Title to the output text report
            using (StreamWriter writer = new StreamWriter(outputPath))
            {
                writer.WriteLine("Title: " + title);
            }
        }
    }
}