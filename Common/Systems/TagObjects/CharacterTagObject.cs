using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;

namespace ChangedSpecialMod.Common.Systems.TagObjects
{
    public class CharacterTagObject : TagObject
    {
        public string lastName = null;
        public bool isMale = true;
        public string species = "human";
        public bool isFurry = false;
        public bool isAnime = false;
        public bool isFamous = false;
        public bool isReal = false;

        public string profession = null;

        public bool isFromTribe = false;
        public bool isFromKidsBook = false;
        public string tribe = null;

        public bool IsCanine()
        {
            return species == "wolf" || species == "fox" || species == "jackal";
        }

        public bool IsAnimalSpecies()
        {
            return species != "human" && species != "android" && species != "saiyan" &&
                species != "namekian" && species != "hobbit" && species != "dwarf" && species != "elf" && 
                species != "decapodian";
        }

        public CharacterTagObject() : base() { tagCategory = "Character"; }

        public string GetCharacterName()
        {
            var isDoctor = profession != null && profession == "doctor";

            if (isDoctor)
            {
                if (!string.IsNullOrWhiteSpace(lastName))
                    return $"Doctor {lastName}";
                return $"Doctor {name}";
            }

            if (!string.IsNullOrWhiteSpace(lastName))
                return $"{name} {lastName}";

            return name;
        }

        public string GetPossiveName()
        {
            var tmpName = GetCharacterName();

            // Add possessive suffix
            return tmpName.EndsWith("s", StringComparison.OrdinalIgnoreCase)
                ? $"{tmpName}'"
                : $"{tmpName}'s";
        }

        public string GetNameSpecies()
        {
            return $"{name} the {species}";
        }
    }

    public class CharacterTagObjectList : TagObjectList<CharacterTagObject>
    {
        public CharacterTagObject PickRandomMale()
        {
            var options = elements.Where(x => x.isMale).ToList();
            return Utils.SelectRandom(Main.rand, options.ToArray());
        }

        public CharacterTagObject PickRandomFemale()
        {
            var options = elements.Where(x => !x.isMale).ToList();
            return Utils.SelectRandom(Main.rand, options.ToArray());
        }

        public CharacterTagObject PickRandomDoctor()
        {
            var options = elements.Where(x => x.profession != null && x.profession == "doctor").ToList();
            return Utils.SelectRandom(Main.rand, options.ToArray());
        }

        public CharacterTagObject PickRandomTribeMember()
        {
            var options = elements.Where(x => x.isFromTribe && x.tribe != null).ToList();
            return Utils.SelectRandom(Main.rand, options.ToArray());
        }

        public CharacterTagObject PickRandomTribeMemberWithProfession()
        {
            var options = elements.Where(x => x.isFromTribe && x.tribe != null && x.profession != null).ToList();
            return Utils.SelectRandom(Main.rand, options.ToArray());
        }

        public CharacterTagObject PickRandomKidsBookCharacter()
        {
            //return Utils.SelectRandom(Main.rand, elements.Where(x => x.isFromKidsBook).ToArray());
            var nameList = new List<string>();
            nameList = [
                .. optionsNameMan,
                .. optionsNameWoman,
            ];

            var firstLettersNames = nameList.Select(x => x.ToLower()[0]).Distinct().ToList();
            //var firstLettersNames = elements.Where(x => !x.isReal && !string.IsNullOrEmpty(x.name)).Select(x => x.name.ToLower()[0]).Distinct().ToList();
            var firstLettersSpecies = elements.Where(x => !x.isReal && x.IsAnimalSpecies()).Select(x => x.species.ToLower()[0]).Distinct().ToList();
            var firstLettersTmp = new List<char>();
            firstLettersTmp.AddRange(firstLettersNames);
            firstLettersTmp.AddRange(firstLettersSpecies);
            firstLettersTmp = firstLettersTmp.Distinct().ToList();
            var firstLettersBoth = firstLettersTmp.Where(x => firstLettersNames.Contains(x) && firstLettersSpecies.Contains(x)).ToList();
            var randomLetter = Utils.SelectRandom(Main.rand, firstLettersBoth.ToArray());
            var charNameObj = Utils.SelectRandom(Main.rand, nameList.Where(x => x.ToLower()[0] == randomLetter).ToArray());
            //var charNameObj = Utils.SelectRandom(Main.rand, elements.Where(x => !x.isReal && !string.IsNullOrEmpty(x.name) && x.name.ToLower()[0] == randomLetter).ToArray());
            var charSpeciesObj = Utils.SelectRandom(Main.rand, elements.Where(x => !x.isReal && x.IsAnimalSpecies() && x.species.ToLower()[0] == randomLetter).ToArray());
            return new CharacterTagObject { name = charNameObj, species = charSpeciesObj.species };
            //return new CharacterTagObject { name = charNameObj.name, species = charSpeciesObj.species };
        }

        public override void Init()
        {
            // Avatar
            var charsATLA = new List<CharacterTagObject>()
            {
                new CharacterTagObject()
                {
                    name = "Aang",
                    profession = "avatar",
                    isFromTribe = true,
                    tribe = "Southern Air Temple"
                },

                new CharacterTagObject()
                {
                    name = "Katara",
                    isMale = false,
                    profession = "healer",
                    isFromTribe = true,
                    tribe = "Southern Water Tribe"
                },

                new CharacterTagObject()
                {
                    name = "Roku",
                    profession = "avatar"
                },

                new CharacterTagObject()
                {
                    name = "Sokka",
                    profession = "warrior",
                    isFromTribe = true,
                    tribe = "Southern Water Tribe"
                },

                new CharacterTagObject()
                {
                    name = "Zuko",
                    isFromTribe = true,
                    tribe = "Fire Nation",
                    profession = "prince"
                }
            };

            // Changed
            var charsChanged = new List<CharacterTagObject>()
            {
                new CharacterTagObject()
                {
                    name = "Puro",
                    species = "wolf",
                    isFurry = true,
                    isFamous = true
                },

                new CharacterTagObject()
                {
                    name = "K",
                    species = "wolf",
                    isFurry = true,
                    profession = "doctor",
                    isFamous = true
                },
            };

            // Despicable Me
            var charsDespicable = new List<CharacterTagObject>()
            {
                new CharacterTagObject()
                {
                    name = "Gru"
                },

                new CharacterTagObject()
                {
                    name = "Nefario",
                    profession = "doctor"
                }
            };

            // Digimon
            var charsDigimon = new List<CharacterTagObject>()
            {
                new CharacterTagObject()
                {
                    name = "Leomon",
                    species = "lion",
                    isFurry = true
                },

                new CharacterTagObject()
                {
                    name = "Renamon",
                    isMale = false,
                    species = "fox", //kitsune
                    isFurry = true,
                    isFamous = true
                },

                new CharacterTagObject()
                {
                    name = "Weregarurumon",
                    species = "wolf",
                    isFurry = true,
                    isFamous = true
                },
            };

            // Dragon Ball
            var charsDragonBall = new List<CharacterTagObject>()
            {
                new CharacterTagObject()
                {
                    name = "Bulma",
                    isMale = false,
                    profession = "engineer"
                },

                new CharacterTagObject()
                {
                    name = "Gero",
                    species = "android",
                    profession = "doctor"
                },

                new CharacterTagObject()
                {
                    name = "Goku",
                    species = "saiyan",
                    isAnime = true,
                    isFamous = true
                },

                new CharacterTagObject()
                {
                    name = "Picocolo",
                    species = "namekian",
                    isAnime = true
                },

                new CharacterTagObject()
                {
                    name = "Vegeta",
                    species = "saiyan",
                    isAnime = true,
                    isFamous = true
                }
            };

            // Elden Ring
            var charsEldenRing = new List<CharacterTagObject>()
            {
                new CharacterTagObject()
                {
                    name = "Blaidd",
                    species = "wolf",
                    isFurry = true,
                    isFamous = true
                },

                new CharacterTagObject()
                {
                    // Radagon of the Golden Order
                    name = "Radagon",
                    profession = "champion",
                    isFromTribe = true,
                    tribe = "Golden Order"
                },

                new CharacterTagObject()
                {
                    name = "Ranni",
                    isMale = false,
                    profession = "witch"
                }
            };

            // Fortnite
            var charsFortnite = new List<CharacterTagObject>()
            {
                new CharacterTagObject()
                {
                    name = "Fennix",
                    species = "fox"
                },

                new CharacterTagObject()
                {
                    name = "Volpez",
                    species = "fox"
                }
            };

            // FNAF
            var charsFNAF = new List<CharacterTagObject>()
            {
                new CharacterTagObject()
                {
                    name = "Foxy",
                    lastName = "the Pirate",
                    species = "fox",
                    isFurry = true,
                    isFamous = true,
                    profession = "pirate"
                },

                new CharacterTagObject()
                {
                    name = "Freddy",
                    lastName = "Fazbear",
                    species = "bear",
                    isFurry = true,
                    isFamous = true
                },

                new CharacterTagObject()
                {
                    name = "Michael",
                    lastName = "Afton"
                },

                new CharacterTagObject()
                {
                    name = "Roxanne",
                    lastName = "Wolf",
                    isMale = false,
                    species = "wolf",
                    isFurry = true,
                    isFamous = true
                },
            };

            // Gods
            var charsGods = new List<CharacterTagObject>()
            {
                new CharacterTagObject()
                {
                    name = "Anubis",
                    species = "jackal",
                    isFurry = true,
                    isFamous = true,
                    profession = "god",
                    isFromTribe = true,
                    tribe = "Dead"
                },

                new CharacterTagObject()
                {
                    name = "Poseidon",
                    isFamous = true,
                    profession = "god"
                },

                new CharacterTagObject()
                {
                    name = "Zeus",
                    isFamous = true,
                    profession = "god"
                },
            };

            // HalfLife
            var charsHalfLife = new List<CharacterTagObject>()
            {
                new CharacterTagObject()
                {
                    name = "Alyx",
                    lastName = "Vance",
                    isMale = false
                },

                new CharacterTagObject()
                {
                    name = "G-Man"
                },

                new CharacterTagObject()
                {
                    name = "Gordon",
                    lastName = "Freeman"
                },

                new CharacterTagObject()
                {
                    name = "Wallace",
                    lastName = "Breen"
                },
            };

            // Helluva Boss
            var charsHelluva = new List<CharacterTagObject>()
            {
                /*
                new CharacterTagObject()
                {
                    name = "Bee-lzebub",
                    species = "fox",
                    isMale = false,
                    isFurry = true,
                    profession = "queen"
                },
                */

                new CharacterTagObject()
                {
                    name = "Loona",
                    species = "hellhound",
                    isMale = false,
                    isFurry = true,
                    isFamous = true
                },

                new CharacterTagObject()
                {
                    name = "Stolas",
                    species = "owl",
                    isFurry = true
                },

                new CharacterTagObject()
                {
                    name = "Vortex",
                    species = "hellhound",
                    isFurry = true
                },
            };

            // Looney Tunes
            var charsLooneyTunes = new List<CharacterTagObject>()
            {
                new CharacterTagObject()
                {
                    name = "Lola",
                    species = "bunny",
                    isMale = false,
                    isFurry = true,
                    isFamous = true
                },
            };

            // Lord of the Rings
            var charsLOTR = new List<CharacterTagObject>()
            {
                new CharacterTagObject()
                {
                    name = "Aragorn"
                },

                new CharacterTagObject()
                {
                    name = "Boromir"
                },

                new CharacterTagObject()
                {
                    name = "Bilbo",
                    lastName = "Baggins",
                    species = "hobbit"
                },

                new CharacterTagObject()
                {
                    name = "Frodo",
                    lastName = "Baggins",
                    species = "hobbit"
                },

                new CharacterTagObject()
                {
                    name = "Gandalf",
                    profession = "wizard"
                },

                new CharacterTagObject()
                {
                    name = "Gimli",
                    species = "dwarf"
                },

                new CharacterTagObject()
                {
                    name = "Legolas",
                    species = "elf"
                },

                new CharacterTagObject()
                {
                    // Meriadoc
                    name = "Merry",
                    lastName = "Brandybuck",
                    species = "hobbit"
                },

                new CharacterTagObject()
                {
                    // Peregrin
                    name = "Pippin",
                    lastName = "Took",
                    species = "hobbit"
                },

                new CharacterTagObject()
                {
                    name = "Sam",
                    lastName = "Gamgee",
                    species = "hobbit"
                },

                new CharacterTagObject()
                {
                    name = "Sméagol"
                }
            };

            // Montana Jones
            var charsMontana = new List<CharacterTagObject>()
            {
                new CharacterTagObject()
                {
                    name = "Nitro",
                    profession = "doctor"
                }
            };

            // Phineas and Ferb
            var charsPhineasFerb = new List<CharacterTagObject>()
            {
                new CharacterTagObject()
                {
                    name = "Heinz",
                    lastName = "Doofenshmirtz",
                    profession = "doctor"
                },

                new CharacterTagObject()
                {
                    // perry the platypus
                    name = "Perry",
                    species = "platypus",
                    profession = "secret agent"
                }
            };

            // Pokemon
            var charsPokemon = new List<CharacterTagObject>()
            {
                new CharacterTagObject()
                {
                    name = "Ash",
                    lastName = "Ketchum",
                    isFamous = true
                },

                new CharacterTagObject()
                {
                    name = "Lucario",
                    species = "jackal",
                    isFurry = true,
                    isFamous = true
                },
            };

            // Rick and Morty
            var charsRickAndMorty = new List<CharacterTagObject>()
            {
                new CharacterTagObject()
                {
                    // Mortimer Chauncey "Morty" Smith Sr
                    name = "Morty",
                    lastName = "Smith"
                },

                new CharacterTagObject()
                {
                    name = "Rick",
                    lastName = "Sanchez",
                    profession = "doctor"
                },
            };

            // Sonic
            var charsSonic = new List<CharacterTagObject>()
            {
                // Sonic
                new CharacterTagObject()
                {
                    name = "Ivo",
                    lastName = "Robotnik",
                    profession = "doctor"
                },
            };

            // StarFox
            var charsStarFox = new List<CharacterTagObject>()
            {
                new CharacterTagObject()
                {
                    name = "Falco",
                    lastName = "Lombardi",
                    species = "falcon",
                    isFurry = true
                },

                new CharacterTagObject()
                {
                    name = "Fox",
                    lastName = "MCCloud",
                    species = "fox",
                    isFurry = true,
                    isFamous = true
                },

                new CharacterTagObject()
                {
                    name = "Krystal",
                    isMale = false,
                    species = "fox",
                    isFurry = true,
                    isFamous = true
                },

                new CharacterTagObject()
                {
                    name = "Wolf",
                    lastName = "O'Donnel",
                    species = "wolf",
                    isFurry = true,
                    isFamous = true
                },
            };

            // StarWars
            var charsStarWars = new List<CharacterTagObject>()
            {
                new CharacterTagObject()
                {
                    name = "C-3PO"
                },

                new CharacterTagObject()
                {
                    name = "Chewbacca"
                },

                new CharacterTagObject()
                {
                    name = "Darth Vader"
                },

                new CharacterTagObject()
                {
                    name = "Luke",
                    lastName = "Skywalker"
                },

                new CharacterTagObject()
                {
                    name = "R2-D2"
                },
            };

            // Zootopia
            var charsZootopia = new List<CharacterTagObject>()
            {
                new CharacterTagObject()
                {
                    name = "Judy",
                    lastName = "Hopps",
                    species = "bunny",
                    isMale = false,
                    isFurry = true,
                    isFamous = true
                },

                new CharacterTagObject()
                {
                    name = "Nick",
                    lastName = "Wilde",
                    species = "fox",
                    isFurry = true,
                    isFamous = true
                }
            };

            // Random names
            var charsWarriors = new List<CharacterTagObject>()
            {
                new CharacterTagObject()
                {
                    name = "Aruk",
                    isFromTribe = true,
                    profession = "warrior"
                },
                new CharacterTagObject()
                {
                    name = "Aruvok",
                    isFromTribe = true,
                    profession = "warrior"
                },
                new CharacterTagObject()
                {
                    name = "Auralok",
                    isFromTribe = true,
                    profession = "warrior"
                },
                new CharacterTagObject()
                {
                    name = "Bratok",
                    isFromTribe = true,
                    profession = "warrior"
                },
                new CharacterTagObject()
                {
                    name = "Drakanu",
                    isFromTribe = true,
                    profession = "warrior"
                },
                new CharacterTagObject()
                {
                    name = "Dravok",
                    isFromTribe = true,
                    profession = "warrior"
                },
                new CharacterTagObject()
                {
                    name = "Rheel",
                    isFromTribe = true,
                    profession = "warrior"
                },
                new CharacterTagObject()
                {
                    name = "Tharuk",
                    isFromTribe = true,
                    profession = "warrior"
                },
                new CharacterTagObject()
                {
                    name = "Vaelukan",
                    isFromTribe = true,
                    profession = "warrior"
                }
            };

            var chars = new List<CharacterTagObject>()
            {
                // Mega Man
                new CharacterTagObject()
                {
                    name = "Wily",
                    profession = "doctor"
                },

                // Back to the Future
                new CharacterTagObject()
                {
                    name = "Emmett",
                    lastName = "Brown",
                    profession = "doctor"
                },

                // Frankenstein
                new CharacterTagObject()
                {
                    name = "Victor",
                    lastName = "Frankenstein",
                    profession = "doctor"
                },

                // Futurama
                new CharacterTagObject()
                {
                    // John A. Zoidberg
                    name = "John", 
                    lastName = "Zoidberg",
                    species = "decapodian",
                    profession = "doctor"
                    // Crab, not a furry
                },
            };

            // Furries
            var charsFurries = new List<CharacterTagObject>()
            {
                /*
                // Boyo
                new CharacterTagObject()
                {
                    name = "Boykisser",
                    species = "wolf",
                    isFurry = true,
                    isFamous = true
                },

                // FBTW
                new CharacterTagObject()
                {
                    name = "Ranok",
                    species = "wolf"
                },

                new CharacterTagObject()
                {
                    name = "Vulgor",
                    species = "wolf",
                    profession = "butcher"
                },
                */

                // Nekojishi
                new CharacterTagObject()
                {
                    name = "Likulau",
                    species = "leopard",
                    profession = "warrior",
                    isFromTribe = true,
                    tribe = "Rukai"
                },

                /*
                // Kemo Coli
                new CharacterTagObject()
                {
                    name = "Volga",
                    species = "husky"
                },

                // Lyre
                new CharacterTagObject()
                {
                    name = "Lyall",
                    species = "wolf"
                },

                // Moontouched
                new CharacterTagObject()
                {
                    name = "Kirik",
                    species = "wolf"
                },

                new CharacterTagObject()
                {
                    name = "Noakai",
                    species = "wolf"
                },



                // Tavern of Spear
                new CharacterTagObject()
                {
                    name = "Eyvind",
                    species = "wolf"
                }
                */
            };

            foreach (var element in charsFurries)
            {
                element.isFurry = true;
            }

            var charsCelebs = new List<CharacterTagObject>()
            {
                new CharacterTagObject()
                {
                    name = "Al Pacino"
                },

                new CharacterTagObject()
                {
                    name = "Albert Einstein"
                },

                new CharacterTagObject()
                {
                    name = "Arnold Schwarzenegger"
                },

                new CharacterTagObject()
                {
                    name = "Bill Gates"
                },

                new CharacterTagObject()
                {
                    name = "Brad Pitt"
                },

                new CharacterTagObject()
                {
                    name = "David Bowie"
                },

                new CharacterTagObject()
                {
                    name = "Dwayne Johnson"
                },

                new CharacterTagObject()
                {
                    name = "Elon Musk"
                },

                new CharacterTagObject()
                {
                    name = "Elton John"
                },

                new CharacterTagObject()
                {
                    name = "Freddie Mercury"
                },

                new CharacterTagObject()
                {
                    name = "Gordon Ramsay"
                },

                new CharacterTagObject()
                {
                    name = "Hulk Hogan"
                },

                new CharacterTagObject()
                {
                    name = "Jackie Chan"
                },

                new CharacterTagObject()
                {
                    name = "James May"
                },

                new CharacterTagObject()
                {
                    name = "Jeremy Clarkson"
                },

                new CharacterTagObject()
                {
                    name = "Justin Bieber"
                },

                new CharacterTagObject()
                {
                    name = "Michael Jackson"
                },

                new CharacterTagObject()
                {
                    name = "Rowan Atkinson"
                }

                /*
                "Johnny Depp",

                "Keanu Reeves",

                "Leonardo DiCaprio",

                "Mariah Carey",
                "Morgan Freeman",

                "Richard Hammond",

                "Steve Jobs",

                "Walt Disney",
                "Will Smith",


                "Tom Cruise",
                "Robert Downey Jr.",
                "Ryan Reynolds",
                "Jim Carrey",
                "Sylvester Stallone",
                "Bruce Willis",
                "Tom Hanks",
                "Robert De Niro",
                "Samuel L. Jackson",
                "Angelina Jolie",
                "Jennifer Aniston",
                "Scarlett Johansson",
                "Jennifer Lopez",
                "Taylor Swift",
                "Beyoncé",
                "Rihanna",
                "Lady Gaga",
                "Madonna",
                "Elvis Presley",
                "Eminem",
                "Snoop Dogg",
                "Drake",
                "Kanye West",
                "Ed Sheeran",
                "Adele",
                "Britney Spears",
                "Katy Perry",
                "Bruno Mars",
                "Shakira",
                "Cristiano Ronaldo",
                "Lionel Messi",
                "David Beckham",
                "Mike Tyson",
                "Muhammad Ali",
                "LeBron James",
                "Michael Jordan",
                "Serena Williams",
                "Roger Federer",
                "Usain Bolt",
                "Tiger Woods",
                "Stephen Hawking",

                "Neil deGrasse Tyson",
                "David Attenborough",
                "Oprah Winfrey",
                "Ellen DeGeneres",
                "Jimmy Fallon",
                "James Corden",
                "Stephen Colbert",
                "Conan O'Brien",
                "Rowan Atkinson",
                "Mr. Bean",
                "Danny DeVito",
                "Jack Black",
                "Adam Sandler",
                "Chris Rock",
                "Eddie Murphy",
                "Bill Murray",
                "Harrison Ford",
                "Mark Wahlberg",
                "Matt Damon",
                "Ben Affleck",
                "George Clooney",
                "Hugh Jackman",
                "Jason Statham",
                "Vin Diesel",
                "Chuck Norris",
                "Dolly Parton",
                "Cher",
                "Celine Dion",
                "Whitney Houston",
                "Tina Turner",
                "Stevie Wonder",
                "Bob Marley",
                "Kurt Cobain",
                "Mick Jagger",
                "Keith Richards",
                "Ozzy Osbourne",
                "Slash",
                "Gene Simmons",
                "Bruce Springsteen",
                "Phil Collins",
                "Rod Stewart",
                "Ronaldinho",
                "Neymar",
                "Kylian Mbappé",
                "Zlatan Ibrahimović",
                "Wayne Rooney",
                "Conor McGregor",
                "Floyd Mayweather Jr.",
                "Ronda Rousey",
                "Mike Wazowski",

                "Mark Zuckerberg",
                "Jeff Bezos",
                "Donald Trump",
                "Barack Obama"
                //"Queen Elizabeth II",
                //"King Charles III"
                */
            };

            foreach (var element in charsCelebs)
            {
                element.isFamous = true;
                element.isReal = true;
            }

            /*
            var charsGenericMale = new List<CharacterTagObject>() { };
            foreach (var name in optionsNameMan)
                charsGenericMale.Add(new CharacterTagObject() { name = name });

            var charsGenericFemale = new List<CharacterTagObject>() { };
            foreach (var name in optionsNameWoman)
                charsGenericMale.Add(new CharacterTagObject() { name = name, isMale = false });
            */

            elements =
            [
                .. charsATLA,
                .. charsChanged,
                .. charsDespicable,
                .. charsDigimon,
                .. charsDragonBall,
                .. charsEldenRing,
                .. charsFortnite,
                .. charsFNAF,
                .. charsGods,
                .. charsHelluva,
                .. charsLOTR,
                .. charsMontana,
                .. charsPhineasFerb,
                .. charsPokemon,
                .. charsRickAndMorty,
                .. charsSonic,
                .. charsStarFox,
                .. charsStarWars,
                .. chars,
                .. charsFurries,
                .. charsCelebs,
                //.. charsWarriors,
                //.. charsGenericMale,
                //.. charsGenericFemale
            ];
        }

        private static List<string> optionsNameMan = new List<string>()
        {
            "Aaron",
            "Abdul",
            "Adam",
            "Adrian",
            "Alexander",
            "Andrew",
            "Arnold",
            "Arthur",
            "Balto",
            "Benjamin",
            "Boris",
            "Benny",
            "Caleb",
            "Charlie",
            "Christopher",
            "Clumsy", // Capybara
            "Colin",
            "Daniel",
            "Dave",
            "David",
            "Dizzy",
            "Dominic",
            "Donald",
            "Dylan",
            "Edward",
            "Elias",
            "Ethan",
            "Felix",
            "Gabriel",
            "George",
            "Harry",
            "Henry",
            "Isaac",
            "Jack",
            "Jacob",
            "James",
            "John",
            "Jonathan",
            "Joseph",
            "Julian",
            "Kris",
            "Laurel",
            "Leo",
            "Liam",
            "Lucas",
            "Marc",
            "Marcus",
            "Matthew",
            "Max",
            "Michael",
            "Michael",
            "Nathan",
            "Nathaniel",
            "Nicholas",
            "Noah",
            "Oliver",
            "Oscar",
            "Peter",
            "Pip",
            "Ryan",
            "Samuel",
            "Sebastian",
            "Simon",
            "Steven",
            "Theodore",
            "Theodore",
            "Thomas",
            "Vincent",
            "Uriel",
            "Vladimir",
            "William",
            "Xavier",
            "Youri",
            "Zachary"
        };

        private static List<string> optionsNameWoman = new List<string>()
        {
            "Alice",
            "Amalia",
            "Amara",
            "Amelia",
            "Anita",
            "Anna",
            "Aria",
            "Aurora",
            "Ava",
            "Charlotte",
            "Chloe",
            "Clara",
            "Cora",
            "Elena",
            "Eliza",
            "Ella",
            "Ellie",
            "Emily",
            "Emma",
            "Eva",
            "Evelyn",
            "Freya",
            "Grace",
            "Hannah",
            "Isabella",
            "Isabelle",
            "Ivy",
            "Julia",
            "Lara",
            "Layla",
            "Leah",
            "Lily",
            "Lucy",
            "Luna",
            "Lydia",
            "Maria",
            "Maya",
            "Mia",
            "Mila",
            "Monica",
            "Naomi",
            "Natalie",
            "Nora",
            "Olivia",
            "Rose",
            "Ruby",
            "Sarah",
            "Scarlett",
            "Sinbad",
            "Sofia",
            "Sophia",
            "Sophie",
            "Violet",
            "Zoe"
        };
    }
}
