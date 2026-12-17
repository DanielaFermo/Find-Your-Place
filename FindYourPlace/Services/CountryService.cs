using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using FindYourPlace.Model; //import

// goes and get the list of contries in the internet transforms it in a object Country;


namespace FindYourPlace.Services
{
    class CountryService
    {
        HttpClient client= new HttpClient();
        string url = "https://restcountries.com/v3.1/all?fields=name,capital,region,population,flags";

        //metod that gives back a list of contries async + task so that the app doesnt block  
        public async Task<List<Country>> GetCountriesAsync()
        {
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            string json = await client.GetStringAsync(url); //saves it as a string 
            var data = JsonSerializer.Deserialize<List<Country>>(json, options );// converts the text in a list
            return data;//return the list 
        }

    }
}
