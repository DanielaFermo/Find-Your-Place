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
        string url = "https://raw.githubusercontent.com/DonH-ITS/jsonfiles/main/countries-2026.json";


        public async Task<List<Country>> GetCountriesAsync()
        {
            //ignores case 
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive=true };
            //saves the path to the json file and file name
            string path = Path.Combine(FileSystem.AppDataDirectory, "countries2026");
            //string empty
            string json;

            //if file exists reads it (even if is no internt)
            if (File.Exists(path))
            {     
                json = await File.ReadAllTextAsync(path);
            }
            else
            {
                json = await client.GetStringAsync(url);
                
                //saves it in the file for next time 
                await File.WriteAllTextAsync(path, json);
            }

            //deserializing the data into a list 
            var data = JsonSerializer.Deserialize<List<Country>>(json, options);

            return data;

        }

    }
}
