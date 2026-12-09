using System;
using System.Collections.Generic;
using translator.Models;

namespace translator.Services
{

    //inaxavs teqsts otx enaze
    public static class Texts
    {
        private static readonly Dictionary<string, string[]> Table = new()
        {
            ["toc"] = new[] { "სარჩევი", "Contents", "Содержание", "Sommaire" },
            ["translator"] = new[] { "თარჯიმანი", "Translator", "Переводчик", "Traducteur" },
            ["lessons"] = new[] { "გაკვეთილები (წიგნები)", "Lessons (books)", "Уроки (книги)", "Leçons (livres)" },
            ["test"] = new[] { "შემოწმება (დონეები)", "Test (levels)", "Проверка (уровни)", "Test (niveaux)" },
            ["profile"] = new[] { "პროფილი", "Profile", "Профиль", "Profil" },
            ["exit"] = new[] { "გასვლა", "Log out", "Выход", "Déconnexion" },
            ["correct"] = new[] { "სწორია!", "Correct!", "Правильно!", "Correct !" },
            ["wrong"] = new[] { "არასწორია.", "Wrong.", "Неправильно.", "Incorrect." },
            ["alphabet"] = new[] { "ანბანი", "Alphabet", "Алфавит", "Alphabet" },
            ["levelword"] = new[] { "ლეველი", "Level", "Уровень", "Niveau" },

            ["congrats"] = new[]
     {
                "გილოცავთ! თქვენ გაიარეთ ყველა 15 დონე!",
                "Congratulations! You completed all 15 levels!",
                "Поздравляем! Вы прошли все 15 уровней!",
                "Félicitations ! Vous avez terminé les 15 niveaux !"
            },

            ["nick0"] = new[] { "დამწყები", "Beginner", "Новичок", "Débutant" },
            ["nick1"] = new[] { "მოსწავლე", "Student", "Ученик", "Étudiant" },
            ["nick2"] = new[] { "მკვლევარი", "Explorer", "Исследователь", "Explorateur" },
            ["nick3"] = new[] { "მოგზაური", "Traveler", "Путешественник", "Voyageur" },
            ["nick4"] = new[] { "მთარგმნელი", "Translator", "Переводчик", "Traducteur" },
            ["nick5"] = new[] { "ლინგვისტი", "Linguist", "Лингвист", "Linguiste" },
            ["nick6"] = new[] { "ოსტატი", "Master", "Мастер", "Maître" },
            ["nick7"] = new[] { "ექსპერტი", "Expert", "Эксперт", "Expert" },
            ["nick8"] = new[] { "ჩემპიონი", "Champion", "Чемпион", "Champion" },
            ["nick9"] = new[] { "გმირი", "Hero", "Герой", "Héros" },
            ["nick10"] = new[] { "ბრძენი", "Sage", "Мудрец", "Sage" },
            ["nick11"] = new[] { "გენიოსი", "Genius", "Гений", "Génie" },
            ["nick12"] = new[] { "გურუ", "Guru", "Гуру", "Gourou" },
            ["nick13"] = new[] { "დიდოსტატი", "Grandmaster", "Гроссмейстер", "Grand maître" },
            ["nick14"] = new[] { "ლეგენდა", "Legend", "Легенда", "Légende" },
            ["nick15"] = new[] { "პოლიგლოტი", "Polyglot", "Полиглот", "Polyglotte" },

            ["level1"] = new[] { "აირჩიე თარგმანი", "Pick the translation", "Выбери перевод", "Choisis la traduction" },
            ["level2"] = new[] { "უკუთარგმანი", "Reverse translation", "Обратный перевод", "Traduction inversée" },
            ["level3"] = new[] { "ჩასვი სიტყვა წინადადებაში", "Fill the gap", "Вставь слово", "Complète la phrase" },
            ["level4"] = new[] { "დაწერე თარგმანი", "Type the translation", "Напиши перевод", "Écris la traduction" },
            ["level5"] = new[] { "ააწყვე წინადადება", "Build the sentence", "Составь предложение", "Construis la phrase" },
            ["level6"] = new[] { "თარგმნე წინადადება", "Translate the sentence", "Переведи предложение", "Traduis la phrase" },
            ["level7"] = new[] { "ჩამოხრჩობილა", "Hangman", "Виселица", "Le pendu" },
            ["level8"] = new[] { "ბოსის დონე: სწრაფი მიქსი", "Boss level: speed mix", "Босс: скоростной микс", "Niveau boss : défi rapide" },
            ["level9"] = new[] { "სიტყვების გამოწვევა", "Word challenge", "Испытание слов", "Défi de mots" },
            ["level10"] = new[] { "სიტყვების გამოწვევა 2", "Word challenge 2", "Испытание слов 2", "Défi de mots 2" },
        };

        //abrunebs teqsts momxmareblis mier archeul enaze
        public static string Get(string key, Lang lang)
        {
            return Table.TryGetValue(key, out string[]? values) ? values[(int)lang] : key;
        }

        //abrunebs levelis saxels mshobliur da saswavl enaze
        public static string LevelLabel(int number, User user)
        {
            return Get("levelword", user.Native) + " " + number + " / " + Get("levelword", user.Learning) + " " + number;
        }

        //ushvebs teqst momxmarebelis mshobliur da saswavlad archeul enaze
        public static string Both(string key, User user)
        {
            return Get(key, user.Native) + " / " + Get(key, user.Learning);
        }
    }
}