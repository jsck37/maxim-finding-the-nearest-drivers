using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

namespace maxim {
	[MemoryDiagnoser]
	public class Benchmark {
		private List<Driver> drivers = null!;
		private Order order = null!;

		// Большой набор водителей для проверки производительности
		[Params(1000, 10000, 25000)]
		public int DriverCount;

		[GlobalSetup]
		public void Setup() {
			// Создаются случайные водители - имитация реальной нагрузки
			drivers = Driver.GenerateRandom(DriverCount, 1000, 1000).ToList();
			order = new Order(500, 500);
		}

		// Проверка алгоритмов
		[Benchmark]
		public void SortAlgorithm() {
			Program.algSort(drivers, order);
		}

		[Benchmark]
		public void ManualAlgorithm() {
			Program.algCircle(drivers, order);
		}

		[Benchmark]
		public void QueueAlgorithm() {
			Program.algQueue(drivers, order);
		}
	}
}
