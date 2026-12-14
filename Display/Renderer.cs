
using System;
using SolarSystemSimulator.Core;
using SolarSystemSimulator.Models;

namespace SolarSystemSimulator.Display
{
    public class Renderer
    {
        const int FieldWidth = 120;
        const int FieldHeight = 70; //настройка размера поля

        const int CenterX = FieldWidth / 2;
        const int CenterY = FieldHeight / 2; //центр поля для определения солнца

        const double OrbitScale = 7.0; //коэффицент сколько символов экрана приходится на одну единицу логарифма радиуса, то есть коэффициент масштабирования

        char[,] field; //фиелд хранит двумерный массив. пока что переменная пустая, массив не создан

        char[] planetSymbols =
        {
            'M', 'V', 'E', 'm', 'J', 'S', 'U', 'N'
        };

        public Renderer() //конструктор метода рендера
        {
            field = new char[FieldHeight, FieldWidth]; //создаёт двумерное поле, на котором программа будет рисовать Солнечную систему
        }

        public void Render(Simulation simulation, Settings settings)
        {

            for (int y = 0; y < FieldHeight; y++)
            {
                for (int x = 0; x < FieldWidth; x++)
                {
                    field[y, x] = ' ';
                }
            } //это простой двойной цикл, который просто проходит каждый пиксель и стирает предыдущий кадр, чтобы планеты не оставляли следы.


            field[CenterY, CenterX] = 'O'; //солнце в центре


            for (int i = 0; i < simulation.Planets.Count; i++) //цикл сердца рендера
            {
                Planet planet = simulation.Planets[i];

                double radius =
                    Math.Log(1 + planet.OrbitRadius) * OrbitScale; //переводим реальный радиус орбиты в экранный масштаб

                int x = CenterX +
                    (int)Math.Round(radius * Math.Cos(planet.Angle));

                int y = CenterY +
                    (int)Math.Round(radius * Math.Sin(planet.Angle));

                //проверка границ
                if (x >= 0 && x < FieldWidth &&
                    y >= 0 && y < FieldHeight)
                {
                    field[y, x] = planetSymbols[i];
                }
            }


            Console.SetCursorPosition(0, 0);


            Console.WriteLine("SOLAR SYSTEM SIMULATOR");
            Console.WriteLine(
                $"Time: {simulation.SimulationTime:F1} days");

            if (settings.IsPaused)
            {
                Console.WriteLine("Status: PAUSED");
            }
            else
            {
                Console.WriteLine("Status: RUNNING");
            }


            for (int y = 0; y < FieldHeight; y++)
            {
                for (int x = 0; x < FieldWidth; x++)
                {
                    Console.Write(field[y, x]);
                }

                Console.WriteLine();
            }

            Console.WriteLine();
            Console.WriteLine("O - SUN");
            Console.WriteLine("M - Mercury   V - Venus   E - Earth   m - Mars  J - Jupiter   S - Saturn   U - Uranus   N - Neptune");
            Console.WriteLine();
            Console.WriteLine("[Space] Pause/Start  [+/-] Speed  [Q] Exit");
        }
    }
}
