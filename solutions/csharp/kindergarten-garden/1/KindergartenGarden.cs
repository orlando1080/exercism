    using System;
    using System.Collections.Generic;

    public enum Plant
    {
        Violets,
        Radishes,
        Clover,
        Grass
    }

    public class KindergartenGarden
    {
        private readonly List<List<Plant>> _plants = [];
        public KindergartenGarden(string diagram)
        {
            string[] diagramsRows = diagram.Split('\n');
            foreach (string row in diagramsRows)
            {
                List<Plant> plantRows = [];
                foreach (char plant in row)
                {
                    switch (plant)
                    {
                        case 'V':
                            plantRows.Add(Plant.Violets);
                            break;
                        case 'R':
                            plantRows.Add(Plant.Radishes);
                            break;
                        case 'C':
                            plantRows.Add(Plant.Clover);
                            break;
                        case 'G':
                            plantRows.Add(Plant.Grass);
                            break;
                    }
                }
                _plants.Add(plantRows);
            }
        }

        public IEnumerable<Plant> Plants(string student)
        {
            List<Plant> studentPlants = [];

            int studentPlantIndex = student switch
            {
                "Alice" => 0,
                "Bob" => 2,
                "Charlie" => 4,
                "David" => 6,
                "Eve" => 8,
                "Fred" => 10,
                "Ginny" => 12,
                "Harriet" => 14,
                "Ileana" => 16,
                "Joseph" => 18,
                "Kincaid" => 20,
                "Larry" => 22
            };

            studentPlants.Add(_plants[0][studentPlantIndex]);
            studentPlants.Add(_plants[0][studentPlantIndex + 1]);
            studentPlants.Add(_plants[1][studentPlantIndex]);
            studentPlants.Add(_plants[1][studentPlantIndex + 1]);

            return studentPlants;
        }
    }