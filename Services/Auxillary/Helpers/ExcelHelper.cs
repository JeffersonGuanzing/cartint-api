using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;

namespace cartint_api.Services.Auxillary.Helpers;

public static class ExcelHelper
{
    public static void CreateReportHeader(ExcelWorksheet worksheet, string category, string title,
        DateTime startDate, DateTime endDate)
    {
        worksheet.Cells["A1"].Value = category;
        worksheet.Cells["B1"].Value = title;

        worksheet.Cells["A2"].Value = "PERIOD";
        worksheet.Cells["B2"].Value = $"{startDate:MMM d, yyyy} TO {endDate:MMM d, yyyy}";

        worksheet.Cells["A1:A2"].Style.Font.Bold = true;
    }

    public static void CreateTableHeaders(ExcelWorksheet worksheet, int rowIndex,
        int startColumn, (string Text, string Spacing, ExcelHorizontalAlignment Alignment)[] headerConfigs)
    {
        for (var i = 0; i < headerConfigs.Length; i++)
        {
            var config = headerConfigs[i];
            worksheet.Cells[rowIndex, startColumn + i].Value =
                $"{config.Spacing}{config.Text}{config.Spacing}";

            worksheet.Cells[rowIndex, startColumn + i].Style.HorizontalAlignment = config.Alignment;
        }

        var headerRange = worksheet.Cells[rowIndex, startColumn, rowIndex, startColumn + headerConfigs.Length - 1];
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Fill.PatternType = ExcelFillStyle.Solid;
        headerRange.Style.Fill.BackgroundColor.SetColor(Color.LightGray);
        headerRange.Style.Border.Top.Style = ExcelBorderStyle.Thin;
        headerRange.Style.Border.Left.Style = ExcelBorderStyle.Thin;
        headerRange.Style.Border.Right.Style = ExcelBorderStyle.Thin;
        headerRange.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
    }

    public static void BorderCells(ExcelWorksheet worksheet, int row)
    {
        var border = worksheet.Cells[$"A4:D{row}"];
        border.Style.Border.Top.Style = ExcelBorderStyle.Thin;
        border.Style.Border.Left.Style = ExcelBorderStyle.Thin;
        border.Style.Border.Right.Style = ExcelBorderStyle.Thin;
        border.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
    }

    public static void FormatTableHeaders(ExcelWorksheet worksheet, int row, int color)
    {
        worksheet.Cells[$"A{row}:D{row}"].Merge = true;
        var mergedCell = worksheet.Cells[$"A{row}:D{row}"];
        worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
        worksheet.Cells[$"A{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
        mergedCell.Style.Font.Bold = true;
        mergedCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
        if (color == 1)
            mergedCell.Style.Fill.BackgroundColor.SetColor(Color.Yellow);
        else if (color == 2)
            mergedCell.Style.Fill.BackgroundColor.SetColor(Color.Orange);
        else
            mergedCell.Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#98d454"));

        mergedCell.Style.Border.Top.Style = ExcelBorderStyle.Thin;
        mergedCell.Style.Border.Left.Style = ExcelBorderStyle.Thin;
        mergedCell.Style.Border.Right.Style = ExcelBorderStyle.Thin;
        mergedCell.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
    }


    public static void AddGrandTotalRow(ExcelWorksheet worksheet, int dataStartRow, int dataEndRow,
        int labelColumn, int? totalPriceColumn, int grandTotalColumn, int lastColumn, string totalLabel = "Total:")
    {
        var totalRow = dataEndRow + 1;
        var isTotalPurchaseScenario = labelColumn <= 0 && totalPriceColumn.HasValue;

        if (isTotalPurchaseScenario)
        {
            worksheet.Cells[totalRow, totalPriceColumn.Value].Value = totalLabel;
            worksheet.Cells[totalRow, totalPriceColumn.Value].Style.Font.Bold = true;
            worksheet.Cells[totalRow, totalPriceColumn.Value].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
        }
        else
        {
            worksheet.Cells[totalRow, labelColumn].Value = totalLabel;
            worksheet.Cells[totalRow, labelColumn].Style.Font.Bold = true;
            worksheet.Cells[totalRow, labelColumn].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;

            if (totalPriceColumn.HasValue)
            {
                worksheet.Cells[totalRow, totalPriceColumn.Value].Formula =
                    $"SUM({ExcelCellBase.GetAddress(dataStartRow, totalPriceColumn.Value)}:" +
                    $"{ExcelCellBase.GetAddress(dataEndRow, totalPriceColumn.Value)})";
                worksheet.Cells[totalRow, totalPriceColumn.Value].Style.Numberformat.Format = "#,##0.00";
                worksheet.Cells[totalRow, totalPriceColumn.Value].Style.Font.Bold = true;
                worksheet.Cells[totalRow, totalPriceColumn.Value].Style.HorizontalAlignment =
                    ExcelHorizontalAlignment.Right;
            }
        }

        if (grandTotalColumn > 0)
        {
            worksheet.Cells[totalRow, grandTotalColumn].Formula =
                $"SUM({ExcelCellBase.GetAddress(dataStartRow, grandTotalColumn)}:" +
                $"{ExcelCellBase.GetAddress(dataEndRow, grandTotalColumn)})";
            worksheet.Cells[totalRow, grandTotalColumn].Style.Numberformat.Format = "#,##0.00";
            worksheet.Cells[totalRow, grandTotalColumn].Style.Font.Bold = true;
            worksheet.Cells[totalRow, grandTotalColumn].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
        }

        ApplyBorders(worksheet.Cells[totalRow, 1, totalRow, lastColumn]);

        var totalRowRange = worksheet.Cells[totalRow, 1, totalRow, lastColumn];
        totalRowRange.Style.Fill.PatternType = ExcelFillStyle.Solid;
        totalRowRange.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(243, 243, 243));

        worksheet.Calculate();
    }

    public static void FormatQuantityColumn(ExcelWorksheet worksheet, int startRow, int endRow, int column)
    {
        var range = worksheet.Cells[startRow, column, endRow, column];
        range.Style.Numberformat.Format = "0"; // Whole numbers
        range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
    }

    public static void FormatPriceColumns(ExcelWorksheet worksheet, int startRow, int endRow, params int[] columns)
    {
        foreach (var col in columns)
        {
            var range = worksheet.Cells[startRow, col, endRow, col];
            range.Style.Numberformat.Format = "#,##0.00";
            range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
        }
    }

    public static void ApplyStandardStyles(ExcelRange range, bool isHeader = false)
    {
        range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
        range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
        range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
        range.Style.Border.Right.Style = ExcelBorderStyle.Thin;

        if (isHeader)
        {
            range.Style.Font.Bold = true;
            range.Style.Fill.PatternType = ExcelFillStyle.Solid;
            range.Style.Fill.BackgroundColor.SetColor(Color.LightGray);
            range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
        }
    }

    public static void ApplyBorders(ExcelRange range)
    {
        range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
        range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
        range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
        range.Style.Border.Right.Style = ExcelBorderStyle.Thin;
    }

    public static void OptimizeColumnWidths(ExcelWorksheet worksheet, int startColumn, int endColumn,
        Dictionary<int, int>? minimumWidths = null)
    {
        worksheet.Cells[1, startColumn, worksheet.Dimension.End.Row, endColumn].AutoFitColumns();

        if (minimumWidths != null)
            foreach (var pair in minimumWidths)
            {
                var col = pair.Key;
                var minWidth = pair.Value;

                if (worksheet.Column(col).Width < minWidth)
                    worksheet.Column(col).Width = minWidth;
            }
    }
}