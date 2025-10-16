using SymulatorUlaLGC.Models;
using SymulatorUlaLGC.Services;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SymulatorUlaLGC.Models
{
    public class Hive
    {
        public List<Bee> Bees { get; private set; } = new List<Bee>();
        public int HoneyStored { get; set; }
        public int NectarCollected { get; set; }
        public int YoungBees { get; set; }
        public int Day { get; set; } = 1;
        public bool IsUnderAttack { get; set; }
        public DateTime SimulationStartDate { get; set; }
        public int YoungBeesAge { get; set; } = 0;


        private static Random random = new Random();

        public Hive()
        {
            SimulationStartDate = new DateTime(2024, 1, 1, 6, 0, 0);
        }

        public void AddBee(Bee bee)
        {
            Bees.Add(bee);
        }

        public void RemoveBee(Bee bee)
        {
            Bees.Remove(bee);
        }

        public DateTime GetCurrentSimulationTime()
        {
            return SimulationStartDate.AddDays(Day - 1).AddHours(6 + random.Next(0, 16));
        }

        public void PassDay()
        {
            Console.WriteLine($"=== DZIEŃ {Day} ===");

            // 1. Praca pszczół
            foreach (var bee in Bees.Where(b => b.IsAlive).ToList())
            {
                bee.DoDailyWork(this);
            }

            // 2. Przetwarzanie nektaru
            ConvertNectarToHoney();

            // 3. Opieka nad młodymi
            CareForYoungBees();

            // 4. Starzenie się i śmierć
            AgeAndCullBees();

            // 5. Młode pszczoły dorastają
            AgeYoungBees();

            // 6. Losowe wydarzenia
            RandomEvents.Process(this);

            // 7. Warunki końca gry
            CheckEndConditions();

            // 8. Dzień do przodu
            Day++;

            Console.WriteLine("Naciśnij Enter aby kontynuować...");
            Console.ReadLine();
        }

        public void ConvertNectarToHoney()
        {
            HoneyStored += NectarCollected;
            NectarCollected = 0;

            JsonLogger.LogEvent(GetCurrentSimulationTime(), Day, "NECTAR",
                $"Zapasy: {HoneyStored} miodu, {NectarCollected} nektaru.");
        }

        public void CareForYoungBees()
        {
            var caretakers = Bees.OfType<ICaretaker>().Where(c => c.IsCaretaking).ToList();
            int totalCapacity = caretakers.Sum(c => c.CaretakingCapacity);

            if (YoungBees > totalCapacity)
            {
                int casualties = YoungBees - totalCapacity;
                YoungBees = totalCapacity;

                JsonLogger.LogEvent(GetCurrentSimulationTime(), Day, "EVENT",
                    $"Tragedia! {casualties} młodych pszczół zmarło z braku opieki!");
            }
        }

        public void AgeAndCullBees()
        {
            foreach (var bee in Bees)
            {
                bee.Age++;
                if ((bee is Queen && bee.Age > 365) ||
                    (bee is Worker && bee.Age > 42) ||
                    (bee is Drone && bee.Age > 56) ||
                    (bee is Guard && bee.Age > 35))
                {
                    bee.IsAlive = false;
                }
            }

            Bees.RemoveAll(b => !b.IsAlive);
        }

        private void AgeYoungBees()
        {
            if (YoungBees == 0) return;

            YoungBeesAge++;

            if (YoungBeesAge >= 7)
            {
                int existingWorkersCount = Bees.Count(b => b is Worker);

                for (int i = 0; i < YoungBees; i++)
                {
                    string workerName = $"W{(existingWorkersCount + i + 1):D3}";
                    AddBee(new Worker(workerName));
                }

                JsonLogger.LogEvent(GetCurrentSimulationTime(), Day, "EVENT",
                    $"{YoungBees} młodych pszczół dorosło i stało się robotnicami.");

                YoungBees = 0;
                YoungBeesAge = 0;
            }
        }



        public void CheckEndConditions()
        {
            if (!Bees.OfType<Queen>().Any())
            {
                Console.WriteLine("Koniec gry: Królowa nie żyje.");
                Environment.Exit(0);
            }

            if (HoneyStored <= 0)
            {
                Console.WriteLine("Koniec gry: Brak miodu.");
                Environment.Exit(0);
            }

            if (Bees.OfType<Worker>().Count() < 5)
            {
                Console.WriteLine("Koniec gry: Za mało robotnic.");
                Environment.Exit(0);
            }
        }

        public void DefendAgainstAttack(int attackStrength)
        {
            int totalDefense = Bees.OfType<Guard>().Sum(g => g.DefenseStrength);
            Console.WriteLine($"Atak o sile {attackStrength}. Siła obrony ula: {totalDefense}");

            if (totalDefense >= attackStrength)
            {
                Console.WriteLine("Atak został odparty!");
                JsonLogger.LogEvent(GetCurrentSimulationTime(), Day, "EVENT", $"Atak odparty przez strażniczki.");
                IsUnderAttack = false;
            }
            else
            {
                Console.WriteLine("Atak uszkodził ul!");
                int damage = attackStrength - totalDefense;

                // Utrata miodu
                HoneyStored = Math.Max(0, HoneyStored - damage);

                // Straty w pszczołach - usuwamy 20% robotnic (workers)
                var workers = Bees.OfType<Worker>().ToList();
                int workerCasualties = (int)(workers.Count * 0.2);

                var guards = Bees.OfType<Guard>().ToList();
                int guardCasualties = (int)(guards.Count * 1);

                for (int i = 0; i < workerCasualties && workers.Count > 0; i++)
                {
                    var bee = workers[i];
                    bee.IsAlive = false;
                    RemoveBee(bee);
                }

                for (int i = 0; i < guardCasualties && guards.Count > 0; i++)
                {
                    var bee = guards[i];
                    bee.IsAlive = false;
                    RemoveBee(bee);
                }

                IsUnderAttack = true;

                JsonLogger.LogEvent(GetCurrentSimulationTime(), Day, "EVENT",
                    $"Ul został zaatakowany! Utrata miodu: {damage}. Stracono {workerCasualties} robotnic i {guardCasualties} strażniczek.");
            }
        }

    }
}
