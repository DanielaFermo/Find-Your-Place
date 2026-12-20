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

}