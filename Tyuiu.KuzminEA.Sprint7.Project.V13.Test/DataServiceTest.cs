using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.IO;
using Tyuiu.KuzminEA.Sprint7.Project.V13.Lib;

namespace Tyuiu.KuzminEA.Sprint7.Project.V13.Test
{
    [TestClass]
    public class DataServiceTest
    {
        private List<Country> CreateSampleList()
        {
            return new List<Country>
            {
                new Country
                {
                    Name = "Россия",
                    Capital = "Москва",
                    Continent = "Евразия",
                    Area = 17098246.5,
                    IsDeveloped = true,
                    Population = 146000000,
                    Nationality = "Русские",
                    Note = "Крупнейшая"
                },
                new Country
                {
                    Name = "Германия",
                    Capital = "Берлин",
                    Continent = "Евразия",
                    Area = 357022.0,
                    IsDeveloped = true,
                    Population = 84000000,
                    Nationality = "Немцы",
                    Note = "Европа"
                },
                new Country
                {
                    Name = "Бразилия",
                    Capital = "Бразилиа",
                    Continent = "Южная Америка",
                    Area = 8515767.0,
                    IsDeveloped = false,
                    Population = 214000000,
                    Nationality = "Бразильцы",
                    Note = "Кофе"
                }
            };
        }

        [TestMethod]
        public void LoadAndSaveCsvTest()
        {
            DataService ds = new DataService();
            List<Country> original = CreateSampleList();
            string tempPath = Path.GetTempFileName();

            try
            {
                ds.SaveToCsv(tempPath, original);
                List<Country> loaded = ds.LoadFromCsv(tempPath);

                Assert.AreEqual(3, loaded.Count);
                Assert.AreEqual("Россия", loaded[0].Name);
                Assert.AreEqual(17098246.5, loaded[0].Area, 0.001);
                Assert.AreEqual(true, loaded[0].IsDeveloped);
                Assert.AreEqual(false, loaded[2].IsDeveloped);
                Assert.AreEqual(214000000L, loaded[2].Population);
            }
            finally
            {
                if (File.Exists(tempPath))
                    File.Delete(tempPath);
            }
        }

        [TestMethod]
        public void SearchAndFilterTest()
        {
            DataService ds = new DataService();
            List<Country> list = CreateSampleList();

            List<Country> searched = ds.Search(list, "берлин");
            Assert.AreEqual(1, searched.Count);
            Assert.AreEqual("Германия", searched[0].Name);

            List<Country> eurDev = ds.Filter(list, "Евразия", "Да");
            Assert.AreEqual(2, eurDev.Count);

            List<Country> notDev = ds.Filter(list, "Все", "Нет");
            Assert.AreEqual(1, notDev.Count);
            Assert.AreEqual("Бразилия", notDev[0].Name);
        }

        [TestMethod]
        public void SortTest()
        {
            DataService ds = new DataService();
            List<Country> list = CreateSampleList();

            List<Country> byPopAsc = ds.SortByField(list, "Население", true);
            Assert.AreEqual("Германия", byPopAsc[0].Name);
            Assert.AreEqual("Бразилия", byPopAsc[2].Name);

            List<Country> byAreaDesc = ds.SortByField(list, "Площадь", false);
            Assert.AreEqual("Россия", byAreaDesc[0].Name);
            Assert.AreEqual("Германия", byAreaDesc[2].Name);
        }

        [TestMethod]
        public void StatisticsTest()
        {
            DataService ds = new DataService();
            List<Country> list = CreateSampleList();

            Assert.AreEqual(3, ds.GetCount(list));
            Assert.AreEqual(2, ds.GetDevelopedCount(list));
            Assert.AreEqual(444000000L, ds.GetTotalPopulation(list));
            Assert.AreEqual(148000000.0, ds.GetAveragePopulation(list), 0.01);
            Assert.AreEqual(84000000L, ds.GetMinPopulation(list));
            Assert.AreEqual(214000000L, ds.GetMaxPopulation(list));

            Assert.AreEqual(25971035.5, ds.GetTotalArea(list), 0.01);
            Assert.AreEqual(25971035.5 / 3.0, ds.GetAverageArea(list), 0.01);
            Assert.AreEqual(357022.0, ds.GetMinArea(list), 0.01);
            Assert.AreEqual(17098246.5, ds.GetMaxArea(list), 0.01);

            List<string> continents = ds.GetContinents(list);
            Assert.AreEqual(2, continents.Count);
            Assert.AreEqual("Евразия", continents[0]);

            Dictionary<string, long> byContinent = ds.GetPopulationByContinent(list);
            Assert.AreEqual(230000000L, byContinent["Евразия"]);
            Assert.AreEqual(214000000L, byContinent["Южная Америка"]);
        }
    }
}