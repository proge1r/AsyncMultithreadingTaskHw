using System.Collections.Generic;
using System.Threading.Tasks;

namespace Multithreading.Async.Operations.Services
{
    public class FibonacciCalculator
    {
        public async Task<List<long>> CalculateAsync(long limit)
        {
            return await Task.Run(() =>
            {
                List<long> numbers = new List<long>();
                long a = 0, b = 1;
                while (a <= limit)
                {
                    numbers.Add(a);
                    long temp = a;
                    a = b;
                    b = temp + b;
                }
                return numbers;
            });
        }
    }
}

