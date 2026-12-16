using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using FindYourPlace.Model;


namespace FindYourPlace.Services
{
    class CountryService
    {
        HttpClient client= new HttpClient();
        string url = "https://restcountries.com/v3.1/all?fields=name,capital,region,population,flags";

        public async Task<List<Country>> GetCountriesAsync()
        {
            string json = await client.GetStringAsync(url);
            var data = JsonSerializer.Deserialize<List<Country>>(json);
            return data;
        }

    }
}
