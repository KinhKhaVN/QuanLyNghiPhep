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
}
