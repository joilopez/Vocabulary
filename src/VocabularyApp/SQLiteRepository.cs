// This file has been created (totally or partially) with the assistance of artificial intelligence tools.
// All content has been generated under the direct supervision of a named individual,
// and under the AI.Backbone Orchestrator Compliance framework

using Microsoft.Data.Sqlite;
using System.IO;

namespace VocabularyApp;

public sealed class SQLiteRepository : IDisposable
{
    private readonly SqliteConnection _connection;

    public SQLiteRepository(string databasePath)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(databasePath)!);
        _connection = new SqliteConnection($"Data Source={databasePath}");
        _connection.Open();
        Execute(Schema);
    }

    private const string Schema = """
        PRAGMA foreign_keys=ON;
        CREATE TABLE IF NOT EXISTS SchemaInfo (Version INTEGER PRIMARY KEY);
        INSERT OR IGNORE INTO SchemaInfo(Version) VALUES(1);
        CREATE TABLE IF NOT EXISTS Lists (
          Id TEXT PRIMARY KEY, Name TEXT NOT NULL, TargetLanguage INTEGER NOT NULL,
          CreatedAt TEXT NOT NULL
        );
        CREATE TABLE IF NOT EXISTS Pairs (
          Id TEXT PRIMARY KEY, ListId TEXT NOT NULL, Spanish TEXT NOT NULL,
          Translation TEXT NOT NULL,
          FOREIGN KEY(ListId) REFERENCES Lists(Id) ON DELETE CASCADE
        );
        CREATE INDEX IF NOT EXISTS IX_Pairs_ListId ON Pairs(ListId);
        CREATE TABLE IF NOT EXISTS Results (
          Id TEXT PRIMARY KEY, ListId TEXT NOT NULL, ListName TEXT NOT NULL,
          TargetLanguage INTEGER NOT NULL, CompletedAt TEXT NOT NULL,
          CorrectCount INTEGER NOT NULL, IncorrectCount INTEGER NOT NULL
        );
        CREATE TABLE IF NOT EXISTS Mistakes (
          Id TEXT PRIMARY KEY, ResultId TEXT NOT NULL, Direction TEXT NOT NULL,
          Prompt TEXT NOT NULL, LearnerAnswer TEXT NOT NULL, CorrectAnswer TEXT NOT NULL,
          FOREIGN KEY(ResultId) REFERENCES Results(Id) ON DELETE CASCADE
        );
        CREATE INDEX IF NOT EXISTS IX_Results_CompletedAt ON Results(CompletedAt DESC);
        CREATE INDEX IF NOT EXISTS IX_Mistakes_ResultId ON Mistakes(ResultId);
        """;

    private void Execute(string sql)
    {
        using var command = _connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }

    public Guid CreateList(string name, TargetLanguage language)
    {
        var id = Guid.NewGuid();
        using var command = _connection.CreateCommand();
        command.CommandText = "INSERT INTO Lists(Id,Name,TargetLanguage,CreatedAt) VALUES($id,$name,$language,$created)";
        command.Parameters.AddWithValue("$id", id.ToString());
        command.Parameters.AddWithValue("$name", name.Trim());
        command.Parameters.AddWithValue("$language", (int)language);
        command.Parameters.AddWithValue("$created", DateTimeOffset.UtcNow.ToString("O"));
        command.ExecuteNonQuery();
        return id;
    }

    public IReadOnlyList<VocabularyList> GetLists()
    {
        var result = new List<VocabularyList>();
        using (var command = _connection.CreateCommand())
        {
            command.CommandText = "SELECT Id,Name,TargetLanguage FROM Lists ORDER BY CreatedAt";
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var id = Guid.Parse(reader.GetString(0));
                result.Add(new VocabularyList(id, reader.GetString(1), (TargetLanguage)reader.GetInt32(2),
                    GetPairs(id)));
            }
        }
        return result;
    }

    public IReadOnlyList<VocabularyPair> GetPairs(Guid listId)
    {
        var result = new List<VocabularyPair>();
        using var command = _connection.CreateCommand();
        command.CommandText = "SELECT Spanish,Translation FROM Pairs WHERE ListId=$list ORDER BY Id";
        command.Parameters.AddWithValue("$list", listId.ToString());
        using var reader = command.ExecuteReader();
        while (reader.Read()) result.Add(new VocabularyPair(reader.GetString(0), reader.GetString(1)));
        return result;
    }

    public void AddPair(Guid listId, string spanish, string translation)
    {
        using var command = _connection.CreateCommand();
        command.CommandText = "INSERT INTO Pairs(Id,ListId,Spanish,Translation) VALUES($id,$list,$spanish,$translation)";
        command.Parameters.AddWithValue("$id", Guid.NewGuid().ToString());
        command.Parameters.AddWithValue("$list", listId.ToString());
        command.Parameters.AddWithValue("$spanish", spanish);
        command.Parameters.AddWithValue("$translation", translation);
        command.ExecuteNonQuery();
    }

    public void SaveResult(QuizResult result)
    {
        using var transaction = _connection.BeginTransaction();
        try
        {
            using (var command = _connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = "INSERT INTO Results(Id,ListId,ListName,TargetLanguage,CompletedAt,CorrectCount,IncorrectCount) VALUES($id,$list,$name,$language,$completed,$correct,$incorrect)";
                command.Parameters.AddWithValue("$id", result.Id.ToString());
                command.Parameters.AddWithValue("$list", result.ListId.ToString());
                command.Parameters.AddWithValue("$name", result.ListName);
                command.Parameters.AddWithValue("$language", (int)result.Language);
                command.Parameters.AddWithValue("$completed", result.CompletedAt.ToString("O"));
                command.Parameters.AddWithValue("$correct", result.Correct);
                command.Parameters.AddWithValue("$incorrect", result.Incorrect);
                command.ExecuteNonQuery();
            }
            foreach (var mistake in result.Mistakes)
            {
                using var command = _connection.CreateCommand();
                command.Transaction = transaction;
                command.CommandText = "INSERT INTO Mistakes(Id,ResultId,Direction,Prompt,LearnerAnswer,CorrectAnswer) VALUES($id,$result,$direction,$prompt,$learner,$correct)";
                command.Parameters.AddWithValue("$id", Guid.NewGuid().ToString());
                command.Parameters.AddWithValue("$result", result.Id.ToString());
                command.Parameters.AddWithValue("$direction", mistake.Direction);
                command.Parameters.AddWithValue("$prompt", mistake.Prompt);
                command.Parameters.AddWithValue("$learner", mistake.LearnerAnswer);
                command.Parameters.AddWithValue("$correct", mistake.CorrectAnswer);
                command.ExecuteNonQuery();
            }
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public IReadOnlyList<QuizResult> GetResults(int offset = 0, int limit = 20)
    {
        var results = new List<QuizResult>();
        using var command = _connection.CreateCommand();
        command.CommandText = "SELECT Id,ListId,ListName,TargetLanguage,CompletedAt,CorrectCount,IncorrectCount FROM Results ORDER BY CompletedAt DESC LIMIT $limit OFFSET $offset";
        command.Parameters.AddWithValue("$limit", limit);
        command.Parameters.AddWithValue("$offset", offset);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            var id = Guid.Parse(reader.GetString(0));
            var mistakes = GetMistakes(id);
            results.Add(new QuizResult(id, Guid.Parse(reader.GetString(1)), reader.GetString(2),
                (TargetLanguage)reader.GetInt32(3), DateTimeOffset.Parse(reader.GetString(4)),
                reader.GetInt32(5), reader.GetInt32(6), mistakes));
        }
        return results;
    }

    private IReadOnlyList<Mistake> GetMistakes(Guid resultId)
    {
        var mistakes = new List<Mistake>();
        using var command = _connection.CreateCommand();
        command.CommandText = "SELECT Direction,Prompt,LearnerAnswer,CorrectAnswer FROM Mistakes WHERE ResultId=$result";
        command.Parameters.AddWithValue("$result", resultId.ToString());
        using var reader = command.ExecuteReader();
        while (reader.Read()) mistakes.Add(new Mistake(reader.GetString(0), reader.GetString(1), reader.GetString(2), reader.GetString(3)));
        return mistakes;
    }

    public void DeleteResult(Guid id)
    {
        using var command = _connection.CreateCommand();
        command.CommandText = "DELETE FROM Results WHERE Id=$id";
        command.Parameters.AddWithValue("$id", id.ToString());
        command.ExecuteNonQuery();
    }

    public void ResetResults()
    {
        Execute("DELETE FROM Results;");
    }

    public void Dispose() => _connection.Dispose();
}
