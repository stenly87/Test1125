using CommunityToolkit.Mvvm.ComponentModel;
using TestApplication.DB;

namespace TestApplication.ViewModels;

public partial class ResultWindowViewModel : ViewModelBase
{
    [ObservableProperty] Result _result;
    [ObservableProperty] string _title;

    public ResultWindowViewModel(Result result, string testTitle)
    {
        Result = result;
        Title =  testTitle;
    }
}