namespace ZooManagementApp;

using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Data.Sqlite;

public class DatabaseManager
{
    private readonly string _connectionString;

    public DatabaseManager(string dbPath)
    {
        _connectionString = $"Data Source={dbPath}";
        CreateTables();
    }

    private void CreateTables()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS zoo(
                zoo_id INTEGER PRIMARY KEY,
                zoo_name TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS animal(
                animal_id INTEGER PRIMARY KEY AUTOINCREMENT,
                zoo_id INTEGER NOT NULL,
                animal_name TEXT NOT NULL,
                weight_kg REAL NOT NULL,
                FOREIGN KEY(zoo_id) REFERENCES zoo(zoo_id)
            );
        ";
        cmd.ExecuteNonQuery();
    }

    public void ImportFromCsv(string zooCsv, string animalCsv)
    {
        ImportZoos(zooCsv);
        ImportAnimals(animalCsv);
    }

    private void ImportZoos(string path)
    {
        if (GetAllZoos().Count > 0) return;

        var lines = File.ReadAllLines(path);

        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        for (int i = 1; i < lines.Length; i++)
        {
            var parts = lines[i].Split(';');

            var cmd = connection.CreateCommand();
            cmd.CommandText = "INSERT INTO zoo VALUES(@id, @name)";
            cmd.Parameters.AddWithValue("@id", int.Parse(parts[0]));
            cmd.Parameters.AddWithValue("@name", parts[1]);
            cmd.ExecuteNonQuery();
        }
    }

    private void ImportAnimals(string path)
    {
        if (GetAllAnimals().Count > 0) return;

        var lines = File.ReadAllLines(path);

        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        for (int i = 1; i < lines.Length; i++)
        {
            var parts = lines[i].Split(';');

            var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO animal(animal_id, zoo_id, animal_name, weight_kg)
                VALUES(@id, @zoo, @name, @weight)";
            cmd.Parameters.AddWithValue("@id", int.Parse(parts[0]));
            cmd.Parameters.AddWithValue("@zoo", int.Parse(parts[1]));
            cmd.Parameters.AddWithValue("@name", parts[2]);
            cmd.Parameters.AddWithValue("@weight", double.Parse(parts[3]));
            cmd.ExecuteNonQuery();
        }
    }

    public List<Zoo> GetAllZoos()
    {
        var list = new List<Zoo>();

        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT * FROM zoo";

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Zoo(reader.GetInt32(0), reader.GetString(1)));
        }

        return list;
    }

    public List<Animal> GetAllAnimals()
    {
        var list = new List<Animal>();

        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT * FROM animal";

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Animal(
                reader.GetInt32(0),
                reader.GetInt32(1),
                reader.GetString(2),
                reader.GetDouble(3)
            ));
        }

        return list;
    }

    public (string[] columns, List<string[]> rows) ExecuteQuery(string sql)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        var cmd = connection.CreateCommand();
        cmd.CommandText = sql;

        using var reader = cmd.ExecuteReader();

        string[] columns = new string[reader.FieldCount];
        for (int i = 0; i < columns.Length; i++)
            columns[i] = reader.GetName(i);

        var rows = new List<string[]>();
        while (reader.Read())
        {
            string[] row = new string[reader.FieldCount];
            for (int i = 0; i < row.Length; i++)
                row[i] = reader.GetValue(i)?.ToString() ?? string.Empty;
            rows.Add(row);
        }

        return (columns, rows);
    }
}