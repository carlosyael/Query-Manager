using System;
using System.IO;
using System.Data;
using System.Text;
using System.Collections.Generic;
using Newtonsoft.Json;
using Oracle.ManagedDataAccess.Client;
using ClosedXML.Excel;

namespace reporterSql
{
    // Clase para mapear el JSON de configuración
    public class Config
    {
        public string username { get; set; }
        public string password { get; set; }
        public string dns { get; set; }
        public string port { get; set; }
        public string encoding { get; set; }
        public string rutaResultados { get; set; }
        public string rutaQueries { get; set; }
    }

    class Program
    {
        static Config config;

        static void Main(string[] args)
        {
            try
            {
                // 1. Cargar Configuración
                string json = File.ReadAllText("config.json");
                config = JsonConvert.DeserializeObject<Config>(json);

                // 2. Conectar y Procesar
                using (OracleConnection conn = ConectarAOracle())
                {
                    if (conn == null) return;

                    string[] sqlFiles = Directory.GetFiles(config.rutaQueries, "*.sql");

                    foreach (string filePath in sqlFiles)
                    {
                        string queryName = Path.GetFileNameWithoutExtension(filePath);
                        string sqlQuery = File.ReadAllText(filePath);

                        EjecutarConsulta(conn, sqlQuery, queryName);
                    }
                }
            }
            catch (Exception ex)
            {
                PrintRed($"Error General: {ex.Message}");
            }

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }

        static OracleConnection ConectarAOracle()
        {
            try
            {
                // Decodificar Base64 (equivalente a Python)
                string user = Encoding.UTF8.GetString(Convert.FromBase64String(config.username));
                string pass = Encoding.UTF8.GetString(Convert.FromBase64String(config.password));

                // Construir Connection String
                // Ajusta el formato según tu DNS (puede ser TNS o Host/Service)
                string connString = $"User Id={user};Password={pass};Data Source={config.dns};";

                OracleConnection conn = new OracleConnection(connString);
                conn.Open();

                PrintGreen("Conexión exitosa a Oracle");
                return conn;
            }
            catch (Exception ex)
            {
                PrintRed($"Error de conexión: {ex.Message}");
                return null;
            }
        }

        static void EjecutarConsulta(OracleConnection conn, string sqlQuery, string queryName)
        {
            try
            {
                Console.WriteLine($"\n******* {queryName} *******");

                // Limpiar el query (como en el script de Python)
                sqlQuery = sqlQuery.Trim().TrimEnd(';');

                // Preparar ruta de salida
                Directory.CreateDirectory(config.rutaResultados);
                string excelPath = Path.Combine(config.rutaResultados, $"{queryName}.xlsx");

                // Ejecutar Query y cargar en un DataTable (Equivalente a DataFrame de Pandas)
                using (OracleCommand cmd = new OracleCommand(sqlQuery, conn))
                {
                    using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        Console.WriteLine("Datos cargados en memoria.");

                        // Guardar en Excel usando ClosedXML
                        using (var workbook = new XLWorkbook())
                        {
                            var worksheet = workbook.Worksheets.Add(dt, "Datos");
                            workbook.SaveAs(excelPath);
                        }

                        PrintGreen($"Datos guardados en {excelPath}");
                    }
                }
            }
            catch (Exception ex)
            {
                PrintRed($"Error al ejecutar {queryName}: {ex.Message}");
            }
        }

        // Helpers para colores en consola
        static void PrintRed(string text)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(text);
            Console.ResetColor();
        }

        static void PrintGreen(string text)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(text);
            Console.ResetColor();
        }
    }
}