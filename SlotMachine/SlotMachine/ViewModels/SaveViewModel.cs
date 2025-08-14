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
    
    // ViewModel responsible for saving the current GameModel to a file.
    
    public class SaveViewModel : INotifyPropertyChanged
    {
        private const string SaveDirectory = "Models/Saves";
        private readonly Action closeWindowAction;
        private string saveFileName;

        public GameModel CurrentGame { get; set; }
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public ObservableCollection<string> SaveFiles { get; set; }

        public string SaveFileName
        {
            get => saveFileName;
            set
            {
                if (saveFileName != value)
                {
                    saveFileName = value;
                    OnPropertyChanged();
                }
            }
        }

        public SaveViewModel(GameModel GameModel, Action CloseWindowAction)
        {
            CurrentGame = GameModel;
            closeWindowAction = CloseWindowAction;

            // Pre-fill the filename textbox with a timestamp-based name
            SaveFileName = "Save_" + DateTime.Now.ToString("dd.MM.yyyy");

            SaveCommand = new RelayCommand(ExecuteSaveCommand);
            CancelCommand = new RelayCommand(ExecuteCancelCommand);

            SaveFiles = new ObservableCollection<string>();
            LoadSaveFiles();
        }

        /*
        Loads existing save files from the designated folder.
        */     
        private void LoadSaveFiles()
        {
            SaveFiles.Clear();
            if (Directory.Exists(SaveDirectory))
            {
                foreach (var file in Directory.GetFiles(SaveDirectory, "*.json"))
                {
                    SaveFiles.Add(Path.GetFileName(file));
                }
            }
        }

        
        // Serializes the current game data into a JSON file 

        private void ExecuteSaveCommand(object parameter)
        {
            try
            {
                string saveFolderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Models", "Saves");

                if (!Directory.Exists(saveFolderPath))
                    Directory.CreateDirectory(saveFolderPath);

                string fileName = SaveFileName + ".json";
                string filePath = Path.Combine(saveFolderPath, fileName);

                string jsonData = JsonSerializer.Serialize(CurrentGame, new JsonSerializerOptions
                {
                    WriteIndented = true
                });

                File.WriteAllText(filePath, jsonData);
                closeWindowAction();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error while saving: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExecuteCancelCommand(object parameter)
        {
            closeWindowAction();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }
    }
}
