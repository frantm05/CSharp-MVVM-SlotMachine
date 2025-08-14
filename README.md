# Slot Machine in C# 🎰

A simple slot machine project created in C# to demonstrate the principles of the **MVVM (Model-View-ViewModel)** architecture. The application simulates a classic three-reel slot machine with fruit symbols, a paytable, and the ability to save and load game progress.

---

## ✨ Features

* **Three Spinning Reels:** Classic gameplay with three reels and a set of fruit symbols (cherries, lemons, watermelons, etc.).
* **Betting and Credit System:** Ability to set the bet amount and track the current credit.
* **Paytable:** A clear table displaying winning combinations and their payout multipliers.
* **Save and Load Game:** The current game state can be saved at any time. The game can be loaded to continue playing.
* **Clean Architecture:** Emphasis on separating logic from the user interface using the MVVM pattern.

---

## 🏗️ MVVM Architecture

The project is structured according to the **Model-View-ViewModel** pattern to ensure the code is clean, testable, and easily scalable.

* ### **Model**
    * Contains the pure data and business logic of the game.
    * Responsible for game rules, symbol generation, win calculations, and managing the game state (credit).
    * It is completely independent of the user interface.

* ### **View**
    * Defines the user interface (UI) using XAML technology (WPF).
    * Contains only visual elements (buttons, images, text fields) and is "dumb" – it contains no application logic.
    * Its elements are data-bound to the ViewModel's properties.

* ### **ViewModel**
    * Acts as a bridge between the Model and the View.
    * Exposes data from the Model to the View through public properties.
    * It handles the display logic and user interactions.
---

## 🛠️ Technologies Used

* **Language:** C#
* **Framework:** .NET (e.g., .NET 8)
* **User Interface:** WPF 
