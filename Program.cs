using System;
//чтобы писать код короче 

using System.Threading;
using System.Collections.Generic;
//используется чтобы иметь возможность ставить симуляцию на паузу каждый этап рендера чтобы не нагружать процессор очень и чтобы использовать лист для планет

using SolarSystemSimulator.Models;
using SolarSystemSimulator.Core;
using SolarSystemSimulator.Display;
//доступ к собственным классам и настройкам

namespace SolarSystemSimulator //более чистый код без путаницы с именами
{
    class Program //среда для работы кода
    {
        static void Main() //с метода мейн программа начинает работать
        {
            Console.CursorVisible = false;

            Settings settings = new Settings();
            //программа обращается к классу Settings и создаёт объект
            //тип переменной (имя класса), имя переменной (через неё вызываем переменную), new S.. - вызов конструктора, в скобках мог быть первый/второй/тд аргумент 

            List<Planet> planets = new List<Planet>
        {
            new Planet(0.387, 0.241, 0.0),
            new Planet(0.723, 0.615, 1.1),
            new Planet(1.000, 1.000, 2.2),
            new Planet(1.524, 1.881, 3.3),
            new Planet(5.203, 11.862, 4.4),
            new Planet(9.537, 29.457, 5.5),
            new Planet(19.191, 84.017, 0.7),
            new Planet(30.069, 164.800, 1.9)
        };


            Simulation simulation = new Simulation(settings, planets); //тоже что и Settings settings = new Settings(), только с аргументами в скобках. симуляция принимает два объекта (настройки и список планет). благодаря этому он может изменять время симуляции и рассчитывать положение каждой планеты.


            Renderer renderer = new Renderer(); //класс имя = новый объект

            bool running = true; //пока running равна true, симуляция продолжает работать


            while (running) //дальше бесконечный цикл который считывает с клавиатуры настройки
            //здесь НАЧИНАЕТСЯ условие если running == true
            {
                if (Console.KeyAvailable) //если в консоле есть не прочитанная клавиша
                {
                    ConsoleKey key = Console.ReadKey(true).Key; //проверка не нажал ли пользователь какую то клавишу

                    switch (key) //замена иф и елсе иф
                    {
                        case ConsoleKey.Spacebar:
                            settings.IsPaused = !settings.IsPaused;
                            break;

                        case ConsoleKey.OemPlus:
                        case ConsoleKey.Add:
                            settings.StepsPerFrame =
                                Math.Min(settings.StepsPerFrame * 2, 384);
                            break;

                        case ConsoleKey.OemMinus:
                        case ConsoleKey.Subtract:
                            settings.StepsPerFrame =
                                Math.Max(settings.StepsPerFrame / 2, 1);
                            break;

                        case ConsoleKey.Q:
                            running = false;
                            break;
                    }
                }

                if (!settings.IsPaused)
                {
                    int i = 0;
                    while (i < settings.StepsPerFrame)
                    {
                        simulation.Step();
                        i++;
                    }
                }
                //если симуляция не на паузе — прокрути её вперёд на StepsPerFrame шагов, вызывая Step() нужное число раз. то есть это буквально кор кода, который позволяет планетам двигаться

                renderer.Render(simulation, settings); //отображение симуляции, метод Рендер у объекта рендер. эта команда сама не рассчитывает движение планет. Расчёты выполняются раньше, при вызове simulation.Step()
                Thread.Sleep(settings.FrameDelay); //команда чтобы давать CPU выдохнуть
            }

            //здесь заканчивается условие если running == true и программа заканчивается
            Console.Clear();
            Console.CursorVisible = true;
        }
    }
}