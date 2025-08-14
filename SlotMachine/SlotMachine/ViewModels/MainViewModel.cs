using SlotMachine.Models;
using SlotMachine.Commands;
using System;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Win32;
using SlotMachine.Services;
using SlotMachine.View;

namespace SlotMachine.ViewModels
{
    /*
    The main logic controlling the slot machine game.
    Manages game data, spinning reels, betting, saving, and loading.
    */
    public class MainViewModel : INotifyPropertyChanged
    {
        // Commands to open custom Save/Load windows
        public ICommand OpenSaveWindowCommand { get; }
        public ICommand OpenLoadWindowCommand { get; }

        // The core data model containing game state
        private GameModel gameModel { get; set; }

        // Random generator 
        private Random random = new Random();

        // Default path for saving files
        private string saveDirectory;

        // Used to ensure UI updates on the main thread
        private readonly IDispatcherService dispatcherService;

        // Indicates whether reels are spinning
        private bool isSpinning;

        // Events to notify when spin starts or ends
        public event EventHandler SpinStarted;
        public event EventHandler<decimal> SpinEnded;

        public bool IsSpinning
        {
            get => isSpinning;
            set
            {
                isSpinning = value;
                OnPropertyChanged();
                CommandManager.InvalidateRequerySuggested();
            }
        }

        // Each reel is backed by a SymbolItem that stores the current symbol
        public SymbolItem Reel1Symbols { get; set; }
        public SymbolItem Reel2Symbols { get; set; }
        public SymbolItem Reel3Symbols { get; set; }

        public MainViewModel() : this(new DispatcherService())
        {
        }

        public MainViewModel(IDispatcherService DispatcherService = null)
        {
            OpenSaveWindowCommand = new RelayCommand(OpenSaveWindow);
            OpenLoadWindowCommand = new RelayCommand(OpenLoadWindow);

            dispatcherService = DispatcherService ?? new DispatcherService();
            gameModel = new GameModel();

            Reel1Symbols = new SymbolItem("A");
            Reel2Symbols = new SymbolItem("A");
            Reel3Symbols = new SymbolItem("A");

            SpinResult = new ObservableCollection<string>();

            OnPropertyChanged(nameof(Balance));
            OnPropertyChanged(nameof(CurrentBet));

            BetCommand = new RelayCommand(BetExecute, CanBetExecute);
            NewGameCommand = new RelayCommand(NewGameExecute, CanNewGameExecute);
        }




        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        /*
        The player's current balance.
        Updates the UI whenever it changes.
        */ 
        public decimal Balance
        {
            get => gameModel.Balance;
            set
            {
                if (gameModel.Balance != value)
                {
                    gameModel.Balance = value;
                    OnPropertyChanged();
                }
            }
        }

        // The amount the player is currently betting per spin (linked to GameModel).
        public decimal CurrentBet
        {
            get => gameModel.CurrentBet;
            set
            {
                if (gameModel.CurrentBet != value)
                {
                    gameModel.CurrentBet = value;
                    OnPropertyChanged();
                }
            }
        }

        // Holds the outcome of the spin, primarily for debugging or further processing.
        public ObservableCollection<string> SpinResult { get; set; }

        // A direct reference to the payout table stored in GameModel.
        public Dictionary<string, decimal> PayoutTable => gameModel.PayoutTable;

        // Commands for starting a spin and resetting the game
        public ICommand BetCommand { get; set; }
        public ICommand NewGameCommand { get; set; }

        // Possible bet amounts for the ComboBox in the UI.
        public List<decimal> BetOptions { get; } = new List<decimal> { 10, 20, 50, 100, 1000, 10000 };

        public event EventHandler SpinResultUpdated;

        // Deducts the bet from balance, triggers spinning, and updates the UI.
        private async void BetExecute(object parameter)
        {
            IsSpinning = true;
            SpinStarted?.Invoke(this, EventArgs.Empty);

            decimal betAmount = CurrentBet;
            
            Balance -= betAmount;
            SpinResult.Clear();
            SpinResultUpdated?.Invoke(this, EventArgs.Empty);

            await StartSpinAsync();
            
            IsSpinning = false;
        }

        // Allows the "Spin" button to be pressed only if not spinning and balance is sufficient.
        private bool CanBetExecute(object parameter) => !IsSpinning && Balance >= CurrentBet;

        // Initializes a new GameModel, resetting the state to default.
        private void NewGameExecute(object parameter)
        {
            gameModel = new GameModel();
            OnPropertyChanged(nameof(Balance));
            OnPropertyChanged(nameof(CurrentBet));
            Reel1Symbols.SymbolName = "A";
            Reel2Symbols.SymbolName = "A";
            Reel3Symbols.SymbolName = "A";
            SpinResult.Clear();
        }

        private bool CanNewGameExecute(object parameter) => true;

        // Manages the reel-spinning process using asynchronous tasks.
        // After all reels stop, it evaluates the final result.
        private async Task StartSpinAsync()
        {
            // Set initial symbols to show something before spinning
            Reel1Symbols.SymbolName = "A";
            Reel2Symbols.SymbolName = "A";
            Reel3Symbols.SymbolName = "A";

            // Timers indicating how long each reel will spin
            double stop1 = 1.0;
            double stop2 = 2.0;
            double stop3 = 3.0;

            // Spin reels in parallel
            var task1 = SpinReel(Reel1Symbols, stop1);
            var task2 = SpinReel(Reel2Symbols, stop2);
            var task3 = SpinReel(Reel3Symbols, stop3);

            await Task.WhenAll(task1, task2, task3);
            CheckWin();
        }

        /// <summary>
        /// Continuously updates a reel's symbol at short intervals.
        /// Once the stop time passes, assigns a final symbol and breaks.
        /// </summary>
        private async Task SpinReel(SymbolItem reel, double stopTimeSeconds)
        {
            var start = DateTime.Now;

            while (true)
            {
                double elapsed = (DateTime.Now - start).TotalSeconds;
                if (elapsed >= stopTimeSeconds)
                {
                    await dispatcherService.InvokeAsync(() =>
                        reel.SymbolName = GetWeightedSymbol()
                    );
                    break;
                }
                else
                {
                    await dispatcherService.InvokeAsync(() =>
                        reel.SymbolName = GetWeightedSymbol()
                    );
                    await Task.Delay(10);
                }
            }
        }

        // Checks the final combination of symbols 
        private void CheckWin()
        {
            decimal winnings = 0;
            string finalCombo = Reel1Symbols.SymbolName
                              + Reel2Symbols.SymbolName
                              + Reel3Symbols.SymbolName;

            if (gameModel.PayoutTable.ContainsKey(finalCombo))
            {
                winnings = gameModel.PayoutTable[finalCombo] * CurrentBet;
                Balance += winnings;
            }

            SpinEnded?.Invoke(this, winnings);
        }


        // Picks the next symbol based on its relative weight.
        private string GetWeightedSymbol()
        {
            double roll = random.NextDouble() * 100;
            double cumulative = 0;
            foreach (var kvp in gameModel.SymbolWeights)
            {
                cumulative += kvp.Value;
                if (roll < cumulative) return kvp.Key;
            }
            return "A";
        }

        // Opens a custom "Save" window that uses SaveViewModel.
        private void OpenSaveWindow(object parameter)
        {
            Save saveWindow = new Save(gameModel);
            saveWindow.ShowDialog();
        }

        // Opens a custom "Load" window that uses LoadViewModel and applies loaded data via a callback.
        private void OpenLoadWindow(object parameter)
        {
            var loadWindow = new Load(gameModel, (loadedGame) =>
            {
                UpdateFromGameModel(loadedGame);
            });
            loadWindow.ShowDialog();
        }

        // Updates the current GameModel with data from a loaded GameModel.
        public void UpdateFromGameModel(GameModel loadedGame)
        {
            Balance = loadedGame.Balance;
            CurrentBet = loadedGame.CurrentBet;
        }
    }
}
