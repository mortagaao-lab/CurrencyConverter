using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;

namespace CurrencyConverter
{
    // أسعار يوم واحد
    public class RateSheet
    {
        private readonly Dictionary<string, decimal> rates;

        public DateTime Date { get; private set; }
        public IEnumerable<KeyValuePair<string, decimal>> Rates { get { return rates; } }
        public int Count { get { return rates.Count; } }

        public RateSheet(DateTime date, Dictionary<string, decimal> rates)
        {
            Date = date;
            this.rates = rates;
        }

        public bool TryGetRate(string code, out decimal rate)
        {
            return rates.TryGetValue(code, out rate);
        }
    }

    public interface IRateReader
    {
        RateSheet Read(string path);
    }

    public class JsonRateReader : IRateReader
    {
        private class RateFile
        {
            public string date { get; set; }
            public string @base { get; set; }
            public Dictionary<string, decimal> rates { get; set; }
        }

        public RateSheet Read(string path)
        {
            string json = File.ReadAllText(path, Encoding.UTF8);
            RateFile file = new JavaScriptSerializer().Deserialize<RateFile>(json);

            DateTime date;
            if (file == null || !DateTime.TryParseExact(file.date, "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
                throw new InvalidDataException("التاريخ غير صحيح");

            decimal usd;
            if (file.@base != "USD" || file.rates == null ||
                !file.rates.TryGetValue("USD", out usd) || usd != 1m)
                throw new InvalidDataException("يجب أن يكون الدولار هو المرجع وسعره 1");

            foreach (decimal rate in file.rates.Values)
                if (rate <= 0)
                    throw new InvalidDataException("يوجد سعر غير موجب");

            return new RateSheet(date, file.rates);
        }
    }

    // أرشيف مرتب حسب التاريخ
    public class RateArchive
    {
        private readonly SortedList<DateTime, RateSheet> sheets =
            new SortedList<DateTime, RateSheet>();
        private readonly IRateReader reader = new JsonRateReader();

        public IList<RateSheet> Sheets { get { return sheets.Values; } }

        public List<string> LoadFiles(IEnumerable<string> paths)
        {
            var errors = new List<string>();
            foreach (string path in paths)
            {
                try
                {
                    RateSheet sheet = reader.Read(path);
                    sheets[sheet.Date] = sheet;
                }
                catch (Exception ex)
                {
                    errors.Add(Path.GetFileName(path) + ": " + ex.Message);
                }
            }
            return errors;
        }
    }
}