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

    public class Currency
    {
        public string Code { get; set; } = "";
        public string Name { get; set; } = "";
        public string Symbol { get; set; } = "";
    }


    public class Country
    {
        public string Subregion { get; set; }="";
        public double Area { get; set; }
        public string Cca3 { get; set; } = "";

        public List<string> Languages { get; set; } = new();
        public List<Currency> Currency { get; set; } = new();

        public CountryName Name { get; set; } = new();// obj so I need to create a obj 
        public string Region { get; set; } = "";
        public List<string> Capital { get; set; } = new(); //it can have 2 languages thats why is a array
        public long Population { get; set; }
        public CountryFlags Flags { get; set; } = new();//obj so I need to create obj

    }
}
