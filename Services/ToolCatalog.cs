using System.Collections.Generic;
using Godineitor.Models;

namespace Godineitor.Services;

public static class ToolCatalog
{
    public static IReadOnlyList<ToolItem> All { get; } = new List<ToolItem>
    {
        new("compress-pdf", "Tool.CompressPdf.Title", "Tool.CompressPdf.Desc", false),
        new("hash", "Tool.Hash.Title", "Tool.Hash.Desc", false),
        new("excel-clean", "Tool.ExcelClean.Title", "Tool.ExcelClean.Desc", false),
        new("pdf-split", "Tool.PdfSplit.Title", "Tool.PdfSplit.Desc", false),
        new("pdf-merge", "Tool.PdfMerge.Title", "Tool.PdfMerge.Desc", false),
        new("system-tools", "Tool.SystemTools.Title", "Tool.SystemTools.Desc", true)
    };
}
