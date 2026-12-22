//Preferences UserName and UserPath (name and avatar)

namespace FindYourPlace.View;

public partial class HomePage : ContentPage
{
	public HomePage()
	{
		InitializeComponent();
	}

	private async void OnSaveClicked(object sender, EventArgs e)
	{
		string name = NameEntry.Text?.Trim() ?? "";

		if(name == "")
		{
			await DisplayAlertAsync("Invalid name", "Try again", "ok");
			return;
		}

		Preferences.Set("UserName", name); //saves it key value
		await DisplayAlertAsync("User Name" , $"{name} Saved! " , "ok ");


	}


	private async void OnChoosePictureClicked(object sender, EventArgs e)
	{
		try
		{
			//FilePicker.PickAsync does all the work of opening the window to select the image 
			var result = await FilePicker.PickAsync(new PickOptions
			{
				PickerTitle = "Choose a avatar",
				FileTypes = FilePickerFileType.Images
			});
			if (result == null)
			{
				return;
			}
			string newPath = Path.Combine(FileSystem.AppDataDirectory, "user.png" );
			//copies the picture to a folder so it stays there even after closing in it 
			//using means using this then closing it it garantee the dispose is called 
			using (var source = await result.OpenReadAsync())//opens the picture
			using (var dest = File.Create(newPath))//creats a new file 
			{
				await source.CopyToAsync(dest);//copies the bits from the original picture to user.png
			}
			Preferences.Set("UserPath", newPath);
			UserImg.Source = ImageSource.FromFile(newPath);//just give the source for the x:name image


		}
		catch (Exception)
		{
			await DisplayAlertAsync("Error!", "Image not found", "ok");
		}
	}

	//onAppering -> will put the user image na name in the screan even after being closed 
    protected override void OnAppearing()
    {
        base.OnAppearing();
		NameEntry.Text = Preferences.Get("UserName", "");
		//
		string path = Preferences.Get("UserPath","");
		if(path !="" && File.Exists(path))
		{
			UserImg.Source = ImageSource.FromFile(path);
		}
    }


}