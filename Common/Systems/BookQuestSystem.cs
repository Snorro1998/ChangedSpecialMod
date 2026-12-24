using ChangedSpecialMod.Common.Systems.QuestBook;
using ChangedSpecialMod.Common.Systems.TagObjects;
using ChangedSpecialMod.Utilities;
using Microsoft.CodeAnalysis;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ChangedSpecialMod.Common.Systems
{
    public class BookQuestSystem
    {
        private static List<string> optionsNamesOther = new List<string>()
        {
            // Minecraft
            "Herobrine",
            
            // Mod of Redemption
            "Calavia",
            "Daerel",
            "Erhan",
            "Kari Johansson",    // Patient zero
            "Zephos"
        };

        private static List<string> optionsNounTimePeriod = new List<string>()
        {
            "moments", 
            "hours", 
            "days", 
            "weeks", 
            "months", 
            "years"
        };

        private static T Choose<T>(params T[] items)
        {
            return ChangedUtils.Choose(items);
        }

        public static T PickRandom<T>(List<T> input)
        {
            return Utils.SelectRandom(Main.rand, input.ToArray());
        }

        public static int countNumber = 0;

        public sealed class BookTitleContext
        {
            public required AnimalTagObject Animal { get; init; }
            public required string City { get; init; }
            public required string Country { get; init; }
            public required string Number { get; init; }
        }

        public static List<int> IndecisPerCategory = new List<int>();

        public static string GetBookName()
        {
            try
            {
                BookSentenceBuilder builder = null;

                var culture = Language.ActiveCulture.Name;
                switch (culture)
                {
                    case "en-US":
                        builder = new BookSentenceBuilderEnglish();
                        break;
                    case "de-DE":
                        builder = new BookSentenceBuilderGerman();
                        break;
                    case "fr-FR":
                        builder = new BookSentenceBuilderFrench();
                        break;
                    case "es-ES":
                        return "Libro perdido";
                    case "it-IT":
                        return "Libro smarrito";
                    case "pt-BR":
                        return "Livro perdido";
                    case "ru-RU":
                        return "Потерянная книга";
                    case "zh-Hans":
                        return "丢失的书";
                }

                if (builder == null)
                    return "Lost Book";

                // Setup
                var tagsFruit = new FruitTagObjectList();
                tagsFruit.Init();
                var tagsVegetable = new VegetableTagObjectList();
                tagsVegetable.Init();
                var tagsVehicles = new VehicleTagObjectList();
                tagsVehicles.Init();
                var tagsCountry = new CountryTagObjectList();
                tagsCountry.Init();
                var tagsAnimals = new AnimalTagObjectList();
                tagsAnimals.Init();
                var tagsVideoGames = new VideoGameTagObjectList();
                tagsVideoGames.Init();
                var tagsCities = new CityTagObjectList();
                tagsCities.Init();
                var tagsPlanets = new PlanetTagObjectList();
                tagsPlanets.Init();
                var tagsCharacterNames = new CharacterTagObjectList();
                tagsCharacterNames.Init();

                var number1 = (Main.rand.Next(1, 20) * 100).ToString();
                var number2 = (Main.rand.Next(1, 10) * 10).ToString();
                var fruit1 = tagsFruit.PickRandom();
                var fruits1 = fruit1.GetPlural();

                var vegetable1 = tagsVegetable.PickRandom();
                var vegetables1 = vegetable1.GetPlural();

                var tribe = builder.GetTribeName();

                var animal1 = tagsAnimals.PickRandom();
                var animals1 = animal1.GetPlural();
                var animalWithFur1 = PickRandom(tagsAnimals.elements.Where(x => x.hasFur).ToList()).GetName();
                var animal2 = tagsAnimals.PickRandom(new List<AnimalTagObject>() { animal1 });
                var animals2 = animal2.GetPlural();
                var animal3 = tagsAnimals.PickRandom(new List<AnimalTagObject>() { animal1, animal2 });

                var vehicleTag1 = tagsVehicles.PickRandom();
                var vehicleWithAdj1 = $"{vehicleTag1.GetAdjective()} {vehicleTag1.name}";

                // keywords
                var city1 = tagsCities.PickRandom().GetName();
                var countryObj1 = tagsCountry.PickRandom();
                var country1 = countryObj1.GetName();
                var country2 = tagsCountry.PickRandom(new List<CountryTagObject>() { countryObj1 }).GetName();
                var countryEurope = PickRandom(tagsCountry.countriesEurope).GetName();
                var countryAfrica = PickRandom(tagsCountry.countriesAfrica).GetName();
                var countryAsia = PickRandom(tagsCountry.countriesAsia).GetName();

                var nameMan = tagsCharacterNames.PickRandom(null, x => x.isMale && !x.isFromKidsBook);
                var nameWoman = tagsCharacterNames.PickRandom(null, x => !x.isMale && !x.isFromKidsBook);
                var nameManWoman = Choose(nameMan, nameWoman);
                var personFromTribe = tagsCharacterNames.PickRandom(null, x => x.isFromTribe && !string.IsNullOrWhiteSpace(x.tribe));

                var humanOrAnimalTribe = Choose($"{tribe} tribe", $"{animal1} tribe");

                var profession1 =
                Choose(
                    "blacksmith",
                    "bus driver",
                    "carpenter",
                    "glasblower",
                    "merchant",
                    "plumber",
                    "wizard"
                );

                var naturalDisaster1 = Choose(
                    "earthquake",
                    "meteorite",
                    "tsunami"
                //"volcanic eruption"
                );

                var characterTribeMemberObj1 = tagsCharacterNames.PickRandom(null, x => x.isFromTribe && x.tribe != null);
                var charTribeMemberWithProfObj1 = tagsCharacterNames.PickRandomTribeMemberWithProfession();
                var charDoctorObj1 = tagsCharacterNames.PickRandomDoctor();
                var charFurryMaleObj1 = tagsCharacterNames.PickRandom(null, x => x.isFurry && x.isMale && x.isFamous);
                var charFurryMaleObj2 = tagsCharacterNames.PickRandom(new List<CharacterTagObject> { charFurryMaleObj1 }, x => x.isFurry && x.isMale && x.isFamous);
                var charFurryFemaleObj1 = tagsCharacterNames.PickRandom(null, x => x.isFurry && !x.isMale && x.isFamous);
                var charFurryFemaleObj2 = tagsCharacterNames.PickRandom(new List<CharacterTagObject> { charFurryFemaleObj1 }, x => x.isFurry && !x.isMale && x.isFamous);
                var charFurryObj1 = Choose(charFurryMaleObj1, charFurryFemaleObj1);
                var charFurryMaleDogObj1 = tagsCharacterNames.PickRandom(null, x => x.isFurry && x.isMale && x.IsCanine() && x.isFamous);
                var charAnimeObj1 = tagsCharacterNames.PickRandom(null, x => x.isFamous && x.isAnime);

                var placeInHouse = Choose(
                    "basement",
                    "bedroom",
                    "garden",
                    "house",
                    "kitchen"
                );

                var planet1 = tagsPlanets.PickRandom();
                var planetWithSolidSurface = tagsPlanets.PickRandom(null, p => !p.isGasPlanet);
                var planetWithMoons = tagsPlanets.PickRandom(null, p => p.hasMoons);

                var videoGame = tagsVideoGames.PickRandom();
                var videoGame2 = tagsVideoGames.PickRandom(new List<VideoGameTagObject>() { videoGame });
                var videoGameSocial = PickRandom(tagsVideoGames.elements.Where(x => x.isSocialGame).ToList());
                var videoGameNotSocial = PickRandom(tagsVideoGames.elements.Where(x => !x.isSocialGame).ToList());
                var videoGameRacer = PickRandom(tagsVideoGames.elements.Where(x => x.isRacingGame).ToList());
                var videoGameWithCharacters = PickRandom(tagsVideoGames.elements.Where(x => x.characterNames.Any()).ToList());
                var videoGameCharacter1 = PickRandom(videoGameWithCharacters.characterNames);
                var videoGameShooter = PickRandom(tagsVideoGames.elements.Where(x => x.isShootingGame).ToList());
                var videoGameWithNeighbors = PickRandom(tagsVideoGames.elements.Where(x => x.hasNeighborsHouse).ToList());

                var videoGameWithBoss = PickRandom(tagsVideoGames.elements.Where(x => x.bossNames.Any()).ToList());
                var videoGameBoss = PickRandom(videoGameWithBoss.bossNames);

                var familyMemberMan = Choose(
                    "brother",
                    "father",
                    "grandpa",
                    "uncle"
                );

                var familyMemberWoman = Choose(
                    "aunt",
                    "grandma",
                    "mother",
                    "sister"
                );

                var thingToKnit = Choose(
                    "a scarf",
                    "a beanie",
                    "socks",
                    "mittens",
                    "a sweater",
                    "doll clothes"
                );

                var invention1 = Choose(
                    "airplane",
                    "computer",
                    "nuclear reactor",
                    "rocket ship",
                    "steam train"
                );

                var ignoreNames = tagsCharacterNames.elements.Where(x => !x.isFurry || x.species != "wolf" || !x.isMale).Select(x => x).ToList();
                var maleFurryWolf = tagsCharacterNames.PickRandom(ignoreNames);

                var weapon = Choose(
                    "bazooka",
                    "flamethrower",
                    "gun",
                    "knife",
                    "sniper rifle"
                );

                var isPersonA = Choose(
                    "brony",
                    "criminal",
                    "furry",
                    "weeaboo"
                );

                var ancientCivilization = Choose(
                    "Achaemenid Empire",
                    "Akkadian Empire",
                    "Byzantine Empire",
                    "Chola Empire",
                    "Hittite Empire",
                    "Ottoman Empire",
                    "Persian Empire",
                    "Roman Empire",

                    "Ayutthaya Kingdom",
                    "Hoysala Kingdom",
                    "Kingdom of Kush",
                    "Pagan Kingdom",
                    "Ptolemaic Kingdom",
                    "Rattanakosin Kingdom",
                    "Viking Kingdom",

                    "Maya civilization"
                );

                var spaceEat = Choose(
                    "earth",
                    "sun",
                    "moon"
                );

                var terrariaModName = "Changed Special Mod";
                var terrariaModNames = ModLoader.Mods.Where(x => x != ChangedSpecialMod.Instance && x.DisplayNameClean != "tModLoader").Select(x => x.DisplayNameClean).ToList();
                if (terrariaModNames.Any())
                    terrariaModName = Utils.SelectRandom(Main.rand, terrariaModNames.ToArray());

                var countryInRegion = tagsCountry.PickRandom(null, x => x.subregion != null);
                var islandInRegion = tagsCountry.PickRandom(null, x => x.subregion != null && x.isIsland == true);
                var famousPersonIRL = tagsCharacterNames.PickRandom(null, x => x.isFamous && x.isReal == true);
                var theAncientCivilization = $"the {ancientCivilization}";
                var cityCountryCivilization1 = Choose(city1, country1, theAncientCivilization);

                var foodItems = Choose(vegetables1, fruits1);

                var historyEvent = Choose(
                    "blizzard",
                    "drought",
                    "famine",
                    "flood",
                    "great depression",
                    "great war",
                    "plague",
                    "solar eclipse",
                    "storm"
                );

                var theThingsOf = Choose(
                    "beasts",
                    "ghosts",
                    "monsters",
                    "spirits"
                );

                var thingForBeginners = Choose(
                    "cooking",
                    "dating",
                    "lockpicking",
                    "knitting",
                    "necromancy",
                    "sewing",
                    "time travel",
                    "witchcraft",
                    "weightlifting",
                    "woodworking"
                );

                var professions = Choose(
                    "carpenters",
                    "fur traders",
                    "knights",
                    "merchants",
                    "warriors",
                    "witches",
                    "wizards"
                );

                var eaterOf = Choose(
                    "Crayons",
                    "Shoes",
                    "Oranges",
                    "Shirts",
                    "Trousers"
                );

                var vehicle = Choose(
                    "automobile",
                    "aeroplane",
                    "airplane",
                    "bulldozer",
                    "cable car",
                    "excavator",
                    "forklift",
                    "paddle steamer",
                    "tractor",
                    "steam locomotive",
                    "submarine",
                    "tank",
                    "zeppelin"
                );

                var largeAmount = Choose(
                    "thousands",
                    "millions",
                    "billions"
                );


                var charKidsBook = tagsCharacterNames.PickRandomKidsBookCharacter();

                var numberHistoryYear = Main.rand.Next(50, 2026).ToString();

                var optionLists = new List<List<string>>
            {
                // Adventure
                new List<string>
                {
                    $"adventures in {cityCountryCivilization1}",
                    $"exploring the catacombs of {city1}",
                    $"climbing the mountains of {country1}",
                    $"wandering through {city1}",
                    $"the space expedition to {planet1}",
                },

                // Food
                new List<string>
                {
                    $"how to make {fruit1} smoothies",
                    $"the ultimate {vegetable1} cookbook",
                    $"{number1} {vegetable1} recipes",
                    $"{number1} recipes from {country1}",
                },

                // History
                new List<string>
                {
                    //$"how the {vehicle} changed the world",
                    $"the first contact with the " + Choose(tribe, $"{animal1} tribe"),
                    $"the rise and downfall of the {ancientCivilization}",
                    $"the {historyEvent} of {numberHistoryYear}",
                    $"the history of {cityCountryCivilization1}",
                },

                // How
                new List<string>
                {
                    $"how you can make adorable plushies from {animalWithFur1} fur",
                    $"how to knit {thingToKnit}",
                    $"how to fold an origami {animal1}",
                    $"How {charAnimeObj1.GetCharacterName()} popularized anime in {country1}",
                    $"how {charFurryObj1.GetCharacterName()} turned {largeAmount} into furries",
                },

                // Kid
                new List<string>
                {
                    $"[k]coloring with {charKidsBook.GetNameSpecies()}",
                    $"[k]{charKidsBook.GetNameSpecies()} - {charKidsBook.GetPossiveName()} Birthday",
                    $"[k]{charKidsBook.GetNameSpecies()} - {charKidsBook.name} Goes to School",
                    $"[k]{charKidsBook.name} and Friends - Sleepover"
                },

                // Person
                new List<string>
                {
                    $"{nameManWoman.GetPossiveName()} diary",
                    $"{charDoctorObj1.GetCharacterName()} and the Laboratory of Doom",
                    $"{charDoctorObj1.GetCharacterName()} eater of {eaterOf}",
                    $"{personFromTribe.name}: {personFromTribe.profession} of the {personFromTribe.tribe}"
                },

                // Why
                new List<string>
                {
                    $"why everyone loves {nameManWoman.GetCharacterName()}",
                    $"why {famousPersonIRL.GetCharacterName()} was banned from {Choose(videoGameSocial, videoGameShooter)}",
                    $"why {animals1} fear {famousPersonIRL.GetCharacterName()}",
                    $"why is there {animal1.GetNameWithArt()} in my {placeInHouse}?",
                    $"why is there {animal1.GetNameWithArt()} with a {weapon}?",
                },

                // Other
                new List<string>
                {
                    $"countries of {countryInRegion.subregion}: {countryInRegion.name}",
                    $"islands of {islandInRegion.subregion}: {islandInRegion.name}",
                    $"topograhpy of {country1}",
                    $"words of the World: {fruit1}",
                    $"{thingForBeginners} for beginners",
                },

                // Silly
                new List<string>
                {
                    $"{animal1.GetNameWithArt()}, {animal2.GetNameWithArt()} and {animal3.GetNameWithArt()} walk into a bar",

                    Choose(
                        $"Help! My {familyMemberMan} turned himself into {animal1.GetNameWithArt()}",
                        $"Help! My {familyMemberWoman} turned herself into {animal1.GetNameWithArt()}"
                    ),

                    Choose(
                        $"alone with {nameManWoman.GetCharacterName()}",
                        $"caught by {nameManWoman.GetCharacterName()}",
                        $"trapped in {nameManWoman.GetPossiveName()} basement"
                    ),

                    $"planet of the {animals1}",
                    $"I accidentally bought {number1} {animals1} on the internet",
                }
            };

                if (culture != "en-US")
                {
                    optionLists = new List<List<string>>()
                {
                    new List<string>() { builder.GetSentenceAnimal(animal1.GetName(), animals1, city1, country1) },
                    new List<string>() { builder.GetSentenceCity(number1, city1) },
                    new List<string>() { builder.GetSentenceConflict(country1, city1, number2, country2) },
                    new List<string>() { builder.GetSentenceCountry(country1, countryEurope, countryAfrica, countryAsia) },
                    new List<string>() { builder.GetSentenceFood(number1, vegetable1.GetName(), vegetables1, country1, fruits1) },
                    new List<string>() { builder.GetSentenceHowTo(animalWithFur1, animal1.GetName()) },
                    new List<string>() { builder.GetSentenceMythology(country1) },
                    new List<string>() { builder.GetSentencePerson(nameManWoman.GetCharacterName(), personFromTribe.GetCharacterName(), personFromTribe.tribe, animal1.GetName()) },
                    new List<string>() { builder.GetSentencePlanet(tagsPlanets) },
                    new List<string>() { builder.GetSentenceTribe(personFromTribe.GetCharacterName(), personFromTribe.tribe, animal1.GetName()) },
                    new List<string>() { builder.GetSentenceVideoGame(number1, tagsVideoGames) }
                };
                }

                if (IndecisPerCategory == null || IndecisPerCategory.Count != optionLists.Count)
                {
                    IndecisPerCategory = new List<int>();
                    foreach (var cat in optionLists)
                    {
                        IndecisPerCategory.Add(0);
                    }
                }

                countNumber++;
                countNumber = countNumber % optionLists.Count;
                var category = optionLists[countNumber];
                var sentenceNumber = IndecisPerCategory[countNumber] + 1;
                if (sentenceNumber >= category.Count)
                    sentenceNumber = 0;
                IndecisPerCategory[countNumber] = sentenceNumber;

                var sentence = category[sentenceNumber];
                // Make first letter uppercase
                if (sentence != null && sentence.Length > 0)
                    sentence = sentence.Substring(0, 1).ToUpper() + sentence.Substring(1);
                return sentence;
            }
            catch
            {
                return "lost book";
            }
        }
    }
}
