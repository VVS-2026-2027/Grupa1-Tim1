using BenchmarkDotNet.Running;

namespace BentoLab.Benchmarks
{
    public class Program
    {
        public static void Main(string[] args)
        {
            BenchmarkRunner.Run<NarudzbasCreateBenchmark>();
        }
    }
}