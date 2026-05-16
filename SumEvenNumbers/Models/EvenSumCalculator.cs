using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SumEvenNumbers.Models
{
    public class EvenSumCalculator
    {
        // Параллельное вычисление суммы чётных чисел от start до end
        public async Task<long> SumEvenNumbersAsync(long start, long end, CancellationToken cancellationToken)
        {
            return await Task.Run(() =>
            {
                long total = 0;
                // Используем параллельный цикл с разбивкой на части (пул потоков)
                Parallel.ForEach(Partitioner.Create(start, end + 1),
                    new ParallelOptions { CancellationToken = cancellationToken },
                    (range, state) =>
                    {
                        long localSum = 0;
                        for (long i = range.Item1; i < range.Item2; i++)
                        {
                            if (cancellationToken.IsCancellationRequested)
                            {
                                state.Stop();
                                return;
                            }

                            if (i % 2 == 0)
                                localSum += i;
                        }

                        Interlocked.Add(ref total, localSum);
                    });

                return total;
            }, cancellationToken);
        }
    }
}