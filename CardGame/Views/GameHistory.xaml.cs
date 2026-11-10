using CardGame.Windows;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CardGame.Views
{
    /// <summary>
    /// Interaction logic for GameHistory.xaml
    /// </summary>
    public partial class GameHistory : UserControl, IResettable
    {
        private static ObservableCollection<GameLogEntry> gameLog { get; } = new();
        private static string logPath = MainWindow.Window().Folders["gamehistory"] + "gamehistory.log";
        public GameHistory()
        {
            InitializeComponent();
            // reset gameLog
            gameLog.Clear();
            // load from memory
            var loaded = Load(logPath);
            loaded.Reverse();   // scores are saved oldest -> newest, display newest at the top, so load backwards
            foreach (var entry in loaded)
            {
                gameLog.Add(entry);
            }
            items.ItemsSource = gameLog;
            // show empty if empty
            if (gameLog.Count == 0) { EmptyNotify.Visibility = Visibility.Visible; }
            else { EmptyNotify.Visibility = Visibility.Hidden; }
            KeyDown += KeyHandler;
        }
        public static void LogGame(GameLogEntry logEntry)
        {
            // add to current log
            gameLog.Add(logEntry);
            // save to file
            Save(logPath, gameLog.ToList());
        }

        public static void Save(string path, IEnumerable<GameLogEntry> entries)
        {
            using var fs = new FileStream(path, FileMode.Create, FileAccess.Write);
            using var bw = new BinaryWriter(fs);

            // magic
            bw.Write(Encoding.ASCII.GetBytes("CARDGAME_LOG\0"));

            // entry count
            var list = entries.ToList();
            bw.Write(list.Count);

            // entry list
            foreach (var e in list)
            {
                var bytes = Encoding.UTF8.GetBytes(e.Variant);
                bw.Write((ushort)bytes.Length);
                bw.Write(bytes);
                bw.Write(e.Duration.Ticks);
                bw.Write(e.Moves);
                bw.Write(e.Score);
            }
        }

        public static List<GameLogEntry> Load(string path)
        {
            if (!File.Exists(path)) return new();

            using var fs = new FileStream(path, FileMode.Open, FileAccess.Read);
            using var br = new BinaryReader(fs);
            
            // check magic
            if (MainWindow.ReadMagicString(br) != "CARDGAME_LOG")
                throw new InvalidDataException("Not a valid Solitaire history file");

            // entry count
            var count = br.ReadInt32();
            var entries = new List<GameLogEntry>(count);

            // read entries
            for (int i = 0; i < count; i++)
            {
                var len = br.ReadUInt16();
                var variant = Encoding.UTF8.GetString(br.ReadBytes(len));
                var duration = TimeSpan.FromTicks(br.ReadInt64());
                var moves = br.ReadInt32();
                var score = br.ReadInt32();

                entries.Add(new GameLogEntry(variant, duration, moves, score));
            }
            return entries;
        }
        private static void KeyHandler(object sender, KeyEventArgs e)
        {
            // reset score
            if(Keyboard.IsKeyDown(Key.R) && ( Keyboard.IsKeyDown(Key.LeftShift) || Keyboard.IsKeyDown(Key.RightShift) ))
            {
                Save(logPath, new List<GameLogEntry>());
                gameLog.Clear();
                foreach (var entry in Load(logPath))
                {
                    gameLog.Add(entry);
                }
            }
        }
        public UserControl Reset()
        {
            return new GameHistory();
        }
    }
}

namespace CardGame
{
    public record GameLogEntry(string Variant, TimeSpan Duration, int Moves, int Score);
}