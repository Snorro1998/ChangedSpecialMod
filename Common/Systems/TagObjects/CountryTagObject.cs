using System.Collections.Generic;

namespace ChangedSpecialMod.Common.Systems.TagObjects
{
    public class CountryTagObject : TagObject
    {
        public string nationalityName = null;
        public string fromCountry = null;
        public string subregion = null;
        public string continent = null;
        public bool nameThe = false;
        public bool isReal = true;
        public bool isIsland = false;
        public bool isProvince = false;
        public bool isRegion = false;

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
                new CountryTagObject() { name = "Armenia", subregion = "Eastern Europe", nationalityName = "Armenian", fromCountry = "Armenian" },
                new CountryTagObject() { name = "Azerbaijan", subregion = "Eastern Europe" },
                new CountryTagObject() { name = "Belarus", subregion = "Eastern Europe" },
                new CountryTagObject() { name = "Bulgaria", subregion = "Eastern Europe", nationalityName = "Bulgarian", fromCountry = "Bulgarian" },
                new CountryTagObject() { name = "Hungary", subregion = "Eastern Europe", nationalityName = "Hungarian", fromCountry = "Hungarian" },
                new CountryTagObject() { name = "Poland", subregion = "Eastern Europe", nationalityName = "Pole", fromCountry = "Polish" },
                new CountryTagObject() { name = "Romania", subregion = "Eastern Europe", nationalityName = "Romanian" },
                new CountryTagObject() { name = "Russia", subregion = "Eastern Europe", nationalityName = "Russian" },

                // Northern Europe
                new CountryTagObject() { name = "Denmark", subregion = "Northern Europe" },
                new CountryTagObject() { name = "Estonia", subregion = "Northern Europe" },
                new CountryTagObject() { name = "Finland", subregion = "Northern Europe" },
                new CountryTagObject() { name = "Iceland", subregion = "Northern Europe" },
                new CountryTagObject() { name = "Latvia", subregion = "Northern Europe" },
                new CountryTagObject() { name = "Norway", subregion = "Northern Europe" },
                new CountryTagObject() { name = "Sweden", subregion = "Northern Europe", nationalityName = "Swede", fromCountry = "Swedish" },

                // Southern Europe
                new CountryTagObject() { name = "Albania", subregion = "Southern Europe"},
                new CountryTagObject() { name = "Croatia", subregion = "Southern Europe" },
                new CountryTagObject() { name = "Greece", subregion = "Southern Europe" },
                new CountryTagObject() { name = "Italy", subregion = "Southern Europe", nationalityName = "Italian", fromCountry = "Italian" },
                new CountryTagObject() { name = "Portugal", subregion = "Southern Europe" },
                new CountryTagObject() { name = "Spain", subregion = "Southern Europe", nationalityName = "Spaniard", fromCountry = "Spanish" },

                // Western Europe
                new CountryTagObject() { name = "Austria", subregion = "Western Europe" },
                new CountryTagObject() { name = "Belgium", subregion = "Western Europe" },
                new CountryTagObject() { name = "France", subregion = "Western Europe", nationalityName = "Frenchman", fromCountry = "French" },
                new CountryTagObject() { name = "Germany", subregion = "Western Europe", nationalityName = "German", fromCountry = "German" },
                new CountryTagObject() { name = "Liechtenstein", subregion = "Western Europe" },
                new CountryTagObject() { name = "Luxembourg", subregion = "Western Europe" },
                new CountryTagObject() { name = "Monaco", subregion = "Western Europe" },
                new CountryTagObject() { name = "Netherlands", subregion = "Western Europe", nationalityName = "Dutchman", fromCountry = "Dutch" },
                new CountryTagObject() { name = "Switzerland", subregion = "Western Europe" },
            };

            countriesAmerica = new List<CountryTagObject>()
            {
                // Northern America
                new CountryTagObject() { name = "Bermuda", subregion = "Northern America" },
                new CountryTagObject() { name = "Canada", subregion = "Northern America" },
                new CountryTagObject() { name = "Greenland", subregion = "Northern America" },
                new CountryTagObject() { name = "Saint Pierre and Miquelon", subregion = "Northern America" },
                new CountryTagObject() { name = "America", nationalityName = "American", fromCountry = "Dutch"},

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
                new CountryTagObject() { name = "Brazil", subregion = "South America", nationalityName = "Brazilian", fromCountry = "Brazilian" },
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
                new CountryTagObject() { name = "Somalia", subregion = "Eastern Africa", nationalityName = "Somalian", fromCountry = "Somalian" },
                new CountryTagObject() { name = "Tanzania", subregion = "Eastern Africa" },
                new CountryTagObject() { name = "Zambia", subregion = "Eastern Africa" },
                new CountryTagObject() { name = "Zimbabwe", subregion = "Eastern Africa" },

                // Northern Africa
                new CountryTagObject() { name = "Algeria", subregion = "Northern Africa" },
                new CountryTagObject() { name = "Egypt", subregion = "Northern Africa" },
                new CountryTagObject() { name = "Libya", subregion = "Northern Africa" },
                new CountryTagObject() { name = "Morocco", subregion = "Northern Africa", nationalityName = "Moroccon", fromCountry = "Moroccon" },
                new CountryTagObject() { name = "Sudan", subregion = "Northern Africa" },
                new CountryTagObject() { name = "Tunesia", subregion = "Northern Africa" },

                // Southern Africa
                new CountryTagObject() { name = "Botswana", subregion = "Southern Africa" },
                new CountryTagObject() { name = "Eswatini", subregion = "Southern Africa" }, // Swaziland
                new CountryTagObject() { name = "Namibia", subregion = "Southern Africa" },
                
                // Western Africa
                new CountryTagObject() { name = "Ghana", subregion = "Western Africa" },
                new CountryTagObject() { name = "Mauritania", subregion = "Western Africa" },
                new CountryTagObject() { name = "Nigeria", subregion = "Western Africa", nationalityName = "Nigerian", fromCountry = "Nigerian" },
                new CountryTagObject() { name = "Senegal", subregion = "Western Africa" },
                new CountryTagObject() { name = "Togo", subregion = "Western Africa" },
            };

            countriesAsia = new List<CountryTagObject>()
            {
                // Eastern Asia
                new CountryTagObject() { name = "China", subregion = "Eastern Asia", nationalityName = "Chinese", fromCountry = "Chinese" },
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
                new CountryTagObject() { name = "India", subregion = "Southern Asia", nationalityName = "Indian", fromCountry = "Indian" },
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

            var countriesLOTR = new List<CountryTagObject>()
            {
                new CountryTagObject() { name = "Arnor" },
                new CountryTagObject() { name = "Eriandor" },
                new CountryTagObject() { name = "Forodwaith" },
                new CountryTagObject() { name = "Gondor" },
                new CountryTagObject() { name = "Mordor" },
                new CountryTagObject() { name = "Rohan" },
            };

            foreach (var elem in countriesLOTR)
            {
                elem.continent = "Middle-earth";
                elem.isRegion = true;
                elem.isReal = false;
            }

            var countriesPokemon = new List<CountryTagObject>()
            {
                new CountryTagObject() { name = "Kanto", },
                new CountryTagObject() { name = "Johto", },
                new CountryTagObject() { name = "Hoenn", },
                new CountryTagObject() { name = "Sinnoh", },
                new CountryTagObject() { name = "Unova", },
                new CountryTagObject() { name = "Kalos", },
                new CountryTagObject() { name = "Alola", },
                new CountryTagObject() { name = "Galar", },
                new CountryTagObject() { name = "Paldea", },
            };

            foreach (var elem in countriesPokemon)
            {
                elem.continent = "The Pokemon World";
                elem.isRegion = true;
                elem.isReal = false;
            }

            var countriesRS = new List<CountryTagObject>()
            {
                new CountryTagObject() { name = "Asgarnia", },
                //new CountryTagObject() { name = "Feldip Hills", },
                //new CountryTagObject() { name = "Fremennik Province", },
                new CountryTagObject() { name = "Kandarin", },
                //new CountryTagObject() { name = "Kharidian Desert", },
                new CountryTagObject() { name = "Misthalin", },
                new CountryTagObject() { name = "Morytania", },
                new CountryTagObject() { name = "Tirwannwn", },
                //new CountryTagObject() { name = "Troll Country", },
                //new CountryTagObject() { name = "Wilderness", },
            };

            foreach (var elem in countriesRS)
            {
                elem.continent = "Gielinor";
                elem.isRegion = true;
                elem.isReal = false;
            }

            var countriesTES = new List<CountryTagObject>()
            {
                new CountryTagObject() { name = "Cyrodiil" },
                new CountryTagObject() { name = "Elsweyr" },
                new CountryTagObject() { name = "Morrowind" },
                new CountryTagObject() { name = "Skyrim" },
                new CountryTagObject() { name = "Summerset Isles", nameThe = true },
                new CountryTagObject() { name = "Valenwood" },
            };

            foreach (var elem in countriesTES)
            {
                elem.continent = "Tamriel";
                elem.isProvince = true;
                elem.isReal = false;
            }

            countriesOther = new List<CountryTagObject>()
            {
                new CountryTagObject() { name = "Antarctica", },

                // Digimon
                new CountryTagObject() { name = "The Digital World", },

                // Narnia
                new CountryTagObject() { name = "Narnia", },
                
                // Marvel
                new CountryTagObject() { name = "Wakanda", },
                new CountryTagObject() { name = "Latveria", },

                // GOT
                new CountryTagObject() { name = "Westeros", },

                // Dune
                new CountryTagObject() { name = "Arrakis", },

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

            foreach (var elem in countriesOther)
            {
                elem.isReal = false;
            }

            elements = [
                .. countriesEurope,
                .. countriesAfrica,
                .. countriesAsia,
                .. countriesAustralia,
                .. countriesAmerica,
                .. countriesLOTR,
                .. countriesPokemon,
                .. countriesRS,
                .. countriesTES,
                .. countriesOther
            ];
        }
    }
}
