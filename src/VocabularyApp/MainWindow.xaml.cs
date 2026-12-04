// This file has been created (totally or partially) with the assistance of artificial intelligence tools.
// All content has been generated under the direct supervision of a named individual,
// and under the AI.Backbone Orchestrator Compliance framework

using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace VocabularyApp;

public partial class MainWindow : Window
{
    private readonly SQLiteRepository _repository;
    private readonly QuizEngine _quizEngine = new();
    private IReadOnlyList<VocabularyList> _lists = Array.Empty<VocabularyList>();
    private VocabularyList? _activeList;
    private IReadOnlyList<QuizQuestion> _questions = Array.Empty<QuizQuestion>();
    private int _questionIndex;
    private int _correct;
    private readonly List<Mistake> _mistakes = new();
    private IReadOnlyList<QuizResult> _results = Array.Empty<QuizResult>();

    public MainWindow()
    {
        InitializeComponent();
        var baseDirectory = AppContext.BaseDirectory;
        var dataDirectory = Path.Combine(baseDirectory, "data");
        var databasePath = Path.Combine(dataDirectory, "vocabulary.db");
        try
        {
            Directory.CreateDirectory(dataDirectory);
            using var probe = new FileStream(Path.Combine(dataDirectory, ".write-test"),
                FileMode.OpenOrCreate, FileAccess.Write, FileShare.None);
            probe.WriteByte(0);
            File.Delete(Path.Combine(dataDirectory, ".write-test"));
            _repository = new SQLiteRepository(databasePath);
        }
        catch
        {
            MessageBox.Show("No se puede escribir en la carpeta portable «data». Cierre la aplicación y use una ubicación escribible.",
                "Error de almacenamiento", MessageBoxButton.OK, MessageBoxImage.Error);
            throw;
        }
        Closed += (_, _) => _repository.Dispose();
        RefreshLists();
        RefreshResults();
    }

    private void RefreshLists()
    {
        _lists = _repository.GetLists();
        ActiveList.Items.Clear();
        foreach (var list in _lists)
            ActiveList.Items.Add($"{list.Name} — {(list.Language == TargetLanguage.English ? "Inglés" : "Francés")}");
        if (_lists.Count > 0) ActiveList.SelectedIndex = 0;
    }

    private void CreateList_Click(object sender, RoutedEventArgs e)
    {
        EntryError.Text = string.Empty;
        if (string.IsNullOrWhiteSpace(NewListName.Text))
        {
            EntryError.Text = "Escriba un nombre para la nueva lista.";
            NewListName.Focus();
            return;
        }
        if (LanguageChoice.SelectedItem is null)
        {
            EntryError.Text = "Seleccione Inglés o Francés como idioma objetivo.";
            LanguageChoice.Focus();
            return;
        }
        var language = LanguageChoice.SelectedIndex == 0 ? TargetLanguage.English : TargetLanguage.French;
        _repository.CreateList(NewListName.Text, language);
        NewListName.Clear();
        LanguageChoice.SelectedIndex = -1;
        RefreshLists();
    }

    private void ActiveList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ActiveList.SelectedIndex >= 0 && ActiveList.SelectedIndex < _lists.Count)
        {
            _activeList = _lists[ActiveList.SelectedIndex];
            var label = _activeList.Language == TargetLanguage.English ? "Traducción al inglés:" : "Traducción al francés:";
            TranslationLabel.Content = label;
            TranslationWord.SetValue(System.Windows.Automation.AutomationProperties.NameProperty, label);
            FinishEntryButton.IsEnabled = _activeList.Pairs.Count > 0;
        }
    }

    private void SavePair_Click(object sender, RoutedEventArgs e)
    {
        EntryError.Text = string.Empty;
        if (_activeList is null)
        {
            EntryError.Text = "Cree o seleccione una lista antes de guardar palabras.";
            return;
        }
        if (string.IsNullOrWhiteSpace(SpanishWord.Text))
        {
            EntryError.Text = "Complete la palabra en español.";
            SpanishWord.Focus();
            return;
        }
        if (string.IsNullOrWhiteSpace(TranslationWord.Text))
        {
            EntryError.Text = "Complete la traducción.";
            TranslationWord.Focus();
            return;
        }
        _repository.AddPair(_activeList.Id, SpanishWord.Text, TranslationWord.Text);
        SpanishWord.Clear();
        TranslationWord.Clear();
        RefreshLists();
        ActiveList.SelectedIndex = _lists.ToList().FindIndex(l => l.Id == _activeList.Id);
        EntryError.Text = "Pareja guardada.";
    }

    private void FinishEntry_Click(object sender, RoutedEventArgs e)
    {
        if (_activeList is null || _activeList.Pairs.Count == 0)
        {
            EntryError.Text = "Añada al menos una pareja válida antes de terminar.";
            return;
        }
        _lists = _repository.GetLists();
        _activeList = _lists.First(l => l.Id == _activeList.Id);
        var collision = _quizEngine.FindCollision(_activeList);
        if (collision is not null)
        {
            EntryError.Text = $"«{collision}» produce una respuesta ambigua al comparar variantes. Corrija la pareja antes de empezar.";
            return;
        }
        _questions = _quizEngine.Create(_activeList);
        _questionIndex = 0;
        _correct = 0;
        _mistakes.Clear();
        ShowQuestion();
        Tabs.SelectedIndex = 1;
    }

    private void ShowQuestion()
    {
        if (_questionIndex >= _questions.Count)
        {
            FinalizeQuiz();
            return;
        }
        QuizProgress.Text = $"Pregunta {_questionIndex + 1} de {_questions.Count}";
        QuizPrompt.Text = _questions[_questionIndex].Prompt;
        AnswerBox.Clear();
        QuizError.Text = string.Empty;
        AnswerBox.Focus();
    }

    private void Answer_Click(object sender, RoutedEventArgs e)
    {
        if (_questions.Count == 0 || _questionIndex >= _questions.Count) return;
        if (string.IsNullOrWhiteSpace(AnswerBox.Text))
        {
            QuizError.Text = "Escriba una respuesta antes de continuar.";
            AnswerBox.Focus();
            return;
        }
        var question = _questions[_questionIndex];
        if (TextNormalizer.EqualsAnswer(AnswerBox.Text, question.CorrectAnswer))
            _correct++;
        else
        {
            var languageName = question.DirectionLanguage == TargetLanguage.English ? "Inglés" : "Francés";
            var direction = question.SpanishToTarget ? $"Español–{languageName}" : $"{languageName}–Español";
            _mistakes.Add(new Mistake(direction,
                question.Prompt, AnswerBox.Text, question.CorrectAnswer));
        }
        _questionIndex++;
        ShowQuestion();
    }

    private void FinalizeQuiz()
    {
        if (_activeList is null) return;
        var result = new QuizResult(Guid.NewGuid(), _activeList.Id, _activeList.Name, _activeList.Language,
            DateTimeOffset.UtcNow, _correct, _questions.Count - _correct, _mistakes.ToArray());
        _repository.SaveResult(result);
        QuizPrompt.Text = $"Resultado final: {_correct} correctas y {result.Incorrect} incorrectas.";
        QuizProgress.Text = "Cuestionario terminado";
        AnswerBox.IsEnabled = false;
        RefreshResults();
    }

    private void RefreshResults_Click(object sender, RoutedEventArgs e) => RefreshResults();

    private void RefreshResults()
    {
        _results = _repository.GetResults();
        ResultList.Items.Clear();
        foreach (var result in _results)
            ResultList.Items.Add($"{result.CompletedAt.LocalDateTime:g} — {result.ListName}: {result.Correct}/{result.Correct + result.Incorrect}");
    }

    private void ResultList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ResultList.SelectedIndex < 0 || ResultList.SelectedIndex >= _results.Count) return;
        var result = _results[ResultList.SelectedIndex];
        var builder = new StringBuilder();
        builder.AppendLine($"{result.Correct} correctas, {result.Incorrect} incorrectas");
        if (result.Mistakes.Count == 0) builder.AppendLine("Sin errores.");
        foreach (var mistake in result.Mistakes)
            builder.AppendLine($"Dirección: {mistake.Direction}. «{mistake.Prompt}» — su respuesta: «{mistake.LearnerAnswer}»; respuesta correcta: «{mistake.CorrectAnswer}».");
        ResultDetails.Text = builder.ToString();
    }

    private void DeleteResult_Click(object sender, RoutedEventArgs e)
    {
        if (ResultList.SelectedIndex < 0 || ResultList.SelectedIndex >= _results.Count) return;
        var result = _results[ResultList.SelectedIndex];
        if (MessageBox.Show("¿Eliminar solo este resultado y sus errores?", "Confirmar eliminación",
            MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
        {
            _repository.DeleteResult(result.Id);
            RefreshResults();
        }
    }

    private void ResetResults_Click(object sender, RoutedEventArgs e)
    {
        if (MessageBox.Show("¿Restablecer todo el historial de resultados? Las listas y palabras se conservarán.",
            "Confirmar restablecimiento", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
        {
            _repository.ResetResults();
            RefreshResults();
        }
    }
}
