namespace SQLITEDemo
{
     public static class Constants
     {
          private const string DBFileName = "SQLite.db3";

          /// <summary>
          /// Ruta privada dentro del sandbox de la aplicación (segura y aislada por usuario).
          /// </summary>
          public static string DatabasePath =>
               Path.Combine(FileSystem.AppDataDirectory, DBFileName);

          /// <summary>
          /// Cadena de conexión para EF Core SQLite con integridad referencial activada.
          /// </summary>
          public static string ConnectionString =>
               $"Data Source={DatabasePath};Foreign Keys=True;";
     }
}
