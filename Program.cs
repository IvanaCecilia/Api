using Microsoft.Data.Sqlite;
string rutaBaseDeDatos = "miapp.db";

using var connection = new SqliteConnection($"Data Source={rutaBaseDeDatos}");
connection.Open();

var crearTabla = connection.CreateCommand();
crearTabla.CommandText = @"
CREATE TABLE IF NOT EXISTS Personas (
Id INTEGER PRIMARY KEY AUTOINCREMENT,
Nombre TEXT NOT NULL,
Descripcion TEXT NOT NULL,
Completada INTEGER NOT NULL DEFAULT 0
)
";
crearTabla.ExecuteNonQuery();
Console.WriteLine("Bienvenido a la aplicación de tareas.");
do{
Console.WriteLine ( 
    @" 
    1. Agregar tarea
    2. Ver tareas
    3. Marcar tarea como completada
    4. Salir
    "

);
string opcion = Console.ReadLine();

 switch (opcion)

{
    case "1":
        Console.WriteLine("Ingrese la descripción de la tarea:");
        string descripcion = Console.ReadLine();
        string insertQuery = "INSERT INTO Tareas (Descripcion) VALUES (@descripcion)";
        using (var command = new SqliteCommand(insertQuery, connection))
        {
            command.Parameters.AddWithValue("@descripcion", descripcion);
            command.ExecuteNonQuery();
        }
        Console.WriteLine("Tarea agregada.");
        break;
    case "2":
        string selectQuery = "SELECT Id, Descripcion, Completada FROM Tareas";
        using (var command = new SqliteCommand(selectQuery, connection))
        using (var reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                int id = reader.GetInt32(0);
                string desc = reader.GetString(1);
                bool     completada = reader.GetInt32(2) == 1;
                Console.WriteLine($"{id}. {desc} - {(completada ? "Completada" : "Pendiente")}");
            }
        }
        break;
    case "3":
        Console.WriteLine("Ingrese el ID de la tarea a marcar como completada:");
        int idTarea = int.Parse(Console.ReadLine());
        string updateQuery = "UPDATE Tareas SET Completada = 1 WHERE Id = @id";
        using (var command = new SqliteCommand(updateQuery, connection))
        {
            command.Parameters.AddWithValue("@id", idTarea);
            command.ExecuteNonQuery();
        }
        Console.WriteLine("Tarea marcada como completada.");
        break;
    case "4":
        Console.WriteLine("Saliendo...");
        break;
    default:
        Console.WriteLine("Opción no válida. Intente nuevamente.");
        break;
}
} while (true);
