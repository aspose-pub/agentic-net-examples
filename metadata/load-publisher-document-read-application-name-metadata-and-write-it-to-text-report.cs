// Title: Read Publisher Document Application Name and Generate Text Report
// Description: Demonstrates loading a .pub file with Aspose.PUB, extracting the Application Name from the document's summary information, and writing it to a simple text file.
// Category-Description: This example belongs to the Aspose.PUB document processing category, showcasing how to use the PubFactory, IPubParser, and Document classes to read metadata from Publisher files. Typical use cases include extracting document properties for reporting, auditing, or migration tasks. Developers working with Publisher documents often need to retrieve summary information such as author, title, or application name and output it in various formats.
// Prompt: Load a Publisher document, read the Application Name metadata, and write it to a text report.
// Tags: publisher, metadata, text report, aspose.pub, document parsing

using System;
using System.IO;
using Aspose.Pub;

/// <summary>
/// Example program that loads a Publisher (.pub) file, reads the Application Name
/// from its summary information, and writes the value to a text report.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input Publisher file and output report paths.
        string inputPath = "sample.pub";
        string reportPath = "report.txt";

        Document document;

        // Attempt to create a parser for the input file and parse the document.
        try
        {
            IPubParser parser = PubFactory.CreateParser(inputPath);
            document = parser.Parse();
        }
        catch (IOException ex)
        {
            // Handle missing or inaccessible input file.
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
            return;
        }

        // Retrieve the Application Name from the document's summary info; use "N/A" if not present.
        string appName = document.SummaryInfo.AppName ?? "N/A";

        // Write the extracted Application Name to the report file.
        try
        {
            File.WriteAllText(reportPath, $"Application Name: {appName}");
        }
        catch (Exception ex)
        {
            // Handle any errors that occur while writing the report.
            Console.WriteLine($"Failed to write report: {ex.Message}");
            Environment.Exit(1);
        }
    }
}