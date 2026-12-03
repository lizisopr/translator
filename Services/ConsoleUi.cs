using System;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Spectre.Console;

namespace translator.Services
{

    //consoleshi ferebis menu da teqstebis gamotana
    public static class ConsoleUi
    {
        public static string Accent { get; set; } = "#FFAF00";
        private const string LearningColor = "#5F87D7";

        //gamoyofs sataurs panelis saxit da centrshi ayenebs
        public static void Title(string text)
        {
            AnsiConsole.WriteLine();

            var markup = new Markup($"[bold #FFAF00]{Markup.Escape(text)}[/]");
            var panel = new Panel(Align.Center(markup))
            {
                Padding = new Padding(2, 1)
            };
            panel.BorderColor(Color.FromHex("#808000"));

            AnsiConsole.Write(panel);
        }

        //damatebiti info nacrisfrad
        public static void Info(string text)
        {
            AnsiConsole.MarkupLine($"[grey]{Markup.Escape(text)}[/]");
        }

        //warmatebuli pasuxis shemtxvevashi mwvane feri :)
        public static void Good(string text)
        {
            AnsiConsole.MarkupLine($"[green]{Markup.Escape(text)}[/]");
        }

        //shecdomis shemtxvevashi witeli :(
        public static void Bad(string text)
        {
            AnsiConsole.MarkupLine($"[red]{Markup.Escape(text)}[/]");
        }

        public static void Highlight(string text)
        {
            AnsiConsole.MarkupLine($"[bold #FFAF00]{Markup.Escape(text)}[/]");
        }

        public static void Navy(string text)
        {
            AnsiConsole.MarkupLine($"[bold #FFAF00]{Markup.Escape(text)}[/]");
        }

        public static void Learning(string text)
        {
            AnsiConsole.MarkupLine($"[bold {LearningColor}]{Markup.Escape(text)}[/]");
        }

        //kitxulobs momxmareblis mier sheyvanil teqsts
        public static string Ask(string prompt)
        {
            AnsiConsole.Markup($"[bold #FFAF00]{Markup.Escape(prompt)}[/]");

            string? line = Console.ReadLine();
            if (line == null)
            {
                Environment.Exit(0);
            }

            return line.Trim();
        }

        //kitxulobs parols da ekranze simboloebis magivrad * gamoaqvs
        public static string AskSecret(string prompt)
        {
            if (Console.IsInputRedirected)
            {
                return Ask(prompt);
            }

            AnsiConsole.Markup($"[bold {Accent}]{Markup.Escape(prompt)}[/]");
            StringBuilder builder = new StringBuilder();

            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);

                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    break;
                }

                if (key.Key == ConsoleKey.Backspace)
                {
                    if (builder.Length > 0)
                    {
                        builder.Length--;
                        Console.Write("\b \b");
                    }
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    builder.Append(key.KeyChar);
                    Console.Write('*');
                }
            }

            return builder.ToString();

        }

        //gamoaqvs archevnebis sia da archeuli punqtis indeqsi
        public static int AskChoice(string[] options)
        {
            for (int i = 0; i < options.Length; i++)
            {
                AnsiConsole.MarkupLine($"[bold {Accent}]{i + 1}.[/] {Markup.Escape(options[i])}");
            }
            while (true)
            {
                string input = Ask("> ");
                if (int.TryParse(input, out int number) && number >= 1 && number <= options.Length)
                {
                    return number - 1;
                }

                Bad($"Enter a number from 1 to {options.Length}.");
            }
        }

        //gamoaqvs monacemebi cxrilis saxit
        public static void ShowTable(string[] headers, List<string[]> rows)
        {
            var table = new Table().BorderColor(Color.FromHex(Accent));

            foreach (string header in headers)
            {
                table.AddColumn(new TableColumn($"[bold {Accent}]{Markup.Escape(header)}[/]"));
            }

            foreach (string[] row in rows)
            {
                table.AddRow(row.Select(cell => Markup.Escape(cell)).ToArray());
            }

            AnsiConsole.Write(table);
        }

        //gamoaqvs spinneris animacia mititebuli drois ganmavlobashi
        public static void ShowStatus(string message, int seconds = 3)
        {
            AnsiConsole.Status()
                .Spinner(new Dots14Spinner())
                .SpinnerStyle(new Style(Color.FromHex(Accent)))
                .Start(message, ctx =>
                {
                    Thread.Sleep(seconds * 1000);
                });
        }
    }
}