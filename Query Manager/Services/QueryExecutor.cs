using System;
using System.Data;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Query_Manager.Models;
using ClosedXML.Excel;

namespace Query_Manager.Services
{
    public class QueryExecutionResult
    {
        public bool Success { get; set; }
        public string QueryName { get; set; } = "";
        public string OutputPath { get; set; } = "";
        public int RowCount { get; set; }
        public string ErrorMessage { get; set; } = "";
        public TimeSpan Duration { get; set; }
    }

    public static class QueryExecutor
    {
        public static async Task<QueryExecutionResult> ExecuteQueryAsync(
            DatabaseConnection connection,
            QueryItem queryItem,
            string groupDefaultFolder,
            CancellationToken cancellationToken = default)
        {
            var result = new QueryExecutionResult { QueryName = queryItem.Name };
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            try
            {
                // Read SQL file
                if (!File.Exists(queryItem.SqlFilePath))
                    throw new FileNotFoundException($"Archivo SQL no encontrado: {queryItem.SqlFilePath}");

                string sqlQuery = await File.ReadAllTextAsync(queryItem.SqlFilePath, cancellationToken);
                sqlQuery = sqlQuery.Trim().TrimEnd(';');

                // Determine output path
                string outputPath = queryItem.GetEffectiveOutputPath(groupDefaultFolder);
                result.OutputPath = outputPath;

                // Ensure output directory exists
                string? outputDir = Path.GetDirectoryName(outputPath);
                if (!string.IsNullOrEmpty(outputDir))
                    Directory.CreateDirectory(outputDir);

                // Execute query
                DataTable dataTable = await Task.Run(() =>
                {
                    using var conn = CreateConnection(connection);
                    conn.Open();
                    cancellationToken.ThrowIfCancellationRequested();

                    using var cmd = conn.CreateCommand();
                    cmd.CommandText = sqlQuery;
                    cmd.CommandTimeout = 300; // 5 minutes

                    using var adapter = CreateDataAdapter(connection.Provider, cmd);
                    var ds = new DataSet();
                    adapter.Fill(ds);
                    return ds.Tables.Count > 0 ? ds.Tables[0]! : new DataTable();
                }, cancellationToken);

                result.RowCount = dataTable.Rows.Count;

                // Export to Excel
                await Task.Run(() =>
                {
                    using var workbook = new XLWorkbook();
                    var worksheet = workbook.Worksheets.Add("Datos");

                    // Write headers
                    for (int col = 0; col < dataTable.Columns.Count; col++)
                        worksheet.Cell(1, col + 1).Value = dataTable.Columns[col].ColumnName;

                    // Write data rows
                    for (int row = 0; row < dataTable.Rows.Count; row++)
                    {
                        for (int col = 0; col < dataTable.Columns.Count; col++)
                        {
                            var value = dataTable.Rows[row][col];
                            if (value == null || value == DBNull.Value)
                                worksheet.Cell(row + 2, col + 1).Value = "";
                            else
                                worksheet.Cell(row + 2, col + 1).SetValue(value.ToString());
                        }
                    }

                    // Auto-fit columns
                    worksheet.Columns().AdjustToContents();

                    // Style header row
                    if (dataTable.Columns.Count > 0)
                    {
                        var headerRange = worksheet.Range(1, 1, 1, dataTable.Columns.Count);
                        headerRange.Style.Font.Bold = true;
                        headerRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#2D5AA0");
                        headerRange.Style.Font.FontColor = XLColor.White;
                    }

                    workbook.SaveAs(outputPath);
                }, cancellationToken);

                stopwatch.Stop();
                result.Duration = stopwatch.Elapsed;
                result.Success = true;
            }
            catch (OperationCanceledException)
            {
                result.ErrorMessage = "Ejecución cancelada por el usuario.";
                result.Success = false;
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                result.Duration = stopwatch.Elapsed;
                result.ErrorMessage = ex.Message;
                result.Success = false;
            }

            return result;
        }

        public static async Task<QueryExecutionResult[]> ExecuteGroupAsync(
            DatabaseConnection connection,
            QueryGroup group,
            IProgress<(int current, int total, string queryName)>? progress = null,
            CancellationToken cancellationToken = default)
        {
            var enabledQueries = group.Queries.FindAll(q => q.IsEnabled);
            var results = new QueryExecutionResult[enabledQueries.Count];

            for (int i = 0; i < enabledQueries.Count; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                progress?.Report((i + 1, enabledQueries.Count, enabledQueries[i].Name));

                results[i] = await ExecuteQueryAsync(
                    connection,
                    enabledQueries[i],
                    group.DefaultOutputFolder,
                    cancellationToken);
            }

            return results;
        }

        private static System.Data.Common.DbConnection CreateConnection(DatabaseConnection dbConn)
        {
            if (dbConn.Provider == "Oracle")
            {
                return new Oracle.ManagedDataAccess.Client.OracleConnection(dbConn.BuildConnectionString());
            }
            else
            {
                return new Microsoft.Data.SqlClient.SqlConnection(dbConn.BuildConnectionString());
            }
        }

        private static System.Data.Common.DataAdapter CreateDataAdapter(string provider, System.Data.Common.DbCommand cmd)
        {
            if (provider == "Oracle")
            {
                return new Oracle.ManagedDataAccess.Client.OracleDataAdapter((Oracle.ManagedDataAccess.Client.OracleCommand)cmd);
            }
            else
            {
                return new Microsoft.Data.SqlClient.SqlDataAdapter((Microsoft.Data.SqlClient.SqlCommand)cmd);
            }
        }
    }
}
