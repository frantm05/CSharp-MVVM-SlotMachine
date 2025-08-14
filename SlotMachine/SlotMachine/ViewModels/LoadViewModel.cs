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

namespace SlotMachine.ViewModels
{
    /*
    ViewModel that allows the user to select and load a previously saved game file.
    */
    public class LoadViewModel : INotifyPropertyChanged
    {
        private const string SaveDirectory = "Models/Saves";
        private readonly Action closeWindowAction;
        private readonly Action<GameModel> onGameLoadedCallback;

        private string selectedSaveFile;
        public string SelectedSaveFile
        {
            get => selectedSaveFile;
            set
            {
                selectedSaveFile = value;
                OnPropertyChanged();
            }
        }

        public GameModel CurrentGame { get; set; }
        public ICommand LoadCommand { get; }
        public ICommand CancelCommand { get; }
        public ObservableCollection<string> SaveFiles { get; set; }

        public LoadViewModel(GameModel currentGame,
                             Action CloseWindowAction,
                             Action<GameModel> OnGameLoadedCallback)
        {
            CurrentGame = currentGame;
            closeWindowAction = CloseWindowAction;
            onGameLoadedCallback = OnGameLoadedCallback;

            LoadCommand = new RelayCommand(ExecuteLoadCommand);
            CancelCommand = new RelayCommand(ExecuteCancelCommand);

            SaveFiles = new ObservableCollection<string>();
            LoadSaveFiles();
        }

        // Scans the specified directory for any JSON files representing saves.
        private void LoadSaveFiles()
        {
            SaveFiles.Clear();
            if (Directory.Exists(SaveDirectory))
            {
                foreach (var file in Directory.GetFiles(SaveDirectory, "*.json"))
                {
                    SaveFiles.Add(System.IO.Path.GetFileName(file));
                }
            }
        }

        /*
        Attempts to load the selected save file and notifies the callback
        so the main ViewModel can apply the loaded data.
        */
        private void ExecuteLoadCommand(object parameter)
        {
            if (!string.IsNullOrEmpty(SelectedSaveFile))
            {
                try
                {
                    var filePath = System.IO.Path.Combine(SaveDirectory, SelectedSaveFile);
                    var jsonString = File.ReadAllText(filePath);
                    var loadedGame = JsonSerializer.Deserialize<GameModel>(jsonString);

                    onGameLoadedCallback?.Invoke(loadedGame);
                    closeWindowAction?.Invoke();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading game: {ex.Message}");
                }
            }
            else
            {
                MessageBox.Show("Please select a file from the list.");
            }
        }

        private void ExecuteCancelCommand(object parameter)
        {
            closeWindowAction();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
