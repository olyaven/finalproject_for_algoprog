
namespace SolarSystemSimulator.Models

{
    public class Planet
    {
        public double OrbitRadius { get; set; } //радиус орбиты планет. нужен для определения того, насколько далеко от солнца будет отображаться планета

        public double OrbitalPeriodDays { get; set; } //продолжительность одного полного оборота планеты вокруг Солнца в днях

        public double InitialAngle { get; set; } //начальный угол положения планеты на орбите 
        public double Angle { get; set; } //текущий угол положения

        public Planet( //конструктор
            double orbitRadius,
            double orbitalPeriodYears,
            double initialAngle)
        {
            OrbitRadius = orbitRadius;
            OrbitalPeriodDays = orbitalPeriodYears * 365.25;
            InitialAngle = initialAngle;

            Angle = initialAngle;
        }
    }
}
