using Glitch.IO;
using System.Collections.Immutable;

namespace Glitch.Functional.Effects;

public static partial class IO
{
    public static class File
    {
        public static IO<bool> Exists(FileInfo file) => Lift(_ => file.Exists);
        public static IO<bool> Exists(FilePath path) => Lift(_ => System.IO.File.Exists(path));

        public static IO<Unit> Delete(FileInfo file) => Lift(_ => file.Delete());
        public static IO<Unit> Delete(FilePath path) => Delete(new FileInfo(path));

        public static Func<FilePath, IO<FileInfo>> Copy(FileInfo file) => dest => Lift(_ => file.CopyTo(dest));
        public static Func<FilePath, IO<FileInfo>> Copy(FilePath path) => Copy(new FileInfo(path));

        public static Func<FilePath, IO<FileInfo>> CopyWithOverwrite(FileInfo file) => dest => Lift(_ => file.CopyTo(dest, true));
        public static Func<FilePath, IO<FileInfo>> CopyWithOverwrite(FilePath path) => CopyWithOverwrite(new FileInfo(path));

        public static Func<FilePath, IO<FileInfo>> Move(FileInfo file) => dest => Lift(_ => file.MoveTo(dest)) >>> Return(new FileInfo(dest));
        public static Func<FilePath, IO<FileInfo>> Move(FilePath path) => Move(new FileInfo(path));

        public static Func<FilePath, IO<FileInfo>> MoveWithOverwrite(FileInfo file) => dest => Lift(_ => file.MoveTo(dest, true)) >>> Return(new FileInfo(dest));
        public static Func<FilePath, IO<FileInfo>> MoveWithOverwrite(FilePath path) => MoveWithOverwrite(new FileInfo(path));

        public static IO<FileStream> Create(FileInfo file) => Use(f => file.Create());
        public static IO<FileStream> Create(FilePath path) => Return(new FileInfo(path)).AndThen(Create);

        public static IO<FileStream> OpenRead(FileInfo file) => Use(f => file.OpenRead());
        public static IO<FileStream> OpenRead(FilePath path) => Return(new FileInfo(path)).AndThen(OpenRead);

        public static IO<FileStream> OpenWrite(FileInfo file) => Use(f => file.OpenWrite());
        public static IO<FileStream> OpenWrite(FilePath path) => Return(new FileInfo(path)).AndThen(OpenWrite);

        public static IO<StreamReader> OpenText(FileInfo file) => Use(f => file.OpenText());
        public static IO<StreamReader> OpenText(FilePath path) => Return(new FileInfo(path)).AndThen(OpenText);

        public static IO<StreamWriter> CreateText(FileInfo file) => Use(f => file.CreateText());
        public static IO<StreamWriter> CreateText(FilePath path) => Return(new FileInfo(path)).AndThen(CreateText);

        public static IO<StreamWriter> AppendText(FileInfo file) => Use(f => file.AppendText());
        public static IO<StreamWriter> AppendText(FilePath path) => Return(new FileInfo(path)).AndThen(AppendText);

        public static IO<string> ReadAllText(FileInfo file) => Lift(f => file.ReadAllText());
        public static IO<string> ReadAllText(FilePath path) => Return(new FileInfo(path)).AndThen(ReadAllText);

        public static IO<ImmutableArray<string>> ReadAllLines(FileInfo file) => Lift(f => file.ReadAllLines()) * ImmutableArray.CreateRange;
        public static IO<ImmutableArray<string>> ReadAllLines(FilePath path) => Return(new FileInfo(path)).AndThen(ReadAllLines);

        public static Func<string, IO<Unit>> WriteAllText(FileInfo file) => (string text) => Lift(f => file.WriteAllText(text));
        public static Func<string, IO<Unit>> WriteAllText(FilePath path) => WriteAllText(new FileInfo(path));

        public static Func<IEnumerable<string>, IO<Unit>> WriteAllLines(FileInfo file) => (IEnumerable<string> lines) => Lift(f => file.WriteAllLines(lines));
        public static Func<IEnumerable<string>, IO<Unit>> WriteAllLines(FilePath path) => WriteAllLines(new FileInfo(path));
    }
}