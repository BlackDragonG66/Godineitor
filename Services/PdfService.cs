using System;
using System.Collections.Generic;
using System.IO;
using PdfSharpCore.Pdf;
using PdfSharpCore.Pdf.IO;

namespace Godineitor.Services;

public sealed class PdfService
{
    public void Merge(IEnumerable<string> inputFiles, string outputFile)
    {
        if (string.IsNullOrWhiteSpace(outputFile))
        {
            throw new ArgumentException("Output file is required.", nameof(outputFile));
        }

        var outputDocument = new PdfDocument();
        foreach (var file in inputFiles)
        {
            if (string.IsNullOrWhiteSpace(file) || !File.Exists(file))
            {
                continue;
            }

            using var inputDocument = PdfReader.Open(file, PdfDocumentOpenMode.Import);
            for (var i = 0; i < inputDocument.PageCount; i++)
            {
                outputDocument.AddPage(inputDocument.Pages[i]);
            }
        }

        if (outputDocument.PageCount == 0)
        {
            throw new InvalidOperationException("No valid PDF pages to merge.");
        }

        outputDocument.Save(outputFile);
    }

    public int Split(string inputFile, string outputDirectory, int? startPage, int? endPage)
    {
        if (string.IsNullOrWhiteSpace(inputFile) || !File.Exists(inputFile))
        {
            throw new FileNotFoundException("Input PDF not found.", inputFile);
        }

        if (string.IsNullOrWhiteSpace(outputDirectory))
        {
            throw new ArgumentException("Output directory is required.", nameof(outputDirectory));
        }

        Directory.CreateDirectory(outputDirectory);
        using var inputDocument = PdfReader.Open(inputFile, PdfDocumentOpenMode.Import);
        var totalPages = inputDocument.PageCount;

        var from = Math.Max(1, startPage ?? 1);
        var to = Math.Min(endPage ?? totalPages, totalPages);

        if (from > to)
        {
            throw new InvalidOperationException("Invalid page range.");
        }

        var count = 0;
        for (var pageIndex = from; pageIndex <= to; pageIndex++)
        {
            var output = new PdfDocument();
            output.AddPage(inputDocument.Pages[pageIndex - 1]);
            var fileName = Path.Combine(outputDirectory, $"page-{pageIndex}.pdf");
            output.Save(fileName);
            count++;
        }

        return count;
    }

    public void Compress(string inputFile, string outputFile)
    {
        if (string.IsNullOrWhiteSpace(inputFile) || !File.Exists(inputFile))
        {
            throw new FileNotFoundException("Input PDF not found.", inputFile);
        }

        if (string.IsNullOrWhiteSpace(outputFile))
        {
            throw new ArgumentException("Output file is required.", nameof(outputFile));
        }

        using var inputDocument = PdfReader.Open(inputFile, PdfDocumentOpenMode.Import);
        var outputDocument = new PdfDocument();
        for (var i = 0; i < inputDocument.PageCount; i++)
        {
            outputDocument.AddPage(inputDocument.Pages[i]);
        }

        outputDocument.Info.Title = inputDocument.Info.Title;
        outputDocument.Info.Author = inputDocument.Info.Author;
        outputDocument.Info.Subject = inputDocument.Info.Subject;
        outputDocument.Info.Keywords = inputDocument.Info.Keywords;

        outputDocument.Save(outputFile);
    }
}
