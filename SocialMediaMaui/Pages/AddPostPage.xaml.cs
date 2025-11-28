using SocialMediaMaui.ViewModels;

namespace SocialMediaMaui.Pages;

public partial class AddPostPage : ContentPage
{
	public AddPostPage(SavePostViewModel savePostViewModel)
	{
		InitializeComponent();
		BindingContext = savePostViewModel;
	}
}