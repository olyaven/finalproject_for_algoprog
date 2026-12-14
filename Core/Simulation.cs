
using System;
using System.Collections.Generic;
using SolarSystemSimulator.Models;

namespace SolarSystemSimulator.Core
{
    public class Simulation
    {
        private Settings settings; //settings хранит настройки, например текущее время симуляции и временной шаг
        private List<Planet> planets; //planets хранит все планеты, положение которых необходимо рассчитыват

        public List<Planet> Planets
        {
            get { return planets; } //даем публичное свойство, потому что поле планет у нас приватное
        }

        public double SimulationTime
        {
            get { return settings.SimulationTime; } //точно так же с симуляцией
        }

        public Simulation(Settings settings, List<Planet> planets) //вызов конструктора
        {
            this.settings = settings;
            this.planets = planets; //передаем два объекта (настройки и список планет), сохраняет переданный объекты в класс

        }

        public void Step()
        {
            settings.SimulationTime += settings.TimeStep;

            UpdatePositions(); //вызов метода
        }

        public void UpdatePositions() //пересчитываем положение планет
        {
            foreach (Planet planet in planets)
            {
                planet.Angle = CalculateAngle(
                    planet, settings.SimulationTime);
            }
        }

        public double CalculateAngle(Planet planet, double time) //пересчитываем углы планет
        {
            double angularSpeed =
                2.0 * Math.PI / planet.OrbitalPeriodDays;

            double angle =
                planet.InitialAngle + angularSpeed * time;

            return angle;
        }
    }
}
