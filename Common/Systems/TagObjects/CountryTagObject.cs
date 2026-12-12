using System.Collections.Generic;

namespace ChangedSpecialMod.Common.Systems.TagObjects
{
    public class CountryTagObject : TagObject
    {
        public string nationalityName = null;
        public string subregion = null;
        public bool isIsland = false;

        public CountryTagObject() : base()
        {
            tagCategory = "Country";
        }
    }

    public class CountryTagObjectList : TagObjectList<CountryTagObject>
    {
        public List<CountryTagObject> countriesEurope;
        public List<CountryTagObject> countriesAmerica;
        public List<CountryTagObject> countriesAfrica;
        public List<CountryTagObject> countriesAsia;
        public List<CountryTagObject> countriesAustralia;
        public List<CountryTagObject> countriesOther;

        public override void Init() 
        {
            countriesEurope = new List<CountryTagObject>()
            {
                // Eastern Europe
                new CountryTagObject() { name = "Armenia", subregion = "Eastern Europe" },
                new CountryTagObject() { name = "Azerbaijan", subregion = "Eastern Europe" },
                new CountryTagObject() { name = "Belarus", subregion = "Eastern Europe" },
                new CountryTagObject() { name = "Bulgaria", subregion = "Eastern Europe" },
                new CountryTagObject() { name = "Hungary", subregion = "Eastern Europe" },
                new CountryTagObject() { name = "Poland", subregion = "Eastern Europe" },
                new CountryTagObject() { name = "Romania", subregion = "Eastern Europe" },
                new CountryTagObject() { name = "Russia", subregion = "Eastern Europe" },

                // Northern Europe
                new CountryTagObject() { name = "Denmark", subregion = "Northern Europe" },
                new CountryTagObject() { name = "Estonia", subregion = "Northern Europe" },
                new CountryTagObject() { name = "Finland", subregion = "Northern Europe" },
                new CountryTagObject() { name = "Iceland", subregion = "Northern Europe" },
                new CountryTagObject() { name = "Latvia", subregion = "Northern Europe" },
                new CountryTagObject() { name = "Norway", subregion = "Northern Europe" },
                new CountryTagObject() { name = "Sweden", subregion = "Northern Europe" },

                // Southern Europe
                new CountryTagObject() { name = "Albania", subregion = "Southern Europe"},
                new CountryTagObject() { name = "Croatia", subregion = "Southern Europe" },
                new CountryTagObject() { name = "Greece", subregion = "Southern Europe" },
                new CountryTagObject() { name = "Italy", subregion = "Southern Europe" },
                new CountryTagObject() { name = "Portugal", subregion = "Southern Europe" },
                new CountryTagObject() { name = "Spain", subregion = "Southern Europe"  },

                // Western Europe
                new CountryTagObject() { name = "Austria", subregion = "Western Europe" },
                new CountryTagObject() { name = "Belgium", subregion = "Western Europe" },
                new CountryTagObject() { name = "France", subregion = "Western Europe" },
                new CountryTagObject() { name = "Germany", subregion = "Western Europe" },
                new CountryTagObject() { name = "Liechtenstein", subregion = "Western Europe" },
                new CountryTagObject() { name = "Luxembourg", subregion = "Western Europe" },
                new CountryTagObject() { name = "Monaco", subregion = "Western Europe" },
                new CountryTagObject() { name = "Netherlands", subregion = "Western Europe" },
                new CountryTagObject() { name = "Switzerland", subregion = "Western Europe" },
            };

            countriesAmerica = new List<CountryTagObject>()
            {
                // Northern America
                new CountryTagObject() { name = "Bermuda", subregion = "Northern America" },
                new CountryTagObject() { name = "Canada", subregion = "Northern America" },
                new CountryTagObject() { name = "Greenland", subregion = "Northern America" },
                new CountryTagObject() { name = "Saint Pierre and Miquelon", subregion = "Northern America" },
                new CountryTagObject() { name = "America", },

                // Caribbean
                new CountryTagObject() { name = "Aruba", subregion = "Caribbean", isIsland = true },
                new CountryTagObject() { name = "Barbados", subregion = "Caribbean", isIsland = true },
                new CountryTagObject() { name = "Cuba", subregion = "Caribbean", isIsland = true },
                new CountryTagObject() { name = "Curaçao", subregion = "Caribbean", isIsland = true },
                new CountryTagObject() { name = "Grenada", subregion = "Caribbean", isIsland = true },
                new CountryTagObject() { name = "Guadeloupe", subregion = "Caribbean", isIsland = true },
                new CountryTagObject() { name = "Jamaica", subregion = "Caribbean", isIsland = true },
                new CountryTagObject() { name = "Puerto Rico", subregion = "Caribbean", isIsland = true },
                new CountryTagObject() { name = "Saint Lucia", subregion = "Caribbean", isIsland = true },

                // South America
                new CountryTagObject() { name = "Argentina", subregion = "South America" },
                new CountryTagObject() { name = "Bolivia", subregion = "South America" },
                new CountryTagObject() { name = "Brazil", subregion = "South America" },
                new CountryTagObject() { name = "Chile", subregion = "South America"  },
                new CountryTagObject() { name = "Colombia", subregion = "South America"  },
                new CountryTagObject() { name = "Peru", subregion = "South America"  },
                new CountryTagObject() { name = "Venezuela", subregion = "South America"  },

            };

            countriesAfrica = new List<CountryTagObject>()
            {
                // Central Africa
                new CountryTagObject() { name = "Angola", subregion = "Central Africa" },
                new CountryTagObject() { name = "Congo", subregion = "Central Africa" },
                new CountryTagObject() { name = "Chad", subregion = "Central Africa" },
                new CountryTagObject() { name = "Gabon", subregion = "Central Africa" },

                // Eastern Africa
                new CountryTagObject() { name = "Ethiopia", subregion = "Eastern Africa" },
                new CountryTagObject() { name = "Madagascar", subregion = "Eastern Africa", isIsland = true },
                new CountryTagObject() { name = "Mali", subregion = "Eastern Africa" },
                new CountryTagObject() { name = "Mauritius", subregion = "Eastern Africa", isIsland = true },
                new CountryTagObject() { name = "Mozambique", subregion = "Eastern Africa" },
                new CountryTagObject() { name = "Réunion", subregion = "Eastern Africa", isIsland = true },
                new CountryTagObject() { name = "Somalia", subregion = "Eastern Africa" },
                new CountryTagObject() { name = "Tanzania", subregion = "Eastern Africa" },
                new CountryTagObject() { name = "Zambia", subregion = "Eastern Africa" },
                new CountryTagObject() { name = "Zimbabwe", subregion = "Eastern Africa" },

                // Northern Africa
                new CountryTagObject() { name = "Algeria", subregion = "Northern Africa" },
                new CountryTagObject() { name = "Egypt", subregion = "Northern Africa" },
                new CountryTagObject() { name = "Libya", subregion = "Northern Africa" },
                new CountryTagObject() { name = "Morocco", subregion = "Northern Africa" },
                new CountryTagObject() { name = "Sudan", subregion = "Northern Africa" },
                new CountryTagObject() { name = "Tunesia", subregion = "Northern Africa" },

                // Southern Africa
                new CountryTagObject() { name = "Botswana", subregion = "Southern Africa" },
                new CountryTagObject() { name = "Eswatini", subregion = "Southern Africa" }, // Swaziland
                new CountryTagObject() { name = "Namibia", subregion = "Southern Africa" },
                
                // Western Africa
                new CountryTagObject() { name = "Ghana", subregion = "Western Africa" },
                new CountryTagObject() { name = "Mauritania", subregion = "Western Africa" },
                new CountryTagObject() { name = "Nigeria", subregion = "Western Africa" },
                new CountryTagObject() { name = "Senegal", subregion = "Western Africa" },
                new CountryTagObject() { name = "Togo", subregion = "Western Africa" },
            };

            countriesAsia = new List<CountryTagObject>()
            {
                // Eastern Asia
                new CountryTagObject() { name = "China", subregion = "Eastern Asia" },
                new CountryTagObject() { name = "Hong Kong", subregion = "Eastern Asia" },
                new CountryTagObject() { name = "Macao", subregion = "Eastern Asia" },
                new CountryTagObject() { name = "North Korea", subregion = "Eastern Asia" },
                new CountryTagObject() { name = "Japan", subregion = "Eastern Asia" },
                new CountryTagObject() { name = "Mongolia", subregion = "Eastern Asia" },
                new CountryTagObject() { name = "South Korea", subregion = "Eastern Asia" },

                // Central Asia
                new CountryTagObject() { name = "Kazakhstan", subregion = "Central Asia" },
                

                // Southern Asia
                new CountryTagObject() { name = "Afghanistan", subregion = "Southern Asia" },
                new CountryTagObject() { name = "Bangladesh", subregion = "Southern Asia" },
                new CountryTagObject() { name = "Bhutan", subregion = "Southern Asia" },
                new CountryTagObject() { name = "India", subregion = "Southern Asia" },
                new CountryTagObject() { name = "Iran", subregion = "Southern Asia" },
                new CountryTagObject() { name = "Maldives", subregion = "Southern Asia" },
                new CountryTagObject() { name = "Nepal", subregion = "Southern Asia" },
                new CountryTagObject() { name = "Pakistan", subregion = "Southern Asia" },
                new CountryTagObject() { name = "Sri Lanka", subregion = "Southern Asia" },

                // South-eastern Asia
                new CountryTagObject() { name = "Cambodia", subregion = "South-eastern Asia" },
                new CountryTagObject() { name = "Indonesia", subregion = "South-eastern Asia" },
                new CountryTagObject() { name = "Myanmar", subregion = "South-eastern Asia" },
                new CountryTagObject() { name = "Singapore", subregion = "South-eastern Asia" },
                new CountryTagObject() { name = "Thailand", subregion = "South-eastern Asia" },
                new CountryTagObject() { name = "Vietnam", subregion = "South-eastern Asia" },
            };

            countriesAustralia = new List<CountryTagObject>()
            {
                new CountryTagObject() { name = "Australia", },

                // Melanesia
                new CountryTagObject() { name = "Fiji", subregion = "Melanesia", isIsland = true },
                new CountryTagObject() { name = "New Caledonia", subregion = "Melanesia", isIsland = true },
                new CountryTagObject() { name = "Papua", subregion = "Melanesia", isIsland = true },
                new CountryTagObject() { name = "Papua New Guinea", subregion = "Melanesia", isIsland = true },
                new CountryTagObject() { name = "Solomon Islands", subregion = "Melanesia", isIsland = true },
                new CountryTagObject() { name = "Vanuatu", subregion = "Melanesia", isIsland = true },

                // Micronesia
                new CountryTagObject() { name = "Guam", subregion = "Micronesia", isIsland = true },
                new CountryTagObject() { name = "Kiribati", subregion = "Micronesia", isIsland = true },
                new CountryTagObject() { name = "Naoero", subregion = "Micronesia", isIsland = true },
                new CountryTagObject() { name = "Palau", subregion = "Micronesia", isIsland = true },

                // Polynesia
                new CountryTagObject() { name = "Hawaii", subregion = "Polynesia", isIsland = true },
                new CountryTagObject() { name = "Easter Island", subregion = "Polynesia", isIsland = true },
                new CountryTagObject() { name = "Samoa", subregion = "Polynesia", isIsland = true },
                new CountryTagObject() { name = "Tokelau", subregion = "Polynesia", isIsland = true },
                new CountryTagObject() { name = "Tonga", subregion = "Polynesia", isIsland = true },
                new CountryTagObject() { name = "Tuvalu", subregion = "Polynesia", isIsland = true },
            };

            countriesOther = new List<CountryTagObject>()
            {
                new CountryTagObject() { name = "Antarctica", },

                /*
                new CountryTagObject() { name = "Mexico",  },
                new CountryTagObject() { name = "Saudi Arabia",  },
                new CountryTagObject() { name = "South Africa",  },
                new CountryTagObject() { name = "Turkey",  },
                */

                // Pokemon
                new CountryTagObject() { name = "Kanto", },
                new CountryTagObject() { name = "Johto", },
                new CountryTagObject() { name = "Hoenn", },
                new CountryTagObject() { name = "Sinnoh", },
                new CountryTagObject() { name = "Unova", },
                new CountryTagObject() { name = "Kalos", },
                new CountryTagObject() { name = "Alola", },
                new CountryTagObject() { name = "Galar", },
                new CountryTagObject() { name = "Paldea", },

                // Digimon
                new CountryTagObject() { name = "The Digital World", },

                // Narnia
                new CountryTagObject() { name = "Narnia", },
                
                // Marvel
                new CountryTagObject() { name = "Wakanda", },
                new CountryTagObject() { name = "Latveria", },

                // LOTR
                new CountryTagObject() { name = "Gondor", },
                new CountryTagObject() { name = "Middle Earth", },
                new CountryTagObject() { name = "Mordor", },

                // GOT
                new CountryTagObject() { name = "Westeros", },

                // Dune
                new CountryTagObject() { name = "Arrakis", },

                // TES
                new CountryTagObject() { name = "Tamriel", },

                // TLOZ
                new CountryTagObject() { name = "Hyrule", },

                // WOW
                new CountryTagObject() { name = "Azeroth", },

                // Other
                new CountryTagObject() { name = "Atlantis", },
                new CountryTagObject() { name = "Hell", },
                new CountryTagObject() { name = "Oz", },
                new CountryTagObject() { name = "Wonderland", },
                
                // Ancient
                new CountryTagObject() { name = "Babylonia", },
                new CountryTagObject() { name = "Macedonia", },
                new CountryTagObject() { name = "Persia", },
            };

            elements = [
                .. countriesEurope,
                .. countriesAfrica,
                .. countriesAsia,
                .. countriesAustralia,
                .. countriesOther
            ];
        }
    }
}
