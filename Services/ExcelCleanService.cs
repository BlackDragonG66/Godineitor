using System;
using System.IO;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;

namespace Godineitor.Services;

public sealed class ExcelCleanService
{
    public void CleanWorkbook(string inputFile, string outputFile)
    {
        if (string.IsNullOrWhiteSpace(inputFile) || !File.Exists(inputFile))
        {
            throw new FileNotFoundException("Input Excel file not found.", inputFile);
        }

        if (string.IsNullOrWhiteSpace(outputFile))
        {
            throw new ArgumentException("Output file is required.", nameof(outputFile));
        }

        if (File.Exists(outputFile))
        {
            File.Delete(outputFile);
        }

        using var source = SpreadsheetDocument.Open(inputFile, false);
        var sourceWorkbookPart = source.WorkbookPart ?? throw new InvalidOperationException("Workbook part missing.");

        using var target = SpreadsheetDocument.Create(outputFile, source.DocumentType, true);
        var targetWorkbookPart = target.AddWorkbookPart();
        CopyPartIfExists(sourceWorkbookPart, targetWorkbookPart, sourceWorkbookPart.ThemePart, part => targetWorkbookPart.AddPart(part));
        var sourceWorkbook = sourceWorkbookPart.Workbook ?? throw new InvalidOperationException("Workbook node missing.");
        targetWorkbookPart.Workbook = (DocumentFormat.OpenXml.Spreadsheet.Workbook)sourceWorkbook.CloneNode(true);

        CopyPartIfExists(sourceWorkbookPart, targetWorkbookPart, sourceWorkbookPart.WorkbookStylesPart, part => targetWorkbookPart.AddPart(part));
        CopyPartIfExists(sourceWorkbookPart, targetWorkbookPart, sourceWorkbookPart.SharedStringTablePart, part => targetWorkbookPart.AddPart(part));

        foreach (var sourceSheetPart in sourceWorkbookPart.WorksheetParts)
        {
            var sourceWorksheet = sourceSheetPart.Worksheet ?? throw new InvalidOperationException("Worksheet node missing.");
            var targetSheetPart = targetWorkbookPart.AddNewPart<WorksheetPart>();
            targetSheetPart.Worksheet = (DocumentFormat.OpenXml.Spreadsheet.Worksheet)sourceWorksheet.CloneNode(true);

            foreach (var part in sourceSheetPart.Parts)
            {
                if (part.OpenXmlPart is DrawingsPart drawingsPart)
                {
                    var newDrawingsPart = targetSheetPart.AddNewPart<DrawingsPart>();
                    newDrawingsPart.FeedData(drawingsPart.GetStream());

                    foreach (var drawingChild in drawingsPart.Parts)
                    {
                        newDrawingsPart.AddPart(drawingChild.OpenXmlPart, drawingChild.RelationshipId);
                    }
                }
                else if (part.OpenXmlPart is VmlDrawingPart vmlDrawingPart)
                {
                    var newVmlPart = targetSheetPart.AddNewPart<VmlDrawingPart>();
                    newVmlPart.FeedData(vmlDrawingPart.GetStream());
                }
                else if (part.OpenXmlPart is WorksheetCommentsPart commentsPart)
                {
                    var newCommentsPart = targetSheetPart.AddNewPart<WorksheetCommentsPart>();
                    newCommentsPart.FeedData(commentsPart.GetStream());
                }
            }
        }

        foreach (var part in sourceWorkbookPart.Parts)
        {
            if (part.OpenXmlPart is WorksheetPart)
            {
                continue;
            }

            if (part.OpenXmlPart is WorkbookStylesPart or SharedStringTablePart)
            {
                continue;
            }

            if (part.OpenXmlPart is ThemePart)
            {
                continue;
            }

            if (part.OpenXmlPart is CalculationChainPart)
            {
                continue;
            }

            targetWorkbookPart.AddPart(part.OpenXmlPart, part.RelationshipId);
        }

        targetWorkbookPart.Workbook.Save();
    }

    private static void CopyPartIfExists(OpenXmlPartContainer source, OpenXmlPartContainer target, OpenXmlPart? part, Action<OpenXmlPart> addPart)
    {
        if (part == null)
        {
            return;
        }

        addPart(part);
    }
}
