using System;
using System.IO;
using Aspose.Pub;

class Program
{
    static void Main()
    {
        string[] inputFiles = new string[]
        {
            "doc1.pub",
            "doc2.pub",
            "doc3.pub",
            "doc4.pub"
        };

        string outputFile = Path.GetFullPath("merged.docx");

        foreach (string input in inputFiles)
        {
            try
            {
                IPubParser parser = PubFactory.CreateParser(input);
                Document doc = parser.Parse();
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Input file not found or cannot be read: {input} ({ex.Message})");
                Environment.Exit(1);
            }
        }

        var collection = new PackageDocumentCollection();
        foreach (string input in inputFiles)
        {
            var item = new PackageFileItem(input, outputFile);
            collection.AddItem(item);
        }

        IPubPackageConverter packageConverter = PubFactory.CreatePubPackageConverter();
        PackageDocumentCollection result = packageConverter.ConvertToFormat(collection, true, PubExportFormats.Docx, PubDocumentType.File);

        Console.WriteLine($"Merged document created at: {outputFile}");
    }
}