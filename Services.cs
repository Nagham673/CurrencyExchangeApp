using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web.Script.Serialization;

namespace CurrencyExchangeApp
{
    public class DailyRates
    {
        public DateTime Date { get; private set; }
        public IReadOnlyDictionary<string, decimal> Rates { get; private set; }
        public DailyRates(DateTime date, Dictionary<string, decimal> rates) { Date = date; Rates = rates; }
    }

    // شكل ملف JSON
    class RatesFile
    {
        public string date { get; set; }
        public string @base { get; set; }
        public Dictionary<string, decimal> rates { get; set; }
    }

    public interface IRateArchive
    {
        void LoadFolder(string folder);
        void Import(string path);
        IList<DailyRates> Days { get; }
        IList<string> Errors { get; }
        DailyRates Latest { get; }
    }

    public class RateArchive : IRateArchive
    {
        private readonly SortedList<DateTime, DailyRates> days = new SortedList<DateTime, DailyRates>();
        private readonly List<string> errors = new List<string>();
        public IList<string> Errors { get { return errors.AsReadOnly(); } }

        public IList<DailyRates> Days { get { return days.Values; } }
        public DailyRates Latest { get { return days.Count == 0 ? null : days.Values[days.Count - 1]; } }

        public void LoadFolder(string folder)
        {
            if (!Directory.Exists(folder)) return;
            foreach (string file in Directory.GetFiles(folder, "*.json"))
            {
                try { Import(file); }
                catch (Exception ex) { errors.Add(Path.GetFileName(file) + ": " + ex.Message); }
            }
        }

        public void Import(string path)
        {
            var data = new JavaScriptSerializer().Deserialize<RatesFile>(File.ReadAllText(path));
            DateTime date;
            if (data == null || !DateTime.TryParseExact(data.date, "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
                throw new InvalidDataException("التاريخ غير صحيح");
            if (data.@base != "USD" || data.rates == null || !data.rates.ContainsKey("USD") || data.rates["USD"] != 1m)
                throw new InvalidDataException("يجب أن يكون الدولار هو الأساس وسعره 1");
            if (data.rates.Values.Any(r => r <= 0))
                throw new InvalidDataException("يوجد سعر غير موجب");
            days[date] = new DailyRates(date, data.rates);
        }
    }

    public static class Converter
    {
        public static decimal Convert(decimal amount, decimal rateFrom, decimal rateTo)
        {
            return amount * (rateTo / rateFrom);
        }
    }
}
