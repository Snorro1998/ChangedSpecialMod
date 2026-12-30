using ChangedSpecialMod.Common.Systems.QuestBook;
using ChangedSpecialMod.Common.Systems.TagObjects;
using ChangedSpecialMod.Utilities;
using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ChangedSpecialMod.Common.Systems
{
    public class BookQuestSystem : ModSystem
    {
        public static CharacterTagObjectList tagsCharacterNames;
        public static AnimalTagObjectList tagsAnimals;
        public static FruitTagObjectList tagsFruit;
        public static VegetableTagObjectList tagsVegetable;
        public static CityTagObjectList tagsCities;
        public static CountryTagObjectList tagsCountry;
        public static PlanetTagObjectList tagsPlanets;
        public static VehicleTagObjectList tagsVehicles;
        public static VideoGameTagObjectList tagsVideoGames;

        public static string[] sentenceOptions = new string[]
        {
            // Adventure
            "adventures in {cityCountry1}",
            "the first astronaut on {planetWithSolidSurface1}",

            // Ancient Civilization
            "the remains of the {ancientCivilization1}",
            "the rise and downfall of the {ancientCivilization1}",
            "the final days of the {ancientCivilization1}",

            // Animal
            "a {animal1}, a {animal2} and a {animal3} walk into a bar",
            "a {nationality1}, a {nationality2} and a {nationality3} walk into a bar",
            "the very hungry {animal1}",
            "the boy and the {animal1}",
            "the woman and the {animal1}",
            "the {animalFromCountry1} from {country1}", // at the door
            "the {animal1} and the {animal2}",
            "the {animal1}, who went to {country1}",
            "{charCeleb1} VS {number1} {animals1}",
            "why {animals1} fear {charCeleb1}",

            // Conflict
            "the battle for {city1}",
            "the {number1} year war between {country1} and {country2}",

            // Cooking
            "the ultimate {vegetable1} cookbook",
            "{number1} {vegetable1} recipes",
            "{number1} ideas for {fruit1} smoothies",
            "{number1} delicacies from {country1}",
            "{nationalityFromCountry1} street food",

            // How to
            "how to grow a {fruit1} tree",
            "how you can make adorable plushies from {animalWithFur1} fur",
            "how to knit {thingToKnit}",
            "how to fold an origami {animal1}",

            // Inventions
            "how the {invention1} changed the world",
            "{number1} inventions from {country1}",
            "the inventions of {charDoctor}",

            // Kids books
            "[k]{charKidsBookNameSpecies} - {charKidsBookPoss} Birthday",
            "[k]{charKidsBookNameSpecies} - {charKidsBookName} Goes to School",

            // Location
            "the {landmark} of {cityWithLandmark}",
            "the catacombs of {cityWithCatacombs1}",
            "the {countryPlace} of {country1}",
            "the history of {cityCountry1}",
            "the streets of {city1}",

            // Mystery
            "the mystery of the missing {randomWord}",

            // Person
            "{charFromTribe1} - {charFromTribe1Profession} of the {charFromTribe1Tribe}",
            "the life and epic adventures of {char1}",
            "the legacy of {charDead1}",
            "the adventures of {charTerraria}",
            "alone with {charManWoman}",
            "trapped in {charManWomanPoss} basement",
            "caught by {charManWoman}",

            // Planet
            "life on {planetWithSolidSurface1}",
            "the dark side of {planet1}",
            "planets beyond {planet1}",
            "planet of the {animals1}",

            // Silly
            "what {animals1} try to hide from us",
            "help! my {familyMemberMan} turned himself into a {animal1}",
            "help! my {familyMemberWoman} turned herself into a {animal1}",
            "how I accidentally bought {number1} {animals1} on the internet",
            "why {charCeleb1} was banned from {videoGameSocialShooter}",

            // Story
            "{char1}s diary",
            "stories from {cityCountry1}",
            "{charCeleb1} - an autobiography",

            // Topography
            "islands of {countryIslandInRegionRegion} - {countryIslandInRegion}",
            "regions of {countryInRegionRegion1} - {countryInRegion1}",
            "countries of the world - {country1}",

            // Treasure
            "the lost treasure of {cityCountry1}",

            // Misc
            "{charDoctor} and the laboratory of doom",
            "the {wordStartingWithC} {wordStartingWithC2}",
            "the possessed {wordStartingWithP}",
            "the {wordStartingWithS} saga",
            "words of the world - {randomWord}",
            "creatures from Chinese folklore - {chineseCreature}"
        };

        public static string[] sentenceOptions2;
        public static int SentenceIndex = 0;

        public override void PostSetupContent()
        {
            tagsCharacterNames = new CharacterTagObjectList();
            tagsCharacterNames.Init();

            tagsAnimals = new AnimalTagObjectList();
            tagsAnimals.Init();

            tagsFruit = new FruitTagObjectList();
            tagsFruit.Init();

            tagsVegetable = new VegetableTagObjectList();
            tagsVegetable.Init();

            tagsCities = new CityTagObjectList();
            tagsCities.Init();

            tagsCountry = new CountryTagObjectList();
            tagsCountry.Init();

            tagsPlanets = new PlanetTagObjectList();
            tagsPlanets.Init();

            tagsVehicles = new VehicleTagObjectList();
            tagsVehicles.Init();

            tagsVideoGames = new VideoGameTagObjectList();
            tagsVideoGames.Init();

            sentenceOptions2 = (string[])sentenceOptions.Clone();
            sentenceOptions2 = sentenceOptions2.ToList().OrderBy(_ => ChangedUtils.WorldGenRandNext(0, Int32.MaxValue)).ToArray();

            SentenceIndex = 0;
        }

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

        public static bool UseAltMethod = true;

        public static List<string> usedSentences = new List<string>();
        public static List<string> usedTopics = new List<string>();

        public static TagObject GetTagObjectStartingWithLetter(string letter)
        {
            var wordsStartingWithLetter = new List<TagObject>();

            var fruitStartingWithLetter = tagsFruit.PickRandom(null, x => x.NameStartsWithLetter(letter));
            if (fruitStartingWithLetter != null)
                wordsStartingWithLetter.Add(fruitStartingWithLetter);

            var vegetableStartingWithLetter = tagsVegetable.PickRandom(null, x => x.NameStartsWithLetter(letter));
            if (vegetableStartingWithLetter != null)
                wordsStartingWithLetter.Add(vegetableStartingWithLetter);

            var animalStartingWithLetter = tagsAnimals.PickRandom(null, x => x.NameStartsWithLetter(letter));
            if (animalStartingWithLetter != null)
                wordsStartingWithLetter.Add(animalStartingWithLetter);

            if (wordsStartingWithLetter.Any())
                return Utils.SelectRandom(Main.rand, wordsStartingWithLetter.ToArray());

            return null;
        }

        public static string GetStringWithTags(string tmpString)
        {
            var keywords = new Dictionary<string, string>();
            keywords.Add("number1", (Main.rand.Next(1, 20) * 100).ToString());
            keywords.Add("largeAmount", Choose("thousands", "millions", "billions"));

            var animalObj1 = tagsAnimals.PickRandom();
            keywords.Add("animal1", animalObj1.GetName());
            keywords.Add("animals1", tagsAnimals.PickRandom().GetPlural());
            var animalObj2 = tagsAnimals.PickRandom(new List<AnimalTagObject> { animalObj1 });
            keywords.Add("animal2", animalObj2.GetName());
            keywords.Add("animal3", tagsAnimals.PickRandom(new List<AnimalTagObject> { animalObj1, animalObj2 }).GetName());
            keywords.Add("animalWithFur1", tagsAnimals.PickRandom(null, x => x.hasFur).GetName());

            var nationalityObj1 = tagsCountry.PickRandom(null, x => !string.IsNullOrWhiteSpace(x.nationalityName));
            var nationalityObj2 = tagsCountry.PickRandom(new List<CountryTagObject> { nationalityObj1 }, x => !string.IsNullOrWhiteSpace(x.nationalityName));
            var nationalityObj3 = tagsCountry.PickRandom(new List<CountryTagObject> { nationalityObj1, nationalityObj2 }, x => !string.IsNullOrWhiteSpace(x.nationalityName));
            keywords.Add("nationality1", nationalityObj1.nationalityName);
            keywords.Add("nationality2", nationalityObj2.nationalityName);
            keywords.Add("nationality3", nationalityObj3.nationalityName);

            var nationalityFromCountryObj1 = tagsCountry.PickRandom(null, x => !string.IsNullOrWhiteSpace(x.fromCountry));
            keywords.Add("nationalityFromCountry1", nationalityFromCountryObj1.fromCountry);

            var fruitObj1 = tagsFruit.PickRandom();
            keywords.Add("fruit1", fruitObj1.GetName());
            var vegetableObj1 = tagsVegetable.PickRandom();
            keywords.Add("vegetable1", vegetableObj1.GetName());

            // Person
            keywords.Add("thePerson1", Choose($"{nationalityObj1.nationalityName}", $"{animalObj1.GetName()}", $"{nationalityObj1.nationalityName} {animalObj1.GetName()}"));
            keywords.Add("char1", tagsCharacterNames.PickRandom().GetCharacterName());
            keywords.Add("charFurry1", tagsCharacterNames.PickRandom(null, x => x.isFurry && x.isFamous).GetCharacterName());
            keywords.Add("charCeleb1", tagsCharacterNames.PickRandom(null, x => x.isFamous && x.isReal == true).GetCharacterName());
            var charFromTribeObj1 = tagsCharacterNames.PickRandom(null, x => x.isFromTribe && !string.IsNullOrWhiteSpace(x.tribe));
            keywords.Add("charFromTribe1", charFromTribeObj1.name);
            keywords.Add("charFromTribe1Profession", charFromTribeObj1.profession);
            keywords.Add("charFromTribe1Tribe", charFromTribeObj1.tribe);
            keywords.Add("charRacer1", tagsCharacterNames.PickRandom(null, x => !string.IsNullOrWhiteSpace(x.profession) && x.profession == "racer").GetCharacterName());
            keywords.Add("charDead1", tagsCharacterNames.PickRandom(null, x => x.isDead).GetCharacterName());

            var charTerraria = "Jack the Guide";
            var charTerrariaNPCs = Main.npc.Where(x => x.active && x.aiStyle == NPCAIStyleID.Passive).ToList();
            if (charTerrariaNPCs.Any())
            {
                var charTerrariaNPCObj = PickRandom(charTerrariaNPCs);
                charTerraria = charTerrariaNPCObj.FullName;
            }

            keywords.Add("charTerraria", charTerraria);

            // Place
            var cityObj1 = tagsCities.PickRandom();
            keywords.Add("city1", cityObj1.GetName());
            keywords.Add("cityWithCatacombs1", tagsCities.PickRandom(null, x => x.hasCatacombs).GetName());
            
            var countryObj1 = tagsCountry.PickRandom(null, x => x.isReal);
            keywords.Add("country1", countryObj1.GetName());
            var country2Obj = tagsCountry.PickRandom(new List<CountryTagObject> { countryObj1 }, x => x.isReal);
            keywords.Add("country2", country2Obj.GetName());

            keywords.Add("cityCountry1", Choose(cityObj1.GetName(), countryObj1.GetName()));

            var countryInRegionObj1 = tagsCountry.PickRandom(null, x => x.isRegion && !string.IsNullOrWhiteSpace(x.continent));
            var countryInRegionRegion1 = countryInRegionObj1.continent;
            keywords.Add("countryInRegionRegion1", countryInRegionRegion1);
            var countryInRegion1 = countryInRegionObj1.name;
            keywords.Add("countryInRegion1", countryInRegion1);

            var countryIslandInRegion = tagsCountry.PickRandom(null, x => x.subregion != null && x.isIsland == true);
            keywords.Add("countryIslandInRegion", countryIslandInRegion.GetName());
            keywords.Add("countryIslandInRegionRegion", countryIslandInRegion.subregion);

            var ancientCivilization1 = Choose(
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

            keywords.Add("ancientCivilization1", ancientCivilization1);

            // Space
            keywords.Add("planet1", tagsPlanets.PickRandom().GetName());
            keywords.Add("planetWithSolidSurface1", tagsPlanets.PickRandom(null, p => !p.isGasPlanet).GetName());

            // Video Games
            keywords.Add("videoGame1", tagsVideoGames.PickRandom().GetName());
            keywords.Add("videoGameSocialShooter", tagsVideoGames.PickRandom(null, x => x.isShootingGame || x.isSocialGame).GetName());
            keywords.Add("videoGameRacer1", tagsVideoGames.PickRandom(null, x => x.isRacingGame).GetName());
            var videoGameWithCharactersObj = PickRandom(tagsVideoGames.elements.Where(x => x.characterNames.Any()).ToList());
            keywords.Add("videoGameWithCharacters", videoGameWithCharactersObj.GetName());
            keywords.Add("videoGameWithCharactersCharacter1", PickRandom(videoGameWithCharactersObj.characterNames));

            var familyMemberMan = Choose(
                "brother",
                "father",
                "grandpa",
                "uncle"
            );
            keywords.Add("familyMemberMan", familyMemberMan);

            var familyMemberWoman = Choose(
                "aunt",
                "grandma",
                "mother",
                "sister"
            );
            keywords.Add("familyMemberWoman", familyMemberWoman);

            var thingToKnit = Choose(
                "a scarf",
                "a beanie",
                "socks",
                "mittens",
                "a sweater",
                "doll clothes"
            );
            keywords.Add("thingToKnit", thingToKnit);

            var invention1 = Choose(
                "airplane",
                "automobile",
                "internet",
                "light bulb",
                "mobile phone",
                "printing press",
                "radio",
                "steam engine",
                "wheel"
            );
            keywords.Add("invention1", invention1);

            var vehicleRace1 = Choose(
                "double-decker bus",
                "lawnmower",
                "tractor"
            );
            keywords.Add("vehicleRace1", vehicleRace1);

            var countryPlace = Choose(
                "forests",
                "caves",
                "mountains"
            );
            keywords.Add("countryPlace", countryPlace);

            var cityWithLandmarkObj = tagsCities.PickRandom(null, x => !string.IsNullOrWhiteSpace(x.landmark));
            keywords.Add("landmark", cityWithLandmarkObj.landmark);
            keywords.Add("cityWithLandmark", cityWithLandmarkObj.GetName());
            keywords.Add("randomWord", Choose(fruitObj1.GetName(), vegetableObj1.GetName(), animalObj1.GetName()));

            var wordStartingWithC = GetTagObjectStartingWithLetter("c");
            if (wordStartingWithC != null)
                keywords.Add("wordStartingWithC", wordStartingWithC.GetName());

            var wordStartingWithC2 = Choose(
                "calamity",
                //"carnage",
                //"catacombs",
                "catastrophe",
                "chronicles"
            );
            keywords.Add("wordStartingWithC2", wordStartingWithC2);

            var wordStartingWithP = GetTagObjectStartingWithLetter("p");
            if (wordStartingWithP != null)
                keywords.Add("wordStartingWithP", wordStartingWithP.GetName());

            var wordStartingWithS = GetTagObjectStartingWithLetter("s");
            if (wordStartingWithS != null)
                keywords.Add("wordStartingWithS", wordStartingWithS.GetName());

            var charDoctorObj = tagsCharacterNames.PickRandomDoctor();
            keywords.Add("charDoctor", charDoctorObj.GetCharacterName());

            var animalFromCountry1 = tagsAnimals.PickRandom(null, x => x.NameStartsWithLetter(countryObj1.GetName().ToLower().Substring(0, 1)));
            if (animalFromCountry1 == null)
                animalFromCountry1 = tagsAnimals.PickRandom();
            keywords.Add("animalFromCountry1", animalFromCountry1.GetName());

            var nameMan = tagsCharacterNames.PickRandom(null, x => x.isMale && !x.isFromKidsBook);
            var nameWoman = tagsCharacterNames.PickRandom(null, x => !x.isMale && !x.isFromKidsBook);
            var nameManWoman = Choose(nameMan, nameWoman);
            keywords.Add("charManWoman", nameManWoman.GetCharacterName());
            keywords.Add("charManWomanPoss", nameManWoman.GetPossiveName());

            var charKidsBook = tagsCharacterNames.PickRandomKidsBookCharacter();
            keywords.Add("charKidsBookNameSpecies", charKidsBook.GetNameSpecies());
            keywords.Add("charKidsBookPoss", charKidsBook.GetPossiveName());
            keywords.Add("charKidsBookName", charKidsBook.name);

            var chineseCreature = Choose(
                "Ao",
                
                "Bijianshou",
                "Bishuijinjingshou",
                "Bo",

                "Chenghuang",
                "Chenshimingji",

                "Donghaikuiniu",

                "Feifei",
                "Fengguanniangzi",
                
                "Gongzhouchengsanguai",

                "Jiulingyuanshengliusun",

                "Qingchunshijiedawangxiaoyuewang",

                "Yupei",

                "Zhanyanjiejiebulaopopo"
            );

            keywords.Add("chineseCreature", chineseCreature);

            var keys = keywords.Keys;
            foreach (var key in keys)
            {
                var val = keywords[key];
                if (val != null)
                    tmpString = tmpString.Replace("{" + key + "}", keywords[key]);
            }

            return tmpString;
        }

        public static string GetBookNameAlt()
        {
            try
            {
                var allOptions = new List<string>()
                {

                };

                /*
                var options = allOptions.Where(x => !usedSentences.Contains(x)).ToList();

                if (!options.Any())
                {
                    usedSentences.Clear();
                    usedTopics.Clear();
                    options = allOptions;
                }

                var filteredOptions = new List<string>();
                foreach (var option in options)
                {
                    var matches = Regex.Matches(option, @"\{([^}]*)\}");
                    List<string> topicsInSentence = matches.Cast<Match>().Select(m => m.Groups[1].Value).ToList();

                    if (!topicsInSentence.Any())
                    {
                        filteredOptions.Add(option);
                    }
                    else
                    {
                        var dupes = topicsInSentence.Where(x => usedTopics.Contains(x)).ToList();
                        if (!dupes.Any())
                            filteredOptions.Add(option);
                    }
                }

                if (!filteredOptions.Any())
                {
                    usedTopics.Clear();
                    filteredOptions = options;
                }

                if (filteredOptions.Any())
                {
                    var sentence = PickRandom(filteredOptions);
                    usedSentences.Add(sentence);
                    var matches = Regex.Matches(sentence, @"\{([^}]*)\}");
                    
                    List<string> topicsInSentence = matches.Cast<Match>().Select(m => m.Groups[1].Value).ToList();
                    if (topicsInSentence.Any())
                    {
                        usedTopics.AddRange(topicsInSentence);
                    }

                    return GetStringWithTags(sentence);
                }
                */

                if (sentenceOptions2 == null)
                    return "lost book";

                if (SentenceIndex < 0 || SentenceIndex >= sentenceOptions2.Length)
                    SentenceIndex = 0;

                var sentence = sentenceOptions2[SentenceIndex];
                SentenceIndex++;
                return GetStringWithTags(sentence);

                //return "lost book";
            }
            catch(Exception e)
            {
                ChangedSpecialMod.Instance.Logger.Error(e.Message);
                return "lost book";
            }
        }

        public static string GetBookName()
        {
            if (UseAltMethod)
                return GetBookNameAlt();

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

                // Kid
                new List<string>
                {
                    $"[k]coloring with {charKidsBook.GetNameSpecies()}",

                    $"[k]{charKidsBook.name} and Friends - Sleepover"
                },

                // Person
                new List<string>
                {
                    $"{nameManWoman.GetPossiveName()} diary",
                    $"{charDoctorObj1.GetCharacterName()} and the Laboratory of Doom",
                    $"{charDoctorObj1.GetCharacterName()} eater of {eaterOf}",
                },

                // Why
                new List<string>
                {
                    $"why everyone loves {nameManWoman.GetCharacterName()}",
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
                    $"{thingForBeginners} for beginners",
                },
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
