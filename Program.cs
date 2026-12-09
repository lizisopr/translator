using System.Text;
using translator.Exceptions;
using translator.Levels;
using translator.Models;
using translator.Services;

//UTF8 imistvis rom konsolshi qartuli da sxva enebi sworad gamoisaxos
Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

UserStore users = new UserStore(Path.Combine(FileStorage.DataDir, "users.txt"));

//vtvirtavt tamashistvis sawiro sityvebsa da winadadebebs shesabamisi failebidan
GameData data = new GameData(
    new DictionaryStore(Path.Combine(FileStorage.DataDir, "dictionary.txt")),
    new SentenceStore(Path.Combine(FileStorage.DataDir, "sentences.txt")));

//wignebis monacemebi failebidan
//anbani kodshia tvitonve agebuli
BookStore books = new BookStore(Path.Combine(FileStorage.DataDir, "Books"));
AlphabetStore alphabet = new AlphabetStore();

Lang[] learnable = { Lang.En, Lang.Ru, Lang.Fr };

//mtavari cikli programa mushaobs iiqamde sanam momxmarebeli exits ar aarchevs
while (true)
{
    ConsoleUi.Title("LinguaTranslator — translator and language learning");
    int choice = ConsoleUi.AskChoice(new[] { "Register", "Log in", "Exit" });

    User? user;
    if (choice == 0)
    {
        user = Register();
    }
    else if (choice == 1)
    {
        user = Login();
    }
    else
    {
        ConsoleUi.Info("Goodbye!");
        return;
    }

    if (user != null)
    {
        Themes.Apply(user);

        //
        if (user.IsAdmin)
        {
            AdminMenu();
        }
        else
        {
            MainMenu(user);
        }

        ConsoleUi.Accent = Themes.Hex("Orange1");
    }
}

//registraciis metodi
User? Register()
{
    ConsoleUi.Title("Registration");

    string name;
    while (true)
    {
        name = ConsoleUi.Ask("Username (Enter = back): ");
        if (name.Length == 0)
        {
            return null;
        }

        //momxmareblis username unda sheicavdes minimum 3 asos da dasashvebia mxolod asoebi ricxvebi da '_'
        if (name.Length < 3 || !name.All(c => char.IsLetterOrDigit(c) || c == '_'))
        {
            ConsoleUi.Bad("Username must be at least 3 letters/digits (underscore allowed).");
            continue;
        }

        //vamowmebt arsebobs tu ara msgavsi usernames mqone momxmarebeli
        if (users.Find(name) != null)
        {
            ConsoleUi.Bad(new UserAlreadyExistsException(name).Message);
            continue;
        }
        break;
    }

    string password;

    //parolis sheyvana da dadastureba
    while (true)
    {
        password = ConsoleUi.AskSecret("Password (at least 4 characters): ");
        if (password.Length < 4)
        {
            ConsoleUi.Bad("Password is too short.");
            continue;
        }
        string again = ConsoleUi.AskSecret("Repeat password: ");

        //vamowmebt emtxveva tu ara ganmeorebit paroli pirvels
        if (again != password)
        {
            ConsoleUi.Bad("Passwords do not match.");
            continue;
        }
        break;
    }

    //momxmarebeli irchevs saswavl enas
    Console.WriteLine("Which language do you want to learn?");
    int languageChoice = ConsoleUi.AskChoice(learnable.Select(LangInfo.Name).ToArray());
    Lang learning = learnable[languageChoice];

    try
    {
        User user = users.Create(name, password, learning);
        ConsoleUi.Good($"Registration complete! Welcome, {user.Username}. Language to learn: {LangInfo.Name(learning)}");
        return user;
    }
    //tu momxmareblis username ukve dakavebulia vushvebt errors
    catch (UserAlreadyExistsException ex)
    {
        ConsoleUi.Bad(ex.Message);
        return null;
    }
}

User? Login()
{
    ConsoleUi.Title("Log in");
    //momxmarebels aqvs avtorizaciis mxolod 3 mcdeloba
    for (int attempt = 1; attempt <= 3; attempt++)
    {
        string name = ConsoleUi.Ask("Username (Enter = back): ");
        if (name.Length == 0)
        {
            return null;
        }
        string password = ConsoleUi.AskSecret("Password: ");
        try
        {
            //vamowmebt moxmamreblis monacemebs
            User user = users.Authenticate(name, password);
            ConsoleUi.Good($"Welcome, {user.Username}!");
            return user;
        }
        catch (InvalidCredentialsException ex)
        {
            ConsoleUi.Bad($"{ex.Message} ({attempt}/3)");
        }
    }
    return null;
}

//adminis calke menu
void AdminMenu()
{
    while (true)
    {
        ConsoleUi.Title("Admin Dashboard");
        int choice = ConsoleUi.AskChoice(new[]
        {
            "Mistakes per level",
            "Users who completed all 15 levels",
            "Most popular learning language",
            "Users per level",
            "Log out"
        });

        switch (choice)
        {
            case 0:
                ShowMistakeStatistics();
                break;
            case 1:
                ShowCompletedStatistics();
                break;
            case 2:
                ShowLanguageStatistics();
                break;
            case 3:
                ShowLevelDistribution();
                break;
            default:
                users.Save();
                return;
        }
    }
}

List<User> Learners()
{
    return users.All.Where(u => u.Role == UserRole.User).ToList();
}

//shecdomebis statistikea administvis
void ShowMistakeStatistics()
{
    ConsoleUi.Title("Mistakes per level");

    List<string[]> rows = new List<string[]>();
    foreach (LevelStat stat in data.Statistics.All)
    {
        rows.Add(new[]
        {
            $"Level {stat.Level}",
            stat.Attempts.ToString(),
            stat.Mistakes.ToString(),
            $"{stat.MistakeRate:0.#}%"
        });
    }
    ConsoleUi.ShowTable(new[] { "Level", "Questions", "Mistakes", "Mistake rate" }, rows);

    LevelStat? worst = data.Statistics.MostMistakes();
    if (worst != null)
    {
        ConsoleUi.Highlight($"Most mistakes: Level {worst.Level} ({worst.Mistakes} mistakes)");
    }
    else
    {
        ConsoleUi.Info("No mistakes recorded yet.");
    }

    ConsoleUi.Ask("Press Enter to go back...");
}

//ramdenma shedzlo 15 levelis dasruleba
void ShowCompletedStatistics()
{
    ConsoleUi.Title("Users who completed all 15 levels");

    List<User> learners = Learners();
    ConsoleUi.Highlight($"{StatisticsStore.CompletedCount(learners)} of {learners.Count} users");

    ConsoleUi.Ask("Press Enter to go back...");
}

//yvelaze xshirad archeuli saswavli ena
void ShowLanguageStatistics()
{
    ConsoleUi.Title("Most popular learning language");

    Dictionary<Lang, int> counts = StatisticsStore.LanguageCounts(Learners());
    List<KeyValuePair<Lang, int>> sorted = counts.OrderByDescending(pair => pair.Value).ToList();

    List<string[]> rows = sorted
        .Select(pair => new[] { LangInfo.Name(pair.Key), pair.Value.ToString() })
        .ToList();
    ConsoleUi.ShowTable(new[] { "Language", "Users" }, rows);

    if (sorted[0].Value > 0)
    {
        ConsoleUi.Highlight($"Most popular: {LangInfo.Name(sorted[0].Key)} ({sorted[0].Value} users)");
    }
    else
    {
        ConsoleUi.Info("No users yet.");
    }

    ConsoleUi.Ask("Press Enter to go back...");
}

//ramdeni momxmarebelia tito levelze gacherebuli
void ShowLevelDistribution()
{
    ConsoleUi.Title("Users per level");

    List<User> learners = Learners();
    int[] perLevel = StatisticsStore.UsersPerLevel(learners);

    List<string[]> rows = new List<string[]>();
    for (int n = 1; n <= User.MaxLevel; n++)
    {
        rows.Add(new[] { $"Level {n}", perLevel[n - 1].ToString() });
    }
    rows.Add(new[] { "All levels completed", StatisticsStore.CompletedCount(learners).ToString() });
    ConsoleUi.ShowTable(new[] { "Level", "Users currently here" }, rows);

    ConsoleUi.Ask("Press Enter to go back...");
}


//momxmareblebis menu
void MainMenu(User user)
{
    while (true)
    {
        ConsoleUi.Title(Texts.Both("toc", user));
        ConsoleUi.Info($"{user.Username} | {user.Nickname} | {user.Points} points | level: {Math.Min(user.Level, User.MaxLevel)}/{User.MaxLevel}");
        string[] items =
        {
            Texts.Both("translator", user),
            Texts.Both("lessons", user),
            Texts.Both("test", user),
            Texts.Both("alphabet", user),
            Texts.Both("profile", user),
            Texts.Both("exit", user)
        };
        int choice = ConsoleUi.AskChoice(items);
        switch (choice)
        {
            case 0:
                RunTranslator();
                break;
            case 1:
                RunLessons(user);
                break;
            case 2:
                if (RunTest(user))
                {
                    return;
                }
                break;
            case 3:
                ShowAlphabet(user);
                break;
            case 4:
                if (ShowProfile(user))
                {
                    return;
                }
                break;
            default:
                users.Save();
                return;
        }
    }
}

//momxmarebeli irhevs saswavl enas
Lang PickLanguage(string prompt, Lang? exclude)
{
    Lang[] options = LangInfo.All.Where(l => l != exclude).ToArray();
    Console.WriteLine(prompt);
    int index = ConsoleUi.AskChoice(options.Select(LangInfo.Name).ToArray());
    return options[index];
}

//targmna
void RunTranslator()
{
    //momxmarebeli irchevs sawyis da samizne enas
    ConsoleUi.Title("Translator");
    Lang from = PickLanguage("Translate from:", null);
    Lang to = PickLanguage("Translate to:", from);

    while (true)
    {
        string word = ConsoleUi.Ask($"[{LangInfo.Name(from)} → {LangInfo.Name(to)}] word or phrase (Enter = back): ");
        if (word.Length == 0)
        {
            return;
        }

        try
        {
            //jer leqsikonshi vedzebt targmans shemdeg winadadebebis failshi tu ver vipovit vushvebt errors
            string result = data.Dictionary.Find(from, to, word)
                ?? data.Sentences.Find(from, to, word)
                ?? throw new WordNotFoundException(word);
            ConsoleUi.Good("  " + result);
        }
        catch (WordNotFoundException ex)
        {
            //momxmarebels sheudzlia targmani tviton chaweros sityvis tu sistemashi ar gvaqvs
            ConsoleUi.Info("  " + ex.Message);
            string added = ConsoleUi.Ask($"  Enter the translation ({LangInfo.Name(to)}) to add it to the dictionary (Enter = skip): ");
            if (added.Length > 0)
            {
                data.Dictionary.Add(from, to, word, added);
                ConsoleUi.Good("  Added to the dictionary file.");
            }
        }
    }
}

//wignis archeva da wakitxva ori enit
void RunLessons(User user)
{
    ConsoleUi.Title(Texts.Both("lessons", user));
    if (books.Books.Count == 0)
    {
        ConsoleUi.Bad("No books found (Data/Books).");
        return;
    }

    List<string> titles = new List<string>();
    for (int b = 0; b < books.Books.Count; b++)
    {
        string mark = user.ReadBooks.Contains(b) ? "[✓] " : "[ ] ";
        titles.Add(mark + books.Books[b].Title[(int)user.Native] + " / " + books.Books[b].Title[(int)user.Learning]);
    }
    titles.Add("← Back");
    int pick = ConsoleUi.AskChoice(titles.ToArray());
    if (pick == books.Books.Count)
    {
        return;
    }
    Book book = books.Books[pick];

    Console.WriteLine("How do you want to read?");
    int mode = ConsoleUi.AskChoice(new[]
    {
        $"Top: {LangInfo.Name(user.Learning)}, below: {LangInfo.Name(user.Native)} translation",
        $"Top: {LangInfo.Name(user.Native)}, below: {LangInfo.Name(user.Learning)} translation"
    });
    Lang top = mode == 0 ? user.Learning : user.Native;
    Lang bottom = mode == 0 ? user.Native : user.Learning;

    //wignebis satauri da abzacebi archeul enaze
    ConsoleUi.Title(book.Title[(int)top]);
    for (int i = 0; i < book.Paragraphs.Count; i++)
    {
        string[] paragraph = book.Paragraphs[i];
        Console.WriteLine();
        ConsoleUi.Highlight($"{i + 1}. {paragraph[(int)top]}");
        ConsoleUi.Info($"   → {paragraph[(int)bottom]}");
        string answer = ConsoleUi.Ask("   (Enter = next, q = quit) ");
        if (answer.ToLowerInvariant() == "q")
        {
            return;
        }
    }
    //dasrulebis shemdeg wakitxul wigns vamatebt useris siashi da vinaxavt monacemebs
    user.ReadBooks.Add(pick);
    users.Save();
    ConsoleUi.Good("Book finished!");
}

//momxmarebeli irchevs enas da vachvenebt asoebs 11-11 striqonshi
void ShowAlphabet(User user)
{
    ConsoleUi.Title(Texts.Both("alphabet", user));

    string[] items = LangInfo.All.Select(LangInfo.Name).Append("← Back").ToArray();
    while (true)
    {
        int pick = ConsoleUi.AskChoice(items);
        if (pick == LangInfo.All.Length)
        {
            return;
        }

        Lang lang = LangInfo.All[pick];
        string[] letters = alphabet.Letters(lang);

        Console.WriteLine();
        if (lang == user.Learning)
        {
            ConsoleUi.Learning($"{LangInfo.Name(lang)} ★");
        }
        else
        {
            ConsoleUi.Highlight(LangInfo.Name(lang));
        }

        for (int i = 0; i < letters.Length; i += 11)
        {
            ConsoleUi.Highlight(string.Join("  ", letters.Skip(i).Take(11)));
        }
        ConsoleUi.Info($"{letters.Length} letters");
        Console.WriteLine();
    }
}

//levelis archevis da tamashis dawyebis metodi
bool RunTest(User user)
{
    while (true)
    {
        ConsoleUi.Title(Texts.Both("test", user));
        string[] items = new string[User.MaxLevel + 1];
        for (int n = 1; n <= User.MaxLevel; n++)
        {
            string status = n < user.Level ? "[✓]" : n == user.Level ? "[>]" : "[ ]";
            items[n - 1] = $"{status} {Texts.LevelLabel(n, user)}";
        }
        items[User.MaxLevel] = "← Back";

        int pick = ConsoleUi.AskChoice(items);
        if (pick == User.MaxLevel)
        {
            return false;
        }

        int number = pick + 1;
        if (number > user.Level)
        {
            ConsoleUi.Bad("This level is locked — complete the previous levels first.");
            continue;
        }

        bool practice = number < user.Level;
        Level level = LevelFactory.Create(number, data, user);
        bool passed = level.Play(practice);
        users.Save();

        //mxolod bolo (15) levelis pirvelad gavlis shemdeg: finale, 3-wamiani Dots14 spineri da profili
        if (passed && !practice && number == User.MaxLevel)
        {
            Finale(user);
            ConsoleUi.ShowStatus("Saving your progress...", 3);
            if (ShowProfile(user))
            {
                return true;
            }
        }
    }
}

//bolo levelis dasrulebis shemdeg milocva
void Finale(User user)
{
    Console.WriteLine();
    ConsoleUi.Highlight("      ★            ★            ★");
    ConsoleUi.Highlight("     ★★★        ★★★         ★★★");
    ConsoleUi.Highlight("   ★★★★★     ★★★★★      ★★★★★");
    ConsoleUi.Highlight("      ★★          ★★           ★★");
    Console.WriteLine();
    ConsoleUi.Good(Texts.Get("congrats", user.Learning));
    ConsoleUi.Good(Texts.Get("congrats", user.Native));
    ConsoleUi.Highlight($"Nickname: {user.Nickname} | Points: {user.Points}");
    ConsoleUi.Info("Tip: you can start everything again in Profile -> Reset progress.");
}

//monacemebi, medlebi da profilis martvi punqtebi
bool ShowProfile(User user)
{
    while (true)
    {
        ConsoleUi.Title(Texts.Both("profile", user));
        Console.WriteLine($"Username      : {user.Username}");
        Console.WriteLine($"Nickname      : {user.Nickname}");
        ConsoleUi.Learning($"Learning      : {LangInfo.Name(user.Learning)}");
        Console.WriteLine($"Points        : {user.Points}");
        Console.WriteLine($"Books read    : {user.ReadBooks.Count}/{books.Books.Count}");
        if (user.Completed)
        {
            ConsoleUi.Highlight("Level         : all 15 levels completed  ★ ★ ★");
        }
        else
        {
            Console.WriteLine($"Level         : {user.Level}/{User.MaxLevel}");
        }
        Console.WriteLine($"Theme         : {user.Theme}");

        List<string> medals = Medals.Earned(user, books.Books.Count);
        Console.WriteLine("Medals        : " + (medals.Count == 0 ? "none yet" : ""));
        foreach (string medal in medals)
        {
            ConsoleUi.Highlight("   ★ " + medal);
        }

        int action = ConsoleUi.AskChoice(new[]
        {
            "Back",
            "Change learning language",
            "Change theme",
            "Change username",
            "Change password",
            "Reset progress (start all levels and books again)",
            "Delete account"
        });

        switch (action)
        {
            case 0:
                return false;
            case 1:
                ChangeLearningLanguage(user);
                break;
            case 2:
                ChangeTheme(user);
                break;
            case 3:
                ChangeUsername(user);
                break;
            case 4:
                ChangePassword(user);
                break;
            case 5:
                ResetProgress(user);
                break;
            default:
                if (DeleteAccount(user))
                {
                    return true;
                }
                break;
        }
    }
}

//saswavli enis shecvla
void ChangeLearningLanguage(User user)
{
    Lang[] options = learnable.Where(l => l != user.Learning && l != user.Native).ToArray();
    string[] names = options.Select(LangInfo.Name).Append("← Cancel").ToArray();

    Console.WriteLine("Choose a new language to learn:");
    int pick = ConsoleUi.AskChoice(names);
    if (pick == options.Length)
    {
        return;
    }

    Lang next = options[pick];
    if (data.Dictionary.Pairs(next, user.Native).Count < 10)
    {
        ConsoleUi.Bad("There are not enough words for this language yet.");
        return;
    }

    ConsoleUi.Info("Your points, level and books stay. The mistakes notebook is separate for each language.");
    string confirm = ConsoleUi.Ask($"Switch to {LangInfo.Name(next)}? Type YES to confirm: ");
    if (confirm.Equals("yes", StringComparison.OrdinalIgnoreCase))
    {
        users.ChangeLearning(user, next);
        ConsoleUi.Good($"Now you are learning {LangInfo.Name(user.Learning)}. Nickname: {user.Nickname}");
    }
    else
    {
        ConsoleUi.Info("Cancelled.");
    }
}

//ferebis shecvla mititebuli palitridan feris amorchevis shedegad
void ChangeTheme(User user)
{
    string[] names = Themes.Names;
    Console.WriteLine("Choose a theme:");
    int index = ConsoleUi.AskChoice(names);

    user.Theme = names[index];
    Themes.Apply(user);
    users.Save();
    ConsoleUi.Good($"Theme changed to {user.Theme}.");
}

//usernames shecvla parolis shemowmebis shemdeg
void ChangeUsername(User user)
{
    string newName = ConsoleUi.Ask("New username (Enter = cancel): ");
    if (newName.Length == 0)
    {
        return;
    }

    string password = ConsoleUi.AskSecret("Current password: ");
    try
    {
        if (users.Rename(user, password, newName))
        {
            ConsoleUi.Good($"Username changed to {user.Username}.");
        }
        else
        {
            ConsoleUi.Bad("Username must be at least 3 letters/digits (underscore allowed).");
        }
    }
    catch (InvalidCredentialsException ex)
    {
        ConsoleUi.Bad(ex.Message);
    }
    catch (UserAlreadyExistsException ex)
    {
        ConsoleUi.Bad(ex.Message);
    }
}

//parolis shecvla mimdinare parolis shemowmebit
void ChangePassword(User user)
{
    string current = ConsoleUi.AskSecret("Current password (Enter = cancel): ");
    if (current.Length == 0)
    {
        return;
    }

    string next = ConsoleUi.AskSecret("New password (at least 4 characters): ");
    if (next.Length < 4)
    {
        ConsoleUi.Bad("Password is too short.");
        return;
    }
    if (ConsoleUi.AskSecret("Repeat new password: ") != next)
    {
        ConsoleUi.Bad("Passwords do not match.");
        return;
    }

    if (users.ChangePassword(user, current, next))
    {
        ConsoleUi.Good("Password changed.");
    }
    else
    {
        ConsoleUi.Bad("Current password is wrong.");
    }
}

//progresis ganulebis metodi
void ResetProgress(User user)
{
    string confirm = ConsoleUi.Ask("This will erase your points, level and books progress. Type YES to confirm: ");
    if (confirm.Equals("yes", StringComparison.OrdinalIgnoreCase))
    {
        users.ResetProgress(user);
        ConsoleUi.Good("Progress has been reset. You can start again from level 1.");
    }
    else
    {
        ConsoleUi.Info("Cancelled.");
    }
}

//momxmareblis equntis washlis metodi
bool DeleteAccount(User user)
{
    string confirm = ConsoleUi.Ask($"This will permanently delete your account. Type your username ({user.Username}) to confirm: ");
    if (confirm.Equals(user.Username, StringComparison.OrdinalIgnoreCase))
    {
        users.Delete(user);
        ConsoleUi.Good("Your account has been deleted.");
        return true;
    }

    ConsoleUi.Info("Cancelled.");
    return false;
}