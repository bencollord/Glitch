using Glitch.IO;
using System.Collections.Immutable;

namespace Glitch.Functional.Effects;

public static partial class IO
{
    public static class Directory
    {
        public static IO<bool> Exists(DirectoryInfo directory) => Lift(_ => directory.Exists);
        public static IO<bool> Exists(FilePath path) => Lift(_ => System.IO.File.Exists(path));

        public static IO<Unit> Delete(DirectoryInfo directory) => Lift(_ => directory.Delete());
        public static IO<Unit> Delete(FilePath path) => Delete(new DirectoryInfo(path));

        public static IO<DirectoryInfo> Create(DirectoryInfo directory) => Return(directory).Do(d => d.Create());
        public static IO<DirectoryInfo> Create(FilePath path) => Return(new DirectoryInfo(path)).AndThen(Create);

        public static Func<FilePath, IO<DirectoryInfo>> CreateSubdirectory(DirectoryInfo directory) => path => Lift(_ => directory.CreateSubdirectory(path));
        public static Func<FilePath, IO<DirectoryInfo>> CreateSubdirectory(FilePath path) => CreateSubdirectory(new DirectoryInfo(path));

        public static IO<IEnumerable<DirectoryInfo>> EnumerateDirectories(DirectoryInfo directory) => Lift(_ => directory.EnumerateDirectories());
        public static IO<IEnumerable<DirectoryInfo>> EnumerateDirectories(FilePath path) => EnumerateDirectories(new DirectoryInfo(path));
        
        public static IO<IEnumerable<DirectoryInfo>> EnumerateAllDirectories(DirectoryInfo directory) => Lift(_ => directory.EnumerateDirectories("*", SearchOption.AllDirectories));
        public static IO<IEnumerable<DirectoryInfo>> EnumerateAllDirectories(FilePath path) => EnumerateAllDirectories(new DirectoryInfo(path));
        
        public static Func<string, IO<IEnumerable<DirectoryInfo>>> SearchDirectories(DirectoryInfo directory) => pattern => Lift(_ => directory.EnumerateDirectories(pattern));
        public static Func<string, IO<IEnumerable<DirectoryInfo>>> SearchDirectories(FilePath path) => SearchDirectories(new DirectoryInfo(path));
        
        public static Func<string, IO<IEnumerable<DirectoryInfo>>> SearchAllDirectories(DirectoryInfo directory) => pattern => Lift(_ => directory.EnumerateDirectories(pattern, SearchOption.AllDirectories));
        public static Func<string, IO<IEnumerable<DirectoryInfo>>> SearchAllDirectories(FilePath path) => SearchAllDirectories(new DirectoryInfo(path));

        public static IO<IEnumerable<FileInfo>> EnumerateFiles(DirectoryInfo directory) => Lift(_ => directory.EnumerateFiles());
        public static IO<IEnumerable<FileInfo>> EnumerateFiles(FilePath path) => EnumerateFiles(new DirectoryInfo(path));
        
        public static IO<IEnumerable<FileInfo>> EnumerateAllFiles(DirectoryInfo directory) => Lift(_ => directory.EnumerateFiles("*", SearchOption.AllDirectories));
        public static IO<IEnumerable<FileInfo>> EnumerateAllFiles(FilePath path) => EnumerateAllFiles(new DirectoryInfo(path));
        
        public static Func<string, IO<IEnumerable<FileInfo>>> SearchFiles(DirectoryInfo directory) => pattern => Lift(_ => directory.EnumerateFiles(pattern));
        public static Func<string, IO<IEnumerable<FileInfo>>> SearchFiles(FilePath path) => SearchFiles(new DirectoryInfo(path));
        
        public static Func<string, IO<IEnumerable<FileInfo>>> SearchAllFiles(DirectoryInfo directory) => pattern => Lift(_ => directory.EnumerateFiles(pattern, SearchOption.AllDirectories));
        public static Func<string, IO<IEnumerable<FileInfo>>> SearchAllFiles(FilePath path) => SearchAllFiles(new DirectoryInfo(path));
    }
}