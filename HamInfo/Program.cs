using System;
using CommandLine;
using MiloLib;
using MiloLib.Assets;

namespace HamInfo
{
    static class Program
    {
        [Verb("info", HelpText = "Show info about a milo.")]
        public class InfoOptions
        {
            [Value(0, MetaName = "file", Required = true, HelpText = "Path to milo.")]
            public string Path { get; set; } = "";
        }
        
        [Verb("tree", HelpText = "Print full milo tree.")]
        public class TreeOptions
        {
            [Value(0, MetaName = "file", Required = true, HelpText = "Path to milo.")]
            public string Path { get; set; } = "";
        }

        static void Main(string[] args)
        {
            Parser.Default.ParseArguments<InfoOptions, TreeOptions>(args)
                .WithParsed<InfoOptions>(o => ShowInfo(o))
                .WithParsed<TreeOptions>(_ => Console.WriteLine("todo"))
                .WithNotParsed(errs => Environment.ExitCode = 1);
        }

        static void ShowInfo(InfoOptions o)
        {
            MiloFile milo = new MiloFile(o.Path);

            Console.WriteLine($"-- {milo.dirMeta.name} --");
            Console.WriteLine($"Compression type: {milo.compressionType}");
            Console.WriteLine($"File path: {milo.filePath}");
            Console.WriteLine($"Endianness: {milo.endian}");
            Console.WriteLine();

            var clips = GetEntry(milo.dirMeta, "clips")?.dir;
            var easyAnims = GetEntry(milo.dirMeta, "easy");
            var mediumAnims = GetEntry(milo.dirMeta, "medium");
            var hardAnims = GetEntry(milo.dirMeta, "expert");
            var midiBank = GetEntry(milo.dirMeta, "midi_bank");
            var moveDir = GetEntry(milo.dirMeta, "moves");
            
            Console.WriteLine($"Hammer/turbo transition clips: {clips?.entries.Count ?? 0}");
        }
        
        static DirectoryMeta.Entry? GetEntry(DirectoryMeta meta, string name)
            => meta.entries.FirstOrDefault(e => e.name == name);
    }
}
