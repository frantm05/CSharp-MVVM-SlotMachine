using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SlotMachine.Models
{
    /*
    Represents the main data of the slot machine game,
    including balance, current bet, spin results, and payout logic.
    */
    public class GameModel
    {

        // The player's current money balance.
        public decimal Balance { get; set; }

        // The amount the player is currently betting per spin.
        public decimal CurrentBet { get; set; }

        // res the result of the most recent spin.
        public List<string> SpinResult { get; set; }

        // A dictionary of winning combinations and their
        public Dictionary<string, decimal> PayoutTable { get; set; }

        /*
        Weighted distribution of each symbol,
        used to calculate probability of drawing a given symbol.
        */
        public Dictionary<string, double> SymbolWeights { get; } = new Dictionary<string, double>
        {
            {"D", 50},
            {"C", 30},
            {"B", 15},
            {"A", 5}
        };

        public GameModel()
        {
            Balance = 1000;
            CurrentBet = 10;
            SpinResult = new List<string>();
            PayoutTable = new Dictionary<string, decimal>
            {
                {"AAA", 1000},
                {"BBB", 500},
                {"CCC", 100},
                {"DDD", 10}
            };
        }
    }


}
