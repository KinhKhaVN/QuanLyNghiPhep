namespace app.utility;

public static class Db
{
  public static readonly string path = "data/data.xlsx";

  public static List<T> GetModel<T>()
    where T : class, new()
  {
    return MiniExcel.Query<T>(path).ToList();
  }

  public static async Task SeedDataAsync<T> (AppDbContext context)
    where T : class, new()
  {
    List<T> data =  GetModel<T>();

    await context.AddRangeAsync(data);

    // commit
    await context.SaveChangesAsync();
  }
}
