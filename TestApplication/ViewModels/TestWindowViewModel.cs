using System;
using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TestApplication.DB;

namespace TestApplication.ViewModels;

public partial class TestWindowViewModel : ViewModelBase
{
    [ObservableProperty] private string _username;
    [ObservableProperty] List<Question> _questions;
    [ObservableProperty] string _title;
    [ObservableProperty] Question _selectedQuestion;
    
    Dictionary<Question, char?> answers = new();

    [ObservableProperty] private bool? selectA;
    [ObservableProperty] private bool? selectB;
    [ObservableProperty] private bool? selectC;

    partial void OnSelectAChanged(bool? value)
    {
        if (value == true)
            answers[SelectedQuestion] = 'A';
    }
    partial void OnSelectBChanged(bool? value)
    {
        if (value == true)
            answers[SelectedQuestion] = 'B';
    }
    partial void OnSelectCChanged(bool? value)
    {
        if (value == true)
            answers[SelectedQuestion] = 'C';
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
        TestData test)
    {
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
}