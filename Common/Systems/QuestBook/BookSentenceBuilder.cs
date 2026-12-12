using ChangedSpecialMod.Common.Systems.TagObjects;
using ChangedSpecialMod.Utilities;
using static ChangedSpecialMod.Common.Systems.BookQuestSystem;

namespace ChangedSpecialMod.Common.Systems.QuestBook
{
    public abstract class BookSentenceBuilder
    {
        protected static T Choose<T>(params T[] items)
        {
            return ChangedUtils.Choose(items);
        }

        // Not all tribes, but to easily organize them
        public string GetTribeName()
        {
            return Choose(
                "Awá",
                "Korubo",
                "Yanomami",
                "Piripkura",
                "Kawahiva",
                "Nukak",
                "Ayoreo",
                "Tagaeri",
                "Taromenane",
                "Rukai",

                // Brazil
                "Awá-Guajá",
                "Akuntsu",
                "Hi-Merimã",
                "Kanoê",
                "Katawixi",
                "Pirititi",
                "Zo’é",
                "Kulina",
                "Matsés",
                "Marubo",
                "Matis",
                "Tukano",
                //"Pirahã",
                //"Waimiri-Atroari",
                "Yanomami",

                // Peru
                "Mashco Piro",
                "Isconahua",
                "Murunahua",
                "Chitonahua",
                "Mastanahua",
                "Nanti",
                "Matsigenka",
                "Amahuaca",
                "Kakataibo",
                "Yora",
                "Yine",
                "Sharanahua",
                "Yaminahua",
                "Kapanawa",
                "Iquito",
                "Arabela",
                "Asháninka",

                // Ecuador
                "Waorani",
                "Dugakaeri",

                // Colombia
                "Yuri",
                "Carabayo",

                // Bolivia
                "Toromona",
                "Pacahuara",
                "Yuqui",
                "Chacobo",
                "Ese Ejja",
                "Araona",
                "Tsimane",
                "Mosetén",

                // Paraguay
                "Mbyá Guaraní",
                "Aché",

                // Venezuela
                "Hoti",
                "Piaroa",

                // Taiwan
                "Amis",
                "Atayal",
                "Paiwan",
                "Bunun",
                "Tsou",
                "Puyuma",
                "Thao",
                "Saisiyat",
                "Tao",
                "Kavalan",
                "Truku",
                "Rukai",
                "Sakizaya",
                "Seediq",
                "Yami"
            );
        }

        public abstract string GetSillyTitle(BookTitleContext context);

        public abstract string GetUndergroundAdventure(string location, bool isCountry = false);

        public abstract string GetCountryOfWorld(
            string countryEurope,
            string countryAfrica,
            string countryAsia,
            string country1);

        public abstract string GetSentenceVideoGame(string number1, VideoGameTagObjectList videoGameTagObjectList);

        public abstract string GetSentencePlanet(PlanetTagObjectList planetTagObjectList);

        public abstract string GetSentenceConflict(string country1, string city1, string number2, string country2);

        public abstract string GetSentenceCity(string number1, string city1);
        
        public abstract string GetSentenceCountry(string country1, string countryEurope, string countryAfrica, string countryAsia);

        public abstract string GetSentenceHowTo(string animalWithFur1, string animal1);

        public abstract string GetSentenceAnimal(string animal1, string animals1, string city1, string country1);

        public abstract string GetSentenceMythology(string country1);

        public abstract string GetSentenceFood(string number1, string vegetable1, string vegetables1, string country1, string fruits1);

        public abstract string GetSentenceTribe(string tribeWarrior, string tribe, string animal1);

        public abstract string GetSentencePerson(string nameManWoman, string tribeWarrior, string tribe1, string animal1);
    }
}
