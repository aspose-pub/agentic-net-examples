// Title: Extract Publisher Document Comments to Text Report
// Description: Demonstrates loading a .pub file, retrieving its Comments metadata, and saving it as a plain‑text report.
// Category-Description: This example belongs to the Aspose.PUB document processing category, illustrating how to use the PubFactory, IPubParser, and Document classes to access summary information such as comments. Typical use cases include extracting metadata for indexing, auditing, or generating documentation. Developers working with Publisher files often need to read or export metadata without rendering the full document.
// Prompt: Load a Publisher document, read the Comments metadata, and write it to a text report.
// Tags: publisher, metadata, comments, text report, aspose.pub, document parsing

using System;
using System.IO;
using Aspose.Pub;

namespace PubCommentsReport
{
    /// <summary>
    /// Program that extracts the Comments metadata from a Publisher document and writes it to a text file.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Entry point. Loads the .pub file, extracts comments, and writes them to a report.
        /// </summary>
        /// <param name="args">Command‑line arguments (not used).</param>
        static void Main(string[] args)
        {
            // Define input and output file paths
            string inputPath = "example.pub";
            string outputPath = "CommentsReport.txt";

            Document document;
            try
            {
                // Create a parser for the Publisher file and parse it into a Document object
                IPubParser parser = PubFactory.CreateParser(inputPath);
                document = parser.Parse();
            }
            catch (IOException ex)
            {
                // Handle missing or inaccessible input file
                Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
                Environment.Exit(1);
                return;
            }

            // Retrieve the Comments metadata; use empty string if null
            string comments = document.SummaryInfo.Comments ?? string.Empty;

            try
            {
                // Write the comments to the specified text file
                File.WriteAllText(outputPath, comments);
                Console.WriteLine($"Comments written to {outputPath}");
            }
            catch (Exception ex)
            {
                // Handle any errors that occur during file writing
                Console.WriteLine($"Failed to write report: {ex.Message}");
                Environment.Exit(1);
            }
        }
    }
}