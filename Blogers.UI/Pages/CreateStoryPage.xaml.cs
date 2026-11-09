using Blogers.UI.ViewModels;

namespace Blogers.UI.Pages;

public partial class CreateStoryPage : ContentPage
{
    public CreateStoryPage(CreateStoryPageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}