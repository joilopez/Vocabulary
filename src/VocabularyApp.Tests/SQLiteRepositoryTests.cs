// This file has been created (totally or partially) with the assistance of artificial intelligence tools.
// All content has been generated under the direct supervision of a named individual,
// and under the AI.Backbone Orchestrator Compliance framework

using Xunit;

namespace VocabularyApp.Tests;

public class SQLiteRepositoryTests
{
    [Fact]
    public void PersistsUnicodePairsAndCompletedResults()
    {
        var testDirectory = Path.Combine(AppContext.BaseDirectory, "TestData");
        Directory.CreateDirectory(testDirectory);
        var path = Path.Combine(testDirectory, $"vocab-{Guid.NewGuid():N}.db");
        try
        {
            using var repository = new SQLiteRepository(path);
            var listId = repository.CreateList("Frutas", TargetLanguage.French);
            repository.AddPair(listId, "niño", "enfant");
            repository.AddPair(listId, "déjà", "déjà");

            var list = Assert.Single(repository.GetLists());
            Assert.Equal("Frutas", list.Name);
            Assert.Equal(TargetLanguage.French, list.Language);
            Assert.Contains(list.Pairs, pair => pair.Spanish == "niño");
            Assert.Contains(list.Pairs, pair => pair.Spanish == "déjà");

            var mistake = new Mistake("Español–Francés", "niño", "nino", "enfant");
            var result = new QuizResult(Guid.NewGuid(), listId, list.Name, list.Language,
                DateTimeOffset.UtcNow, 1, 1, new[] { mistake });
            repository.SaveResult(result);

            var saved = Assert.Single(repository.GetResults());
            Assert.Equal(1, saved.Correct);
            Assert.Equal(1, saved.Incorrect);
            Assert.Equal("enfant", Assert.Single(saved.Mistakes).CorrectAnswer);

            repository.DeleteResult(saved.Id);
            Assert.Empty(repository.GetResults());
            Assert.Single(repository.GetLists());
        }
        finally
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            if (File.Exists(path))
            {
                try
                {
                    File.Delete(path);
                }
                catch (IOException)
                {
                    // The test database remains isolated under TestData and is harmless.
                }
            }
        }
    }

    [Fact]
    public void SupportsPagingDeletionAndResetWithoutDeletingLists()
    {
        var testDirectory = Path.Combine(AppContext.BaseDirectory, "TestData");
        Directory.CreateDirectory(testDirectory);
        var path = Path.Combine(testDirectory, $"coverage-{Guid.NewGuid():N}.db");

        try
        {
            using var repository = new SQLiteRepository(path);
            var listId = repository.CreateList("Cobertura", TargetLanguage.English);

            for (var i = 0; i < 3; i++)
            {
                var result = new QuizResult(
                    Guid.NewGuid(),
                    listId,
                    "Cobertura",
                    TargetLanguage.English,
                    DateTimeOffset.UtcNow.AddMinutes(i),
                    i,
                    3 - i,
                    Array.Empty<Mistake>());
                repository.SaveResult(result);
            }

            Assert.Equal(2, repository.GetResults(offset: 0, limit: 2).Count);
            Assert.Single(repository.GetResults(offset: 2, limit: 2));

            var first = repository.GetResults()[0];
            repository.DeleteResult(first.Id);
            Assert.Equal(2, repository.GetResults().Count);

            repository.ResetResults();
            Assert.Empty(repository.GetResults());
            Assert.Single(repository.GetLists());
        }
        finally
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
            if (File.Exists(path))
            {
                try { File.Delete(path); } catch (IOException) { }
            }
        }
    }

    [Fact]
    public void PreservesMultipleMistakesInOneCompletedResult()
    {
        var testDirectory = Path.Combine(AppContext.BaseDirectory, "TestData");
        Directory.CreateDirectory(testDirectory);
        var path = Path.Combine(testDirectory, $"mistakes-{Guid.NewGuid():N}.db");

        try
        {
            using var repository = new SQLiteRepository(path);
            var listId = repository.CreateList("Errores", TargetLanguage.French);
            var mistakes = new[]
            {
                new Mistake("Español–Francés", "hola", "bonjour", "bonjour"),
                new Mistake("Francés–Español", "au revoir", "adiós", "adiós")
            };
            var result = new QuizResult(
                Guid.NewGuid(), listId, "Errores", TargetLanguage.French,
                DateTimeOffset.UtcNow, 2, 2, mistakes);

            repository.SaveResult(result);
            var saved = Assert.Single(repository.GetResults());

            Assert.Equal(2, saved.Correct);
            Assert.Equal(2, saved.Incorrect);
            Assert.Equal(2, saved.Mistakes.Count);
            Assert.Contains(saved.Mistakes, mistake => mistake.Prompt == "hola");
            Assert.Contains(saved.Mistakes, mistake => mistake.Prompt == "au revoir");
        }
        finally
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
            if (File.Exists(path))
            {
                try { File.Delete(path); } catch (IOException) { }
            }
        }
    }

    [Fact]
    public void CreatesTwoIndependentListsAndKeepsPairsIsolated()
    {
        var testDirectory = Path.Combine(AppContext.BaseDirectory, "TestData");
        Directory.CreateDirectory(testDirectory);
        var path = Path.Combine(testDirectory, $"lists-{Guid.NewGuid():N}.db");

        try
        {
            using var repository = new SQLiteRepository(path);
            var englishId = repository.CreateList("Inglés", TargetLanguage.English);
            var frenchId = repository.CreateList("Francés", TargetLanguage.French);
            repository.AddPair(englishId, "uno", "one");
            repository.AddPair(frenchId, "uno", "un");

            var lists = repository.GetLists();
            Assert.Equal(2, lists.Count);
            Assert.Single(lists.Single(list => list.Id == englishId).Pairs);
            Assert.Equal("one", lists.Single(list => list.Id == englishId).Pairs[0].Translation);
            Assert.Single(lists.Single(list => list.Id == frenchId).Pairs);
            Assert.Equal("un", lists.Single(list => list.Id == frenchId).Pairs[0].Translation);
        }
        finally
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
            if (File.Exists(path))
            {
                try { File.Delete(path); } catch (IOException) { }
            }
        }
    }
}
