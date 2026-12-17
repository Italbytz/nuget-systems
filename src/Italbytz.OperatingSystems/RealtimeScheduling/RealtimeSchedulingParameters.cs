using System;
using Italbytz.OperatingSystems.Abstractions;

namespace Italbytz.OperatingSystems
{
    public class RealtimeSchedulingParameters : IRealtimeSchedulingParameters
    {
        public (int,int)[] Requests { get; set; }

        public RealtimeSchedulingParameters()
        {
            var rnd = Random.Shared;
            var rmsSolver = new RMSSolver();
            var edfSolver = new EDFSolver();

            (int, int)[]? bestFallback = null;

            for (var attempt = 0; attempt < 2000; attempt++)
            {
                var configuration = new (int, int)[]
                {
                    (rnd.Next(1, 5), rnd.Next(5, 15)),
                    (rnd.Next(1, 5), rnd.Next(5, 15)),
                    (rnd.Next(1, 5), rnd.Next(5, 15))
                };

                double utilization = 0;
                foreach (var (c, t) in configuration)
                {
                    utilization += (double)c / t;
                }

                if (utilization < 0.75 || utilization > 1.0)
                {
                    continue;
                }

                var candidate = new RealtimeSchedulingParameters(configuration);
                var rms = rmsSolver.Solve(candidate).Processes;
                var edf = edfSolver.Solve(candidate).Processes;

                if (AreEqual(rms, edf))
                {
                    continue;
                }

                if (!DeadlinesMet(configuration, edf))
                {
                    continue;
                }

                if (!DeadlinesMet(configuration, rms))
                {
                    Requests = configuration;
                    return;
                }

                bestFallback ??= configuration;
            }

            Requests = bestFallback ?? new[] { (1, 5), (2, 7), (3, 9) };
        }

        private static bool AreEqual(int[] a, int[] b)
        {
            if (a.Length != b.Length) return false;
            for (var i = 0; i < a.Length; i++)
            {
                if (a[i] != b[i]) return false;
            }
            return true;
        }

        private static bool DeadlinesMet((int C, int T)[] tasks, int[] schedule)
        {
            for (var id = 0; id < tasks.Length; id++)
            {
                var (c, t) = tasks[id];
                if (t <= 0 || c <= 0) continue;
                var periodStart = 0;
                while (periodStart + t <= schedule.Length)
                {
                    var count = 0;
                    for (var slot = periodStart; slot < periodStart + t; slot++)
                    {
                        if (schedule[slot] == id) count++;
                    }
                    if (count < c) return false;
                    periodStart += t;
                }
            }
            return true;
        }

        public RealtimeSchedulingParameters((int, int)[] requests)
        {
            Requests = requests;
        }

    }
}
