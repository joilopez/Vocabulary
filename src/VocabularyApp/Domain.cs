// This file has been created (totally or partially) with the assistance of artificial intelligence tools.
// All content has been generated under the direct supervision of a named individual,
// and under the AI.Backbone Orchestrator Compliance framework

using System.Globalization;
using System.Text;

namespace VocabularyApp;

public enum TargetLanguage { English, French }

public sealed record VocabularyPair(string Spanish, string Translation);
public sealed record VocabularyList(Guid Id, string Name, TargetLanguage Language, IReadOnlyList<VocabularyPair> Pairs);
public sealed record QuizQuestion(string Prompt, string CorrectAnswer, TargetLanguage DirectionLanguage, bool SpanishToTarget);
public sealed record Mistake(string Direction, string Prompt, string LearnerAnswer, string CorrectAnswer);
public sealed record QuizResult(Guid Id, Guid ListId, string ListName, TargetLanguage Language, DateTimeOffset CompletedAt, int Correct, int Incorrect, IReadOnlyList<Mistake> Mistakes);

public static class TextNormalizer
{
    public static string Normalize(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return string.Empty;

        var formD = value.Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder();
        foreach (var ch in formD)
        {
            var category = CharUnicodeInfo.GetUnicodeCategory(ch);
            if (category is UnicodeCategory.NonSpacingMark or UnicodeCategory.SpacingCombiningMark or UnicodeCategory.EnclosingMark)
                continue;
            if (category is UnicodeCategory.ConnectorPunctuation or UnicodeCategory.DashPunctuation or
                UnicodeCategory.OpenPunctuation or UnicodeCategory.ClosePunctuation or
                UnicodeCategory.InitialQuotePunctuation or UnicodeCategory.FinalQuotePunctuation or
                UnicodeCategory.OtherPunctuation)
                continue;
            builder.Append(ch);
        }

        var depunctuated = builder.ToString().Normalize(NormalizationForm.FormC);
        var compact = string.Join(' ', depunctuated
            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        return compact.ToUpperInvariant();
    }

    public static bool EqualsAnswer(string learner, string canonical)
        => Normalize(learner).Length > 0 && Normalize(learner) == Normalize(canonical);
}

public sealed class QuizEngine
{
    private readonly Random _random;
    public QuizEngine(Random? random = null) => _random = random ?? Random.Shared;

    public IReadOnlyList<QuizQuestion> Create(VocabularyList list)
    {
        var questions = new List<QuizQuestion>();
        foreach (var pair in list.Pairs)
        {
            questions.Add(new QuizQuestion(pair.Spanish, pair.Translation, list.Language, true));
            questions.Add(new QuizQuestion(pair.Translation, pair.Spanish, list.Language, false));
        }
        for (var i = questions.Count - 1; i > 0; i--)
        {
            var j = _random.Next(i + 1);
            (questions[i], questions[j]) = (questions[j], questions[i]);
        }
        return questions;
    }

    public string? FindCollision(VocabularyList list)
    {
        foreach (var pair in list.Pairs)
        {
            var normalized = TextNormalizer.Normalize(pair.Spanish);
            if (!string.IsNullOrEmpty(normalized) &&
                list.Pairs.Count(p => TextNormalizer.Normalize(p.Spanish) == normalized) > 1)
                return pair.Spanish;
        }
        foreach (var pair in list.Pairs)
        {
            var normalized = TextNormalizer.Normalize(pair.Translation);
            if (!string.IsNullOrEmpty(normalized) &&
                list.Pairs.Count(p => TextNormalizer.Normalize(p.Translation) == normalized) > 1)
                return pair.Translation;
        }
        return null;
    }
}
