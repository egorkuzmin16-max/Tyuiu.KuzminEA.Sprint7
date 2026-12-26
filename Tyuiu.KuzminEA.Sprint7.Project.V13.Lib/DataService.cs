using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Tyuiu.KuzminEA.Sprint7.Project.V13.Lib;

namespace Tyuiu.KuzminEA.Sprint7.Project.V13.Lib
{
    public class DataService
    {
        public List<Country> LoadFromCsv(string path)
        {
            List<Country> countries = new List<Country>();
            string[] lines = File.ReadAllLines(path, Encoding.UTF8);

            for (int i = 1; i < lines.Length; i++)
            {
                if (lines[i].Trim() == "")
                    continue;

                string[] parts = lines[i].Split(';');
                if (parts.Length < 8)
                    continue;

                Country c = new Country();
                c.Name = parts[0].Trim();
                c.Capital = parts[1].Trim();
                c.Continent = parts[2].Trim();
                c.Area = double.Parse(parts[3].Trim().Replace(" ", "").Replace(',', '.'), CultureInfo.InvariantCulture);
                c.IsDeveloped = parts[4].Trim().ToLower() == "да";
                c.Population = long.Parse(parts[5].Trim().Replace(" ", ""));
                c.Nationality = parts[6].Trim();
                c.Note = parts[7].Trim();

                countries.Add(c);
            }
            return countries;
        }
        public void SaveToCsv(string path, List<Country> countries)
        {
            List<string> lines = new List<string>();
            lines.Add("Страна;Столица;Часть света;Площадь (кв. км);Экон. развитая;Население (чел.);Национальность;Примечание");

            for (int i = 0; i < countries.Count; i++)
            {
                Country c = countries[i];

                string dev = "Нет";
                if (c.IsDeveloped)
                    dev = "Да";

                string area = c.Area.ToString(CultureInfo.InvariantCulture);
                string line = $"{c.Name};{c.Capital};{c.Continent};{area};{dev};{c.Population};{c.Nationality};{c.Note}";
                lines.Add(line);
            }

            File.WriteAllLines(path, lines, Encoding.UTF8);
        }

        public List<Country> Search(List<Country> countries, string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return new List<Country>(countries);

            string q = query.Trim().ToLower();
            List<Country> result = new List<Country>();

            for (int i = 0; i < countries.Count; i++)
            {
                Country c = countries[i];
                if (c.Name.ToLower().Contains(q) ||
                    c.Capital.ToLower().Contains(q) ||
                    c.Continent.ToLower().Contains(q) ||
                    c.Nationality.ToLower().Contains(q) ||
                    c.Note.ToLower().Contains(q))
                {
                    result.Add(c);
                }
            }

            return result;
        }
        public List<Country> Filter(List<Country> countries, string continent, string developedFilter)
        {
            List<Country> result = new List<Country>();

            for (int i = 0; i < countries.Count; i++)
            {
                Country c = countries[i];

                if (!string.IsNullOrEmpty(continent) && continent != "Все" &&
                    !string.Equals(c.Continent, continent, StringComparison.OrdinalIgnoreCase))
                    continue;

                if (developedFilter == "Да" && !c.IsDeveloped)
                    continue;

                if (developedFilter == "Нет" && c.IsDeveloped)
                    continue;

                result.Add(c);
            }

            return result;
        }
        public List<Country> SortByField(List<Country> countries, string field, bool ascending)
        {
            List<Country> result = new List<Country>(countries);

            result.Sort((a, b) =>
            {
                int cmp = 0;
                if (field == "Название")
                    cmp = string.Compare(a.Name, b.Name, StringComparison.CurrentCultureIgnoreCase);
                else if (field == "Столица")
                    cmp = string.Compare(a.Capital, b.Capital, StringComparison.CurrentCultureIgnoreCase);
                else if (field == "Часть света")
                    cmp = string.Compare(a.Continent, b.Continent, StringComparison.CurrentCultureIgnoreCase);
                else if (field == "Площадь")
                    cmp = a.Area.CompareTo(b.Area);
                else if (field == "Население")
                    cmp = a.Population.CompareTo(b.Population);

                return ascending ? cmp : -cmp;
            });

            return result;
        }

        public List<string> GetContinents(List<Country> countries)
        {
            List<string> continents = new List<string>();
            for (int i = 0; i < countries.Count; i++)
            {
                string cont = countries[i].Continent;
                if (!string.IsNullOrWhiteSpace(cont) && !continents.Contains(cont))
                    continents.Add(cont);
            }
            continents.Sort();
            return continents;
        }

        public int GetCount(List<Country> countries) => countries.Count;

        public int GetDevelopedCount(List<Country> countries)
        {
            int count = 0;
            for (int i = 0; i < countries.Count; i++)
                if (countries[i].IsDeveloped)
                    count++;
            return count;
        }

        public long GetTotalPopulation(List<Country> countries)
        {
            long sum = 0;
            for (int i = 0; i < countries.Count; i++)
                sum += countries[i].Population;
            return sum;
        }

        public double GetAveragePopulation(List<Country> countries)
        {
            if (countries.Count == 0) return 0;
            return (double)GetTotalPopulation(countries) / countries.Count;
        }

        public long GetMinPopulation(List<Country> countries)
        {
            if (countries.Count == 0) return 0;
            long min = countries[0].Population;
            for (int i = 1; i < countries.Count; i++)
                if (countries[i].Population < min)
                    min = countries[i].Population;
            return min;
        }

        public long GetMaxPopulation(List<Country> countries)
        {
            if (countries.Count == 0) return 0;
            long max = countries[0].Population;
            for (int i = 1; i < countries.Count; i++)
                if (countries[i].Population > max)
                    max = countries[i].Population;
            return max;
        }

        public double GetTotalArea(List<Country> countries)
        {
            double sum = 0;
            for (int i = 0; i < countries.Count; i++)
                sum += countries[i].Area;
            return sum;
        }

        public double GetAverageArea(List<Country> countries)
        {
            if (countries.Count == 0) return 0;
            return GetTotalArea(countries) / countries.Count;
        }

        public double GetMinArea(List<Country> countries)
        {
            if (countries.Count == 0) return 0;
            double min = countries[0].Area;
            for (int i = 1; i < countries.Count; i++)
                if (countries[i].Area < min)
                    min = countries[i].Area;
            return min;
        }

        public double GetMaxArea(List<Country> countries)
        {
            if (countries.Count == 0) return 0;
            double max = countries[0].Area;
            for (int i = 1; i < countries.Count; i++)
                if (countries[i].Area > max)
                    max = countries[i].Area;
            return max;
        }

        public Dictionary<string, long> GetPopulationByContinent(List<Country> countries)
        {
            Dictionary<string, long> dict = new Dictionary<string, long>();
            for (int i = 0; i < countries.Count; i++)
            {
                string key = string.IsNullOrWhiteSpace(countries[i].Continent) ? "Не указано" : countries[i].Continent;
                if (dict.ContainsKey(key))
                    dict[key] += countries[i].Population;
                else
                    dict[key] = countries[i].Population;
            }
            return dict;
        }
    }
}
  
