// This file has been created (totally or partially) with the assistance of artificial intelligence tools.
// All content has been generated under the direct supervision of a named individual,
// and under the AI.Backbone Orchestrator Compliance framework

using Xunit;

namespace VocabularyApp.Tests;

public class DomainTests
{
    [Theory]
    [InlineData("Árbol", "arbol")]
    [InlineData("mañana", "MANANA")]
    [InlineData("New  York!", "new york")]
    [InlineData("garçon", "GARCON")]
    [InlineData("  déjà-vu  ", "DEJAVU")]
    [InlineData("déjà‑vu", "DEJAVU")]
    public void NormalizationAcceptsApprovedVariants(string actual, string expected)
    {
        Assert.Equal(TextNormalizer.Normalize(expected), TextNormalizer.Normalize(actual));
    }

    [Fact]
    public void InternalSpacesRemainSignificant()
    {
        Assert.False(TextNormalizer.EqualsAnswer("NewYork", "New York"));
    }

    [Fact]
    public void BlankAnswerIsRejected()
    {
        Assert.False(TextNormalizer.EqualsAnswer("   ", "anything"));
    }

    [Fact]
    public void QuizContainsBothDirectionsAndIsSeedable()
    {
        var pairs = new[] {
            new VocabularyPair("hola", "hello"),
            new VocabularyPair("casa", "house")
        };
        var list = new VocabularyList(Guid.NewGuid(), "Básico", TargetLanguage.English, pairs);
        var first = new QuizEngine(new Random(42)).Create(list);
        var second = new QuizEngine(new Random(42)).Create(list);
        Assert.Equal(first, second);
        Assert.Equal(4, first.Count);
        Assert.Equal(1, first.Count(q => q.Prompt == "hola"));
        Assert.Equal(1, first.Count(q => q.Prompt == "hello"));
    }

    [Fact]
    public void CollisionBlocksAmbiguousList()
    {
        var list = new VocabularyList(Guid.NewGuid(), "Choques", TargetLanguage.English,
            new[] { new VocabularyPair("Árbol", "tree"), new VocabularyPair("arbol", "wood") });
        Assert.NotNull(new QuizEngine().FindCollision(list));
    }

    [Fact]
    public void TranslationCollisionBlocksAmbiguousList()
    {
        var list = new VocabularyList(Guid.NewGuid(), "Choques", TargetLanguage.French,
            new[] { new VocabularyPair("uno", "soleil"), new VocabularyPair("dos", "soleil") });
        Assert.Equal("soleil", new QuizEngine().FindCollision(list));
    }

    [Fact]
    public void EmptyOrDistinctListsHaveNoCollision()
    {
        var list = new VocabularyList(Guid.NewGuid(), "Limpio", TargetLanguage.English,
            new[] { new VocabularyPair("hola", "hello"), new VocabularyPair("adiós", "goodbye") });
        Assert.Null(new QuizEngine().FindCollision(list));
    }
}
