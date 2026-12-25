using System;
using System.Collections.Generic;

namespace CurrencyConverter
{
    public class ConversionService
    {
        // الناتج = المبلغ × (سعر الهدف ÷ سعر المصدر)
        public decimal Convert(decimal amount, decimal fromRate, decimal toRate)
        {
            return amount * toRate / fromRate;
        }
    }

    // المفضلة في الذاكرة فقط
    public class FavoritesStore
    {
        private readonly List<Tuple<string, string>> pairs = new List<Tuple<string, string>>();

        public IList<Tuple<string, string>> Pairs { get { return pairs.AsReadOnly(); } }

        public bool Add(string from, string to)
        {
            Tuple<string, string> pair = Tuple.Create(from, to);
            if (pairs.Contains(pair)) return false;
            pairs.Add(pair);
            return true;
        }

        public void RemoveAt(int index)
        {
            pairs.RemoveAt(index);
        }
    }
}