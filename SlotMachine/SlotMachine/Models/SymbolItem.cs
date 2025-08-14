using System;
using System.ComponentModel;

namespace SlotMachine.Models
{
    /*
    Represents a single symbol in the slot machine reels.
    Implements INotifyPropertyChanged for real-time UI updates.
    */ 
    public class SymbolItem : INotifyPropertyChanged
    {
        private string symbolName;
        
        public string SymbolName
        {
            get => symbolName;
            set
            {
                if (symbolName != value)
                {
                    symbolName = value;
                    OnPropertyChanged(nameof(SymbolName));
                }
            }
        }
        
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        
        public SymbolItem(string name)
        {
            symbolName = name;
        }
    }
}
