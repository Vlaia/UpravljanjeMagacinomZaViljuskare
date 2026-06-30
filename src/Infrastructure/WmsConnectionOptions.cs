namespace WMS.Infrastructure;

public class WmsOptions
{
    public RepositoryMode RepositoryMode { get; set; } = RepositoryMode.Sqlite;
    public string ConnectionString { get; set; } = "Data Source=forklift_wms.db";
}
