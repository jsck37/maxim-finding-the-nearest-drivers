using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace maxim.Tests {
	public class AlgorithmTests {
		private List<Driver> drivers = null!;
		private Order order = null!;

		[SetUp]
		public void Setup() {
			drivers = new List<Driver> {
				new Driver(1, 0, 0),
				new Driver(2, 1, 1),
				new Driver(3, 5, 5),
				new Driver(4, 2, 2),
				new Driver(5, 3, 3),
				new Driver(6, 10, 10)
			};


			order = new Order(0, 0);
		}

		[Test]
		public void Sort() {
			var result = Program.algSort(drivers, order);
			Assert.That(result.Count, Is.EqualTo(5));
		}

		[Test]
		public void Circle() {
			var result = Program.algCircle(drivers, order);
			Assert.That(result.Count, Is.EqualTo(5));
		}

		[Test]
		public void Queue() {
			var result = Program.algQueue(drivers, order);
			Assert.That(result.Count, Is.EqualTo(5));
		}

		[Test]
		public void ClosestDriver_IsCorrect() {
			var result = Program.algSort(drivers, order);
			Assert.That(result.First().GetId(), Is.EqualTo(1));
		}

		[Test]
		public void AllAlgorithms_ReturnSameIds() {
			var a = Program.algSort(drivers, order).Select(d => d.GetId()).ToList();
			var b = Program.algCircle(drivers, order).Select(d => d.GetId()).ToList();
			var c = Program.algQueue(drivers, order).Select(d => d.GetId()).ToList();

			Assert.That(a, Is.EquivalentTo(b));
			Assert.That(a, Is.EquivalentTo(c));
		}
	}
}