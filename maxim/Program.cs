// Вам необходимо реализовать механизм подбора водителя на заказ.

// Карта представляет собой прямоугольную сетку размером N*M, состоящую из квадратов размером 1*1, в каждом из которых может находится только один водитель.
// Координаты расположения водителя или заказа представлены в виде простых чисел X и Y, где 0 <= X < N, 0 <= Y < M. Каждый водитель имеет уникальный идентификатор, который указывается при добавлении или изменении его координат.

// В первой части вам необходимо реализовать три и более разных алгоритмов, которые будут искать пять ближайших к заказу водителей.
// Производительность алгоритмов нужно сравнить, используя библиотеку Benchmark.
// Скриншот(-ы) результатов сравнения нужно добавить в Readme.md файл в Git.

// Все разработанные алгоритмы вы должны покрыть тестами, используя NUnit.

using System;
using BenchmarkDotNet.Running;

namespace maxim {
	// Модель водителя
	public class Driver {
		// Приватные поля для инкапсуляции
		// доступ к ним осуществляется через публичные методы
		// защищает измену координат и id извне
		private int _id { get; }
		private int _x { get; }
		private int _y { get; }

		// Перегруженный конструктор
		public Driver(int id, int x, int y) {
			_id = id;
			_x = x;
			_y = y;
		}

		// Методы получения значений полей
		public int GetX() => _x;
		public int GetY() => _y;
		public int GetId() => _id;

		// Метод генерации водителей (для проверки алгоритмов)
		public static Driver[] GenerateRandom(int count) {
			Random rand = new Random();

			// Создание коллекции
			Driver[] drivers = new Driver[count];
			for (int i = 0; i < count; i++) {
				int id = rand.Next(1, 1001);
				int x = rand.Next(1, 1001);
				int y = rand.Next(1, 1001);

				// Console.WriteLine($"Новый водитель - {id}, координаты: {x}, {y}");
				drivers[i] = new Driver(id, x, y);
			}
			return drivers;
		}

		// Метод генерации водителей (для проверки алгоритмов)
		public static Driver[] GenerateRandom(int count, int maxX, int maxY) {
			Random rand = new Random();
			var drivers = new Driver[count];

			// Проверяем, что в одной клетке карты - один водитель
			var usedPositions = new HashSet<(int, int)>();

			int i = 0;
			while (i < count) {
				int x = rand.Next(0, maxX);
				int y = rand.Next(0, maxY);

				if (usedPositions.Add((x, y))) {
					// Создание коллекции
					// Console.WriteLine($"Новый водитель - {id}, координаты: {x}, {y}");
					drivers[i] = new Driver(i + 1, x, y);

					// Счётчик увеличивается только при успешном добавлении уникального водителя
					i++;
				}
			}

    	return drivers;
		}

	}

	// Модель заказа
	public class Order {
		// Приватные поля для инкапсуляции
		// доступ к ним осуществляется через публичные методы
		// защищает измену координат извне
		private int _x { get; }
		private int _y { get; }

		// Перегруженный конструктор
		public Order(int x, int y) {
			_x = x;
			_y = y;
		}

		// Методы получения значений полей
		public int GetX() => _x;
		public int GetY() => _y;
	}

	public class Program {
		// Метод получения дистанции м/у водителем и заказом
		static int Distance(Driver d, Order o) {
			int dx = d.GetX() - o.GetX();
			int dy = d.GetY() - o.GetY();

			// теорема Пифагора
			return dx * dx + dy * dy;
		}

		// Алгоритмы(методы) в виде списка с набором водителей и заказа

		// Сортировка
		public static List<Driver> algSort(List<Driver> drivers, Order order) {
			return drivers
				.OrderBy(d => Distance(d, order))
				.Take(5)
				.ToList();
		}
		// Сортирую всех водителей по расстоянию
		// Беру первых пять

		// Круговой поиск
		public static List<Driver> algCircle(List<Driver> drivers, Order order) {
			var res = new List<Driver>();
			var map = new Dictionary<(int, int), Driver>();

			// Создаю быстрый доступ к водителям по координатам
			foreach (var d in drivers) {
				map[(d.GetX(), d.GetY())] = d;
			}

			int ox = order.GetX();
			int oy = order.GetY();

			int radius = 0;

			while (res.Count < 5) {
				// Проходимся по окружности
				for (int dx = -radius; dx <= radius; dx++) {
					for (int dy = -radius; dy <= radius; dy++) {
						// Берём только границу кольца
						if (Math.Abs(dx) != radius && Math.Abs(dy) != radius)
							continue;

						int x = ox + dx;
						int y = oy + dy;

						if (map.TryGetValue((x, y), out var driver)) {
							res.Add(driver);

							if (res.Count == 5)
								return res;
						}
					}
				}

				radius++;
			}

			return res;
		}

		// Приоритет
		public static List<Driver> algQueue(List<Driver> drivers, Order order) {
			var queue = new PriorityQueue<Driver, int>();

			foreach (var d in drivers) {
				queue.Enqueue(d, Distance(d, order));
			}

			var res = new List<Driver>();

			for (int i = 0; i < 5 && queue.Count > 0; i++) {
				res.Add(queue.Dequeue());
			}

			return res;
		}

		static void Main()
		{
			BenchmarkRunner.Run<Benchmark>();
		}

	}
}