// Title: Convert PUB eBooks to EPUB using Aspose.PUB
// Description: Demonstrates how to iterate through PUB files in a source folder, parse each with Aspose.PUB, and convert them to EPUB format, saving the results to an output directory.
// Category-Description: This example belongs to the Aspose.PUB e‑book processing category, showcasing common tasks such as parsing PUB documents and converting them to other formats. It utilizes key API classes like PubFactory, IPubParser, Document, IPubConverter, and PubExportFormats, which developers frequently employ for batch conversion, format migration, and content extraction scenarios.
// Prompt: Loop through PUB files in EbookSource, parse, and convert to EPUB via PubFactory.CreatePubConverter with PubExportFormats.Epub, saving to EpubFolder.
// Tags: pub, epub, conversion, aspose.pub, parser, converter

using System;
using System.IO;
using Aspose.Pub;

namespace PubToEpubConverter
{
    /// <summary>
    /// Provides a console application that converts all PUB files in a source directory to EPUB format.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Entry point of the application. Scans the input folder for PUB files, parses each file,
        /// converts it to EPUB using Aspose.PUB, and writes the output to the designated folder.
        /// </summary>
        /// <param name="args">Command‑line arguments (not used).</param>
        static void Main(string[] args)
        {
            // Define input and output folder names.
            const string ebookSource = "EbookSource";
            const string epubFolder = "EpubFolder";

            // Verify that the source folder exists; abort if it does not.
            if (!Directory.Exists(ebookSource))
            {
                Console.WriteLine($"Input folder not found: {ebookSource}");
                Environment.Exit(1);
            }

            // Ensure the output folder exists.
            Directory.CreateDirectory(epubFolder);

            // Retrieve all PUB files in the source folder (non‑recursive).
            string[] pubFiles = Directory.GetFiles(ebookSource, "*.pub", SearchOption.TopDirectoryOnly);

            // Process each PUB file individually.
            foreach (string pubPath in pubFiles)
            {
                try
                {
                    // Create a parser for the current PUB file and parse it into a Document object.
                    IPubParser parser = PubFactory.CreateParser(pubPath);
                    Document document = parser.Parse();

                    // Build the output EPUB file path using the original file name.
                    string fileNameWithoutExt = Path.GetFileNameWithoutExtension(pubPath);
                    string epubPath = Path.Combine(epubFolder, fileNameWithoutExt + ".epub");

                    // Create a converter and convert the Document to EPUB format.
                    IPubConverter converter = PubFactory.CreatePubConverter();
                    converter.ConvertToFormat(document, epubPath, PubExportFormats.Epub);
                }
                catch (IOException ex)
                {
                    // Log any I/O errors and terminate the program.
                    Console.WriteLine($"Error processing file: {pubPath} ({ex.Message})");
                    Environment.Exit(1);
                }
            }
        }
    }
}