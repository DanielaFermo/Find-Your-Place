using System;
using System.Collections.Generic;
using System.Text;

namespace FindYourPlace.Model
{

    public class CountryName
    {
        //json to obj -creatting propreties accessing API data binding 
        public string Common { get; set; } = ""; 
        public string Official { get; set; } = "";
    }
    public class CountryFlags
    {
        public string Png { get; set; } = "";
    }
    public class Country
    {
        public CountryName Name { get; set; } = new();
        public string Region { get; set; } = "";
        public List<string> Capital { get; set; } = new();
        public long Population { get; set; }
        public CountryFlags Flags { get; set; } = new();


    }
}
