using FindYourPlace.Model;

namespace FindYourPlace.View;

public partial class CountryDetailPage : ContentPage
{
	public CountryDetailPage(Country country) //this constructor recebs a obj Country called country 
	{
		InitializeComponent();
		BindingContext = country;//the data needed for this page is here
	}
}