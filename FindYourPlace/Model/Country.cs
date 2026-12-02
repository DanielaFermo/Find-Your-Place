using System;
using System.Collections.Generic;
using System.Text;

namespace FindYourPlace.Model
{
    //c# can have many classes diferente from java that only has one
    public class CountryName
    {
        //json to obj -creatting propreties accessing API data binding 
        public string Common { get; set; } = ""; //set deseralize put values in JSON obj
        public string Official { get; set; } = "";//serialize reads the values and save it in the file/cache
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

        //text string "" numb int long double []List of something {}class

    }
}
