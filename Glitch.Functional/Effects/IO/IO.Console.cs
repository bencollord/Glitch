using Glitch.Functional;

namespace Glitch.Functional.Effects;


public static partial class IO
{
    public static class Console
    {
        public static IO<TextReader> StdIn => Return(System.Console.In);
        public static IO<TextWriter> StdOut => Return(System.Console.Out);
        public static IO<TextWriter> StdErr => Return(System.Console.Error);

        public static IO<DateTime> Now => Lift(_ => DateTime.Now);
        public static IO<DateTimeOffset> LocalNow => Lift(_ => DateTimeOffset.Now);
        public static IO<DateTimeOffset> UtcNow => Lift(_ => DateTimeOffset.UtcNow);

        public static IO<ConsoleColor> ForegroundColor => Return(System.Console.ForegroundColor);
        public static IO<ConsoleColor> BackgroundColor => Return(System.Console.BackgroundColor);

        public static IO<Unit> SetForegroundColor(ConsoleColor color) => Lift(_ => System.Console.ForegroundColor = color) * Unit.Ignore;
        public static IO<Unit> SetBackgroundColor(ConsoleColor color) => Lift(_ => System.Console.BackgroundColor = color) * Unit.Ignore;

        public static IO<ConsoleKeyInfo> ReadKey() => Lift(_ => System.Console.ReadKey());
        public static IO<Option<string>> ReadLine() => Lift(_ => Option.Maybe(System.Console.ReadLine()));
        public static IO<Unit> Write(string text) => Lift(_ => System.Console.Write(text));
        public static IO<Unit> Write<T>(T value) => Lift(_ => System.Console.Write(value));
        public static IO<Unit> WriteLine() => Lift(_ => System.Console.WriteLine());
        public static IO<Unit> WriteLine(string text) => Lift(_ => System.Console.WriteLine(text));
        public static IO<Unit> Clear() => Lift(_ => System.Console.Clear());
    }
}