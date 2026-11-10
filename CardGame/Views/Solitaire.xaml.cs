using CardGame.Resources;
using CardGame.Windows;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Hashing;
using System.Net.Http.Headers;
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
using static System.Net.Mime.MediaTypeNames;

namespace CardGame.Views
{
    /// <summary>
    /// Interaction logic for Solitaire.xaml
    /// </summary>
    public partial class Solitaire : UserControl, CardGame.IResettable, CardGame.IContinuable
    {
        public readonly List<Card> StockCardData = new();
        public readonly List<Card> WasteCardData = new();
        public readonly List<Card>[] TableauPilesData = new List<Card>[7];
        private readonly List<Canvas> TableauCardList;

        private MediaPlayer? sfx;
        private bool sfxReady = false;

        private DateTime _gameStart;
        private int Score = 0;
        private int MoveCount = 0;

        public Solitaire(bool empty = false, bool silent = false)
        {
            InitializeComponent();
            for (int i = 0; i < 7; i++) { TableauPilesData[i] = new List<Card>(); }
            TableauCardList = new List<Canvas>
            {
                TableauCards0, TableauCards1, TableauCards2, TableauCards3, TableauCards4, TableauCards5, TableauCards6
            };
            if (!silent) { InitializeAudio(); }
            if (!empty)
            {
                _ = InitializePiles();  // await without async
            }
        }

        private async Task InitializePiles()
        {
            List<Card> Deck = new List<Card>(52);
            for(int suit = 0; suit < 4; suit++)
            {
                for (int rank = 1; rank <= 13; rank++)
                {
                    Deck.Add(new Card(rank, (CardSuit)suit, true));
                }
            }
            // shuffle
            Deck = Deck.Shuffle().ToList();
            // deal to tableau
            for (int i = 0; i < 7; i++)
            {
                for (int j = 0; j <= i; j++)
                {
                    var card = Deck.Last();
                    Deck.Remove(card);
                    if (j == i) { card.IsFaceDown = false; }
                    AddCardToTableau(i, card);
                    PlayCardSFX();
                    await Task.Delay(100);
                }
            }
            // add remaining cards to stock
            foreach (var card in Deck)
            {
                card.IsFaceDown = true;
                StockCardData.Add(card);
            }
            _gameStart = DateTime.UtcNow;
        }
        
        private void InitializeAudio()
        {
            if (sfx == null)
            {
                sfxReady = false;   // reset ready
                try
                {
                    sfx = new MediaPlayer();
                    sfx.Volume = Properties.Settings.Default.VolumeSFX;
                    sfx.MediaOpened += (s, e) => { sfxReady = true; };
                    sfx.MediaFailed += (s, e) =>
                    {
                        System.Console.Error.WriteLine($"Failed to load audio: {e.ErrorException?.Message}");
                        sfx = null;
                    };

                    // Use file:// URI with application base directory
                    string audioPath = System.IO.Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory,
                        "Assets", "SFX", "SFX_card_place.wav");

                    if (!System.IO.File.Exists(audioPath))
                    {
                        System.Console.Error.WriteLine($"Audio file not found at: {audioPath}");
                        sfx = null;
                        return;
                    }

                    sfx.Open(new Uri(audioPath, UriKind.Absolute));
                }
                catch (Exception ex)
                {
                    System.Console.Error.WriteLine($"Failed to initialize sound: {ex.Message}");
                    sfx = null;
                }
            }
        }

        private void DrawCardFromStock(object sender, MouseButtonEventArgs e)
        {
            // if everything is empty, do nothing
            if (StockCardData.Count + WasteCardData.Count == 0) return;

            // if not empty, draw top card
            if (StockCardData.Count > 0)
            {
                var card = StockCardData[^1];
                StockCardData.RemoveAt(StockCardData.Count - 1);
                card.IsFaceDown = false;
                WasteCardData.Add(card);
                PlayCardSFX();
                // if empty after drawing, draw text instead of card
                StockPile.Child = StockCardData.Count > 0 ? new Card { DataContext = StockCardData.Last() } : new TextBlock
                {
                    Text = "🂠",
                    FontSize = 40,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    Foreground = Brushes.White
                };
            }
            // if empty, reset stock from waste
            else
            {
                StockCardData.AddRange(WasteCardData);
                StockCardData.Reverse();
                WasteCardData.Clear();
                // flip all cards face down
                foreach (var card in StockCardData)
                {
                    card.IsFaceDown = true;
                }
                // render card to represent stock pile
                StockPile.Child = new Card { DataContext = StockCardData.Last() };
            }

            // Update UI
            UpdateWastePile();
        }
        
        private void UpdateWastePile()
        {
            WasteCards.Children.Clear();
            if (WasteCardData.Count > 0)
            {
                WasteCards.Children.Add(WasteCardData[^1]);
            }
        }

        private void AddCardToTableau(int pileIndex, Card cardModel)
        {
            // offset by 20px
            int cardIndex = TableauPilesData[pileIndex].Count;
            Canvas.SetTop(cardModel, cardIndex * 20);
            Canvas.SetZIndex(cardModel, cardIndex + 1);

            Canvas pileContainer = (Canvas)FindName($"TableauCards{pileIndex}");
            pileContainer?.Children.Add(cardModel);

            TableauPilesData[pileIndex].Add(cardModel);
            PlayCardSFX();
        }
        public void HandleCardDrop(List<Card> dragStack, Canvas targetPile)
        {
            if (dragStack.Count == 0) return;

            Card bottomCardModel = dragStack[0];
            int sourcePile = FindSourcePile(bottomCardModel);
            // default to "it don't go anywhere"
            int targetPileIndex = -1;
            // check tableu
            for (int i = 0; i < 7; i++)
            {
                if (targetPile == (Canvas)FindName($"TableauCards{i}"))
                {
                    targetPileIndex = i;
                    break;
                }
            }
            // check waste
            if (targetPile == (Canvas)FindName("WasteCards"))
            {
                targetPileIndex = 7;
            }
            // check foundation
            for (int i = 0; i < 4; i++)
            {
                if (targetPile == (Canvas)FindName($"FoundationCards{i}"))
                {
                    targetPileIndex = 8 + i;
                    break;
                }
            }

            // invalid drop target
            if (targetPileIndex == -1) { SnapBackToSource(dragStack, sourcePile); return; }
            // validate move
            else if (!IsValidMove(dragStack, sourcePile, targetPileIndex))
            {
                SnapBackToSource(dragStack, sourcePile);
                return;
            }

            // move the thing
            MoveCardStack(dragStack, sourcePile, targetPileIndex);
            MoveCount++;
            PlayCardSFX();
            // rerender
            if (targetPileIndex < 7)
            {
                foreach (Card card in TableauPilesData[targetPileIndex])
                { 
                    card.UpdateVisuals();
                    Canvas.SetTop(card, TableauPilesData[targetPileIndex].IndexOf(card) * 20);
                    Canvas.SetZIndex(card, TableauPilesData[targetPileIndex].IndexOf(card) + 1);
                }
            }
            if (sourcePile < 7)
            {
                foreach (Card card in TableauPilesData[sourcePile])
                {
                    card.UpdateVisuals();
                    Canvas.SetTop(card, TableauPilesData[sourcePile].IndexOf(card) * 20);
                    Canvas.SetZIndex(card, 1);
                }
            }
            // check foundations
            int filledFoundations = 0;
            for (int i = 0; i < 4; i++)
            {
                Canvas? FoundationPile = (Canvas)FindName($"FoundationCards{i}");
                if (FoundationPile != null)
                {
                    if (FoundationPile.Children.Count == 13) { filledFoundations++; }
                }
            }
            if (filledFoundations == 4)
            {
                Victory();  // handle victory
            }
        }

        private bool IsValidMove(List<Card> dragStack, int sourcePile, int targetPile)
        {
            Card bottomCard = dragStack[0];
            if (bottomCard == null) return false;

            // Can't move face-down cards
            if (bottomCard.IsFaceDown) return false;

            // Empty tableau can only accept Kings
            if (targetPile < 7)
            {
                if (TableauPilesData[targetPile].Count == 0)
                {
                    return bottomCard.Value == 13; // King only
                }

                // Check top card of target pile
                Card targetTopCard = TableauPilesData[targetPile][^1];
                return IsValidTableauMove(bottomCard, targetTopCard);
            }

            // Foundation piles (single cards only, same suit, ascending)
            if (targetPile > 7)
            {
                if (dragStack.Count != 1) return false;
                Canvas? FoundationPile = null;
                switch(dragStack[0].Suit)
                {
                    case CardSuit.HEARTS: FoundationPile = (Canvas)FindName("FoundationCards0"); break;
                    case CardSuit.DIAMONDS: FoundationPile = (Canvas)FindName("FoundationCards1"); break;
                    case CardSuit.CLUBS: FoundationPile = (Canvas)FindName("FoundationCards2"); break;
                    case CardSuit.SPADES: FoundationPile = (Canvas)FindName("FoundationCards3"); break;
                }
                if (FoundationPile != null)
                {
                    if (FoundationPile.Children.Count + 1 == dragStack[0].Value) { return true; }
                }
            }

            return false;
        }

        private bool IsValidTableauMove(Card movingCard, Card targetCard)
        {
            // Alternating colors, descending rank
            bool oppositeColors = movingCard.Color() != targetCard.Color();
            bool descendingRank = movingCard.Value == targetCard.Value - 1;
            return oppositeColors && descendingRank;
        }

        private void MoveCardStack(List<Card> dragStack, int sourcePile, int targetPile)
        {

            // Remove from source
            if (sourcePile < 7)
            {
                foreach (var card in dragStack)
                {
                    TableauPilesData[sourcePile].Remove(card);
                    TableauCardList[sourcePile].Children.Remove(card);
                }
            }
            else if (sourcePile == 7)
            {
                if (dragStack.Count > 1) { throw new InvalidOperationException("Can't move multiple cards from waste pile"); }
                WasteCardData.Remove(dragStack[0]);
                WasteCards.Children.Remove(dragStack[0]);
            }

            // Add to target
            if (targetPile < 7)
            {
                foreach (var card in dragStack)
                {
                    TableauPilesData[targetPile].Add(card);
                    TableauCardList[targetPile].Children.Add(card);
                }
            }
            else if (targetPile > 7)
            {
                Canvas? FoundationPile = null;
                switch (dragStack[0].Suit)
                {
                    case CardSuit.HEARTS: FoundationPile = (Canvas)FindName("FoundationCards0"); break;
                    case CardSuit.DIAMONDS: FoundationPile = (Canvas)FindName("FoundationCards1"); break;
                    case CardSuit.CLUBS: FoundationPile = (Canvas)FindName("FoundationCards2"); break;
                    case CardSuit.SPADES: FoundationPile = (Canvas)FindName("FoundationCards3"); break;
                }
                if (FoundationPile != null)
                {
                    FoundationPile.Children.Add(dragStack[0]);
                    dragStack[0].UpdateVisuals();
                    Canvas.SetTop(dragStack[0], 0); // position at top of foundation
                    Canvas.SetZIndex(dragStack[0], FoundationPile.Children.Count); // ensure card is on top
                }
            }

            // Flip new top card of source pile
            if (sourcePile < 7) { TableauPilesData[sourcePile].LastOrDefault()?.IsFaceDown = false; }
        }

        private void SnapBackToSource(List<Card> dragStack, int sourcePile)
        {
            if (sourcePile < 7)
            {
                foreach (Card card in TableauPilesData[sourcePile])
                {
                    // move to correct spot in pile
                    int cardIndex = TableauPilesData[sourcePile].IndexOf(card);
                    // position 0 on X and index*20px Y
                    Canvas.SetLeft(card, 0);
                    Canvas.SetTop(card, cardIndex * 20);
                    
                    card.UpdateVisuals();
                }
                return;
            }
            if (sourcePile == 7)
            {
                Card card = WasteCardData[^1];
                // position is (0,0), no offset
                Canvas.SetLeft(card, 0);
                Canvas.SetTop(card, 0);
                    
                card.UpdateVisuals();
                return;
            }    
        }
        public int FindSourcePile(Card cardModel)
        {
            if (WasteCardData.Contains(cardModel)) return 7;

            for (int i = 0; i < 7; i++)
                if (TableauPilesData[i].Contains(cardModel))
                    return i;

            return -1;
        }

        private void Victory()
        {
            // show victory messagebox
            var result = MessageBox.Show("Congratulations, you win!\nRestart game?", "Victory!", MessageBoxButton.RetryCancel);
            // record victory
            TimeSpan duration = DateTime.UtcNow - _gameStart;
            GameHistory.LogGame(new GameLogEntry("Solitaire", duration, MoveCount, Score));
            // delete autosave
            var savePath = ((MainWindow)System.Windows.Application.Current.MainWindow).Folders["saves"] + "autosave.sav";
            if (File.Exists(savePath))
            {
                File.Delete(savePath);
            }
            // add score saving later
            switch (result)
            {
                case MessageBoxResult.Retry:
                    (System.Windows.Application.Current.MainWindow as MainWindow)?.NavView("Solitaire");
                    break;
                case MessageBoxResult.Cancel:
                    (System.Windows.Application.Current.MainWindow as MainWindow)?.NavView("Menu");
                    break;
            }
        }
        private void Clear()
        {
            // clear virtual piles
            StockCardData.Clear();
            WasteCardData.Clear();
            for (int i = 0; i < 7; i++)
            {
                TableauPilesData[i].Clear();
                // clear UI piles
                TableauCardList[i].Children.Clear();
            }
            WasteCards.Children.Clear();
            // set the empty stock pile visual
            StockPile.Child = new TextBlock
            {
                Text = "🂠",
                FontSize = 40,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Foreground = Brushes.White
            };
            // deal with the foundations
            for (int i = 0; i < 4; i++)
            {
                Canvas? FoundationPile = (Canvas)FindName($"FoundationCards{i}");
                if (FoundationPile != null)
                {
                    FoundationPile.Children.Clear();
                }
            }
        }
        public UserControl Reset()
        {
            return new Solitaire();
        }
        public async Task SaveGameAsync(string filePath)
        {
            using var ms = new MemoryStream();
            using var bw = new BinaryWriter(ms, Encoding.UTF8, leaveOpen: true);

            // wizard handshake (null end not optional)
            bw.Write(Encoding.ASCII.GetBytes("SAVE_SOLITAIRE_KLONDIKE\0"));
    
            // the unimplemented stuff
            bw.Write(Score);
            bw.Write(MoveCount);
            bw.Write(DateTime.UtcNow.Ticks);
    
            // COUNT DRACULA CATNIP
            bw.Write(StockCardData.Count);
            bw.Write(WasteCardData.Count);
            foreach (var pile in TableauPilesData) bw.Write(pile.Count);

            // choke on foundation because it has no dataside
            for(int i = 0; i < 4; i++)
            {
                var foundation = (Canvas)FindName($"FoundationCards{i}");
                bw.Write((byte)foundation.Children.Count);
            }
    
            // meat of the data
            WritePile(bw, StockCardData);
            WritePile(bw, WasteCardData);
            foreach (var pile in TableauPilesData) WritePile(bw, pile);
    
            // candy of the data, a.k.a. scientist handshake, a.k.a. checksum
            byte[] data = ms.ToArray();
            byte[] crc = Crc32.Hash(data);
            bw.Write(crc);
    
            // don't forget to write the thing
            await File.WriteAllBytesAsync(filePath, ms.ToArray());
        }
        
        public async Task LoadGameAsync(string filePath)
        {
            try // bane of my existence, but we need to catch
            {
                if (!File.Exists(filePath))
                    throw new FileNotFoundException("Save file not found", filePath);
                
                var allBytes = await File.ReadAllBytesAsync(filePath);
                if (allBytes.Length < 23 + 4)
                    throw new InvalidDataException("Save file is corrupted or too small");

                using var br = new BinaryReader(new MemoryStream(allBytes), Encoding.UTF8, leaveOpen: false);

                // wizard vibe check
                var magic = Encoding.ASCII.GetString(br.ReadBytes(24));
                if (magic != "SAVE_SOLITAIRE_KLONDIKE\0")
                    throw new InvalidDataException($"Wrong save variant: expected Klondike, got '{magic}'");

                // core state
                // (literally all of this is unimplemented rn but aight)
                Score = br.ReadInt32();
                MoveCount = br.ReadInt32();
                _gameStart = DateTime.UtcNow - TimeSpan.FromTicks(br.ReadInt64());

                // counts (and dukes, and viscounts, and)
                var stockCount = br.ReadInt32();
                var wasteCount = br.ReadInt32();
                var tableauCounts = Enumerable.Range(0, 7).Select(_ => br.ReadInt32()).ToArray();
                var foundationCounts = Enumerable.Range(0, 4).Select(_ => br.ReadByte()).ToArray();

                // the actual cards
                var stockCards = ReadPile(br, stockCount);
                var wasteCards = ReadPile(br, wasteCount);
                var tableauPiles = tableauCounts.Select(c => ReadPile(br, c)).ToArray();

                // validate checksum
                int crcOffset = (int)br.BaseStream.Position;
                uint storedCrc = (uint)br.ReadInt32();
                uint computedCrc = Crc32.HashToUInt32(allBytes.AsSpan(0, crcOffset));
                if (storedCrc != computedCrc)
                    throw new InvalidDataException("Save file checksum mismatch - file may be corrupted");

                Clear(); // clear everything out...
                // ...and set game state
                StockCardData.AddRange(stockCards);
                WasteCardData.AddRange(wasteCards);
                for (int i = 0; i < 7; i++) { TableauPilesData[i].Clear(); TableauPilesData[i].AddRange(tableauPiles[i]); }
                RebuildFoundations(foundationCounts);   // tf did i do to choke on the foundations i will never know (this will be a fix branch)

                // sync UI
                UpdateUI();
            }
            catch (FileNotFoundException) { throw; }    // if no file, throw to caller
            catch (InvalidDataException) { throw; }     // if wrong format, throw to caller
            catch (IOException ex)                      // if IO died, throw to caller, but with extra info
            {
                throw new InvalidOperationException($"Failed to load game from '{filePath}': {ex.Message}", ex);
            }
        }
        
        private static void WritePile(BinaryWriter bw, IEnumerable<Card> pile)
        {
            var cards = pile.Where(c => c != null).ToList();
            foreach (var card in cards)
                bw.Write(card.ToByte());
        }

        private static List<Card> ReadPile(BinaryReader br, int count)
        {
            var list = new List<Card>(count);
            for (int i = 0; i < count; i++)
            {
                byte b = br.ReadByte();
                list.Add(new Card(b));
            }
            return list;
        }
        private void RebuildFoundations(byte[] foundationCounts)
        {
            for (int i = 0; i < 4; i++)
            {
                Canvas? foundationPile = (Canvas)FindName($"FoundationCards{i}");
                if (foundationPile != null)
                {
                    foundationPile.Children.Clear();
                    
                    // Rebuild visual cards based on saved count
                    for (int j = 0; j < foundationCounts[i]; j++)
                    {
                        foundationPile.Children.Add(new Card(j + 1, (CardSuit)i, false));
                    }
                }
            }
        }

        private void UpdateUI()
        {
            // Rebuild stock pile visual
            StockPile.Child = StockCardData.Count > 0 
                ? new Card { DataContext = StockCardData.Last() }
                : new TextBlock
                {
                    Text = "🂠",
                    FontSize = 40,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    Foreground = Brushes.White
                };

            // Rebuild waste pile visual
            UpdateWastePile();

            // Rebuild tableau piles
            for (int i = 0; i < 7; i++)
            {
                TableauCardList[i].Children.Clear();
                foreach (var card in TableauPilesData[i])
                {
                    TableauCardList[i].Children.Add(card);
                    Canvas.SetTop(card, TableauPilesData[i].IndexOf(card) * 20);
                    card.UpdateVisuals();
                }
            }

            // add the scores when scores are added (asynchronously) (NOW WITH [Extra Lubricant] YOU [ Little Sponge ]!!!)
            // ScoreDisplay.Text = Score.ToString();
            // MoveCountDisplay.Text = MoveCount.ToString();
        }
        
        private void PlayCardSFX()
        {
            try
            {
                if (sfx != null && sfxReady)
                {
                    sfx.Stop();
                    sfx.Position = TimeSpan.Zero;
                    sfx.Play();
                }
            }
            catch (Exception ex)
            {
                System.Console.Error.WriteLine($"Error playing sound: {ex.Message}");
            }
        }
    }
}