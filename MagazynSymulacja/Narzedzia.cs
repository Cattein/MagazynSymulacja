using System;
using System.Collections.Generic;
using System.Text;
namespace MagazynSymulacja
{
    public static class Narzedzia
    {
        // jeden wspólny generator liczb losowych
        public static readonly Random Rng = new Random();
        // zwraca true dla (0.0 - 1.0)
        public static bool Szansa(double prawdopodobienstwo)
        {
            return Rng.NextDouble() < prawdopodobienstwo;
        }
        // Ctrl+K, Ctrl+D — wyrównanie kodu
        // Ctrl+H -> ^\s*\r?\n -> .* -> Replace All - usunąć zbędne puste wiersze
    }
}
