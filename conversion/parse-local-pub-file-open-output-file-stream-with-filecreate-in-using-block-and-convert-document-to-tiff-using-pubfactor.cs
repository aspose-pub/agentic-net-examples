using System;
using System.IO;
using Aspose.Pub;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.pub";
        string outputPath = "output.tiff";

        try
        {
            IPubParser parser = PubFactory.CreateParser(inputPath);
            Document document = parser.Parse();

            using (FileStream outStream = File.Create(outputPath))
            {
                IPubConverter converter = PubFactory.CreatePubConverter();
                converter.ConvertToFormat(document, outputPath, PubExportFormats.Tiff);
            }
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Input file not found: {inputPath} ({ex.Message})");
            Environment.Exit(1);
        }
    }
}