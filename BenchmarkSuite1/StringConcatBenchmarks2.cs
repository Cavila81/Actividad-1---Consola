using BenchmarkDotNet.Attributes;
using System.Text;
using Microsoft.VSDiagnostics;

namespace helloworld.Benchmarks
{
    [CPUUsageDiagnoser]
    public class StringConcatBenchmarks
    {
        private string nombre;
        private string carrera;
        [GlobalSetup]
        public void Setup()
        {
            nombre = "Carlos Avila";
            carrera = "Ingenieria";
        }

        [Benchmark(Baseline = true)]
        public string PlusConcat()
        {
            return "Gracias " + nombre + " por formar parte de UMI/Universidad Coppel, " + "Bienvenido a la carrera " + carrera;
        }

        [Benchmark]
        public string Interpolation()
        {
            return $"Gracias {nombre} por formar parte de UMI/Universidad Coppel, Bienvenido a la carrera {carrera}";
        }

        [Benchmark]
        public string StringBuilderConcat()
        {
            var sb = new StringBuilder();
            sb.Append("Gracias ").Append(nombre).Append(" por formar parte de UMI/Universidad Coppel, ").Append("Bienvenido a la carrera ").Append(carrera);
            return sb.ToString();
        }
    }
}