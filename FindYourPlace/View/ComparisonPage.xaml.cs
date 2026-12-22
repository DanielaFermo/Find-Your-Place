

using FindYourPlace.Services;

using FindYourPlace.Model;

namespace FindYourPlace.View;

public partial class ComparisonPage : ContentPage
{
	//passing the obj in the constructor so that I can use the binding, ->canceled this because didnt work as we have two bring 2 countries not just one obj 
	public ComparisonPage()
	{
		InitializeComponent();
		

	}

	CountryService service = new CountryService();
	List<Country> allCountries = new List<Country>();

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		allCountries = await service.GetCountriesAsync();

        if (allCountries.Count == 0)
        {
            await DisplayAlertAsync("No Data", "Could not load the countries. Check you internet connections", "ok");
        }
        picker1.ItemsSource = allCountries; //list of data that will be showing in the collectionview 
		picker2.ItemsSource = allCountries;
		
		//collection view picker listview -> all uses ItemSource
    }
	private void OnCountryChanged(object sender, EventArgs e)
	{
		var c1 = picker1.SelectedItem as Country;
		var c2 = picker2.SelectedItem as Country;

		if(c1!=null)
		{
			SelectedCountry1.Source = c1.FlagUrl;
			Capital1.Text = c1.CapitalText;
			Region1.Text = c1.Region;
			Area1.Text = c1.Area.ToString();
			Population1.Text = c1.Population.ToString("N0")+"km2";
			Currency1.Text = c1.CurrencyText;

        }
		if (c2 != null)
		{
            SelectedCountry2.Source = c2.FlagUrl;
			Capital2.Text = c2.CapitalText;
            Region2.Text = c2.Region;
            Area2.Text = c2.Area.ToString();
            Population2.Text = c2.Population.ToString("N0") + "km2";
            Currency2.Text = c2.CurrencyText;
        }
	}


}