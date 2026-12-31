namespace app.utility;

public static class Excel
{
  public static DataTable Read(string path)
  {
    Console.WriteLine("Reading data from Excel");

    DataTable dt = new DataTable();

    var wb = new XLWorkbook(path);
    var ws = wb.Worksheet(1);
    var first_row = ws.FirstRow();

    int start_col_number = 1;
    int last_col_number = ws.LastColumnUsed()?.ColumnNumber() ?? 0;
    int start_row_number = 2;
    int last_row_number = ws.LastRowUsed()?.RowNumber() ?? 0;

    var cols = ws.Columns(start_col_number, last_col_number);
    var rows = ws.Rows(start_row_number, last_row_number);

    // title
    for (int col = 1; col <= cols.Count(); col++)
    {
      var cell = first_row.Cell(col);

      dt.Columns.Add(cell.Value.ToString());
    }

    foreach (var row in rows)
    {
      var dataRow = dt.NewRow();

      for (int col = 1; col <= cols.Count(); col++)
      {
        dataRow[col - 1] = row.Cell(col).Value.ToString();
      }

      dt.Rows.Add(dataRow);
    }

    return dt;
  }

  public static string DefaultDownloadPath(string fn)
  {
    string userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
    string downloadFolder = Path.Combine(userProfile, "Downloads");

    if (!Directory.Exists(downloadFolder))
    {
      Directory.CreateDirectory(downloadFolder);
    }

    return Path.Combine(downloadFolder, fn);
  }

  public static byte[] Write<T>(IEnumerable<T> data,
                                string sheetName = "DANH_SACH_NGHI_PHEP")
  {
    var wb = new XLWorkbook();
    // styling workbook
    
    // font
    wb.Style
      .Font.SetFontName("Times New Roman")
      .Font.SetFontSize(14)
      .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
      .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
      .Alignment.SetWrapText(true);

    var ws = wb.Worksheets.Add(sheetName);
    // main content
    ws.Cell(4, 1).Value = "STT";
    ws.Cell(4, 2).InsertTable(data);
    ws.Columns().AdjustToContents();

    IXLCell firstCell = ws.Cell(1, 1);
    IXLCell lastCell = ws.Cell(1, ws.LastColumnUsed().ColumnNumber());

    //styling worksheet
    //
    // title
    string title = "DANH SÁCH NGHỈ PHÉP";
    ws.Range(firstCell, lastCell).Merge();
    ws.Cell(1, 1).Value = title;
    ws.Cell(1, 1).Style
      .Font.SetBold(true)
      .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

    // below title
    string subTitle = "(Kèm theo Báo cáo đề xuất số:       /BCĐX-TCT, ngày                của Tổ Chính Trị)";
    ws.Cell(2, 1).CopyFrom(ws.Range(firstCell, lastCell));
    ws.Cell(2, 1).Value = subTitle;
    ws.Cell(2, 1).Style
      .Font.SetBold(false)
      .Font.SetItalic(true);


    // page setup for printing
    ws.PageSetup.PaperSize = XLPaperSize.A4Paper;
    ws.PageSetup.PageOrientation = XLPageOrientation.Landscape;
    ws.PageSetup.FitToPages(1, 0);
    ws.PageSetup.CenterHorizontally = true;
    ws.PageSetup.SetRowsToRepeatAtTop(4, 4);

    ws.PageSetup.Margins
      .SetTop(0.197)     // 0.5 cm
      .SetBottom(0.197)  // 0.5 cm
      .SetLeft(0.315)    // 0.8 cm
      .SetRight(0.197)   // 0.5 cm
      .SetHeader(0.08)   // 0.2 cm
      .SetFooter(0.08);  // 0.2 cm
    // header and footer
    ws.PageSetup.SetFirstPageNumber(1);
    ws.PageSetup.FirstPageNumber = 1;
    ws.PageSetup.Footer.Center.AddText(XLHFPredefinedText.PageNumber, XLHFOccurrence.AllPages);
    ws.PageSetup.Footer.Center.AddText(" / ", XLHFOccurrence.AllPages);
    ws.PageSetup.Footer.Center.AddText(XLHFPredefinedText.NumberOfPages, XLHFOccurrence.AllPages);

    // columns that align left
    ws.Columns("B, C, G").Style
      .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);

    // title main content
    ws.Range(4, 1, 4, 12).Style
      .Font.SetBold(true)
      . Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

    // fill number
    int startRow = 5;
    int lastRow = ws.LastRowUsed().RowNumber();

    for (int row = startRow; row <= lastRow; row++) ws.Cell(row, 1).FormulaA1 = $"=ROW()-{startRow - 1}";

    //border
    int headerRow = startRow - 1;
    int lastCol = ws.LastColumnUsed().ColumnNumber();

    ws.Range(headerRow, 1, lastRow, lastCol).Style
      .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
      .Border.SetInsideBorder(XLBorderStyleValues.Thin);

    var stream = new MemoryStream();
    wb.SaveAs(stream);

    return stream.ToArray();
  }
}
