
namespace SolarSystemSimulator.Models
{
    public class Settings
    {
        public double SimulationTime { get; set; } = 0.0; //текущее время симуляции

        public int StepsPerFrame { get; set; } = 24; //количество расчётных шагов симуляции за один кадр. сколько расчётов выполняется за один кадр

        public bool IsPaused { get; set; } = true; //бул на паузе ли

        public double TimeStep { get; set; } = 0.1; //на сколько увеличивается время симуляции за один расчётный шаг. сколько модельного времени проходит за один расчё

        public int FrameDelay { get; } = 16;
    } //на сколько процессор отдыхает
}
