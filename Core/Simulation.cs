
using System;
using System.Collections.Generic;
using SolarSystemSimulator.Models;

namespace SolarSystemSimulator.Core
{
    public class Simulation
    {
        private Settings settings;
        private List<Planet> planets;

        public List<Planet> Planets
        {
            get { return planets; }
        }

        public double SimulationTime
        {
            get { return settings.SimulationTime; }
        }

        public Simulation(Settings settings, List<Planet> planets)
        {
            this.settings = settings;
            this.planets = planets;

        }

        public void Step()
        {
            settings.SimulationTime += settings.TimeStep;

            UpdatePositions();
        }

        public void UpdatePositions()
        {
            foreach (Planet planet in planets)
            {
                planet.Angle = CalculateAngle(
                    planet, settings.SimulationTime);
            }
        }

        public double CalculateAngle(Planet planet, double time)
        {
            double angularSpeed =
                2.0 * Math.PI / planet.OrbitalPeriodDays;

            double angle =
                planet.InitialAngle + angularSpeed * time;

            return angle;
        }
    }
}
