// Title: Extract Publisher Keywords Metadata to Text Report
// Description: Demonstrates loading a Publisher (.pub) file using Aspose.PUB, reading the Keywords metadata from the document's SummaryInfo, and writing the result to a plain‑text report file.
// Category-Description: This example belongs to the Aspose.PUB metadata extraction category, showcasing how to work with core API classes such as PubFactory, IPubParser, and Document to access document properties. Typical use cases include generating reports, auditing document information, or integrating metadata into downstream processes. Developers often need to retrieve fields like Title, Author, and Keywords from Publisher files for content management or compliance purposes.
// Prompt: Load a Publisher document, read the Keywords metadata, and write it to a text report.
// Tags: publisher, metadata, keywords, text report, aspose.pub, extraction

using System;
using System.IO;
using Aspose.Pub;

namespace PubKeywordsReport
{
    /// <summary>
    /// Demonstrates extracting the Keywords metadata from a Publisher document and writing it to a text file.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Entry point of the application. Loads a .pub file, reads its Keywords metadata, and creates a report.
        /// </summary>
        /// <param name="args">Command‑line arguments (not used).</param>
        static void Main(string[] args)
        {
            // Define input and output file paths.
            string inputPath = "sample.pub";
            string outputPath = "keywords_report.txt";

            try
            {
                // Create a parser for the Publisher document.
                IPubParser parser = PubFactory.CreateParser(inputPath);
                // Parse the document to obtain a Document object.
                Document document = parser.Parse();

                // Retrieve the Keywords metadata; use empty string if not present.
                string keywords = document.SummaryInfo?.Keywords ?? string.Empty;

                // Write the Keywords to the output text report.
                using (StreamWriter writer = new StreamWriter(outputPath))
                {
                    writer.WriteLine("Keywords: " + keywords);
                }
            }
            catch (IOException ex)
            {
                // Handle file‑related errors (e.g., missing input file).
                Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
                Environment.Exit(1);
            }
        }
    }
}