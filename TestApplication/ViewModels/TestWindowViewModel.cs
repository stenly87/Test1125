using System;
using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TestApplication.DB;
using TestApplication.Views;

namespace TestApplication.ViewModels;

public partial class TestWindowViewModel : ViewModelBase
{
    private readonly ResultRepository _resultRepository;
    private readonly TestData _test;
    [ObservableProperty] private string _username;
    [ObservableProperty] List<Question> _questions;
    [ObservableProperty] string _title;
    [ObservableProperty] Question _selectedQuestion;
    
    Dictionary<Question, char?> answers = new();

    [ObservableProperty] private bool? selectA;
    [ObservableProperty] private bool? selectB;
    [ObservableProperty] private bool? selectC;

    [ObservableProperty] private bool _allAnswerDone;

    void CheckAllAnswersDone()
    {
        AllAnswerDone = !answers.ContainsValue(null);
    }

    partial void OnSelectAChanged(bool? value)
    {
        if (value == true)
        {
            answers[SelectedQuestion] = 'A';
            CheckAllAnswersDone();
        }
    }
    partial void OnSelectBChanged(bool? value)
    {
        if (value == true)
        {
            answers[SelectedQuestion] = 'B';
            CheckAllAnswersDone();
        }
    }
    partial void OnSelectCChanged(bool? value)
    {
        if (value == true)
        {
            answers[SelectedQuestion] = 'C';
            CheckAllAnswersDone();
        }
    }

    partial void OnSelectedQuestionChanged(Question value)
    {
        switch (answers[SelectedQuestion])
        {
            case null:
                SelectA = null;
                SelectB = null;
                SelectC = null;
                break;
            case 'A':
                SelectA = true;
                break;
            case 'B':
                SelectB = true;
                break;
            case 'C':
                SelectC = true;
                break;
        }

    }

    public TestWindowViewModel(
        QuestionRepository repository,
        ResultRepository resultRepository,
        TestData test)
    {
        _resultRepository = resultRepository;
        _test = test;
        Questions = repository.GetQuestionsByTest(test);
        Title = test.Title;
        Questions.ForEach(s=>answers.Add(s, null));
    }

    [RelayCommand]
    public void Previous()
    {
        if (SelectedQuestion == null)
        {
            SelectedQuestion = Questions.First();
        }
        else
        {
            int index = Questions.IndexOf(SelectedQuestion) - 1;
            if (index < 0)
                index = 0;
            SelectedQuestion = Questions[index];
        }
    }

    [RelayCommand]
    public void Next()
    {
        if (SelectedQuestion == null)
            SelectedQuestion = Questions.First();
        else
        {
            int index = Questions.IndexOf(SelectedQuestion) + 1;
            if (index > Questions.Count - 1)
                index = Questions.Count - 1;
            SelectedQuestion = Questions[index];
        }
    }

    [RelayCommand]
    public void EndTest()
    {
        Result result = CalculateResult();
        _resultRepository.InsertResult(result);
        ResultWindow win = new();
        ResultWindowViewModel vm = new(result, Title);
        win.DataContext = vm;
        win.Show();
    }

    private Result CalculateResult()
    {
        Result result = new Result();
        result.Date = DateTime.Now;
        result.Username = Username;
        result.TestId = _test.Id;
        double right = 100.0 / Questions.Count;
        foreach (var q in Questions)
        {
            if (answers[q] == q.CorrectOption)
                result.Score += right;
        }
        result.Grade = result.Score switch
        {
            >= 90 => "5",
            >= 70 => "4",
            >= 50 => "3",
            _ => "2"
        };
        return result;
    }
}