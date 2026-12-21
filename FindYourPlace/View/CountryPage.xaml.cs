using FindYourPlace.Services;
using FindYourPlace.Model;



namespace FindYourPlace.View;

public partial class CountryPage : ContentPage
{
	public CountryPage()
	{
		InitializeComponent();
	}

	CountryService service = new CountryService();
	List<Country> allCountries = new List<Country>();


	//overriding the onapearing method
	protected override async void OnAppearing()
	{
		base.OnAppearing();//calling the super so everthing inside onAppearing comes
		allCountries = await service.GetCountriesAsync();//method in the model-country.cs

		if(allCountries.Count == 0)
		{
			await DisplayAlertAsync("No Data", "Could not load the countries. Check you internet connections", "ok");
		}
		CountriesList.ItemsSource = allCountries; //list of data that will be showing in the collectionview 
	}

    private void OnSearchChanged(object sender, TextChangedEventArgs e)
    {
		string text = e.NewTextValue ?? ""; //if is null will be empty
		CountriesList.ItemsSource = allCountries//looking in the country list for the name of the country that has the same name or contains the same leters 
			.Where(c => c.Name.Common.Contains(text, StringComparison.OrdinalIgnoreCase)).ToList();
						//StringComparasion , doesnt care if is irl or IRL
						//to list brings the result into a list
	}


	private async void OnCountrySelected(object sender,SelectionChangedEventArgs e )
	{
		//gets the country where I pressed 
		//e = evento .CurrentSelection list .FirstOrDefault()gives the fist in the list  or null if is empty 
		//as Country converts to Country type because the Collection view saves it as a generic object
		//var country = saves the result 
		var country = e.CurrentSelection.FirstOrDefault() as Country;	

		if (country == null)
		{
			return;
		}
		//opens a new page and send it the result saved 
		await Navigation.PushAsync(new CountryDetailPage(country));
		CountriesList.SelectedItem = null;

	}


}