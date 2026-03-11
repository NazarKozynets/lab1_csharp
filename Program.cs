using System;
using System.Threading;

namespace Lab1Threads
{
    internal class WorkerState
    {
        public int ThreadNumber { get; set; }
        public double Step { get; set; }
        public volatile bool StopRequested;

        public double Sum { get; set; }
        public long Count { get; set; }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.Write("Введіть кількість потоків: ");
            int threadCount = int.Parse(Console.ReadLine()!);

            Console.Write("Введіть крок послідовності: ");
            double step = double.Parse(Console.ReadLine()!);

            Console.Write("Введіть базовий інтервал завершення (мс): ");
            int baseDelay = int.Parse(Console.ReadLine()!);

            WorkerState[] states = new WorkerState[threadCount];
            Thread[] workers = new Thread[threadCount];

            for (int i = 0; i < threadCount; i++)
            {
                states[i] = new WorkerState
                {
                    ThreadNumber = i + 1,
                    Step = step,
                    StopRequested = false,
                    Sum = 0,
                    Count = 0
                };

                workers[i] = new Thread(WorkerWork);
                workers[i].Start(states[i]);
            }

            Thread controller = new Thread(() => ControllerWork(states, baseDelay));
            controller.Start();

            for (int i = 0; i < threadCount; i++)
            {
                workers[i].Join();
            }

            controller.Join();

            Console.WriteLine();
            Console.WriteLine("Усі потоки завершили роботу.");
        }

        static void WorkerWork(object? obj)
        {
            if (obj is not WorkerState state)
                return;

            double current = 0;

            while (!state.StopRequested)
            {
                state.Sum += current;
                state.Count++;
                current += state.Step;
                
                Thread.Sleep(1);
            }

            Console.WriteLine(
                $"Потік #{state.ThreadNumber}: сума = {state.Sum}, кількість елементів = {state.Count}");
        }

        static void ControllerWork(WorkerState[] states, int baseDelay)
        {
            for (int i = 0; i < states.Length; i++)
            {
                Thread.Sleep(baseDelay);
                states[i].StopRequested = true;

                Console.WriteLine($"Керуючий потік: дозволено завершення потоку #{states[i].ThreadNumber}");
            }
        }
    }
}