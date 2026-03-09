using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StrategyPattern
{
	public class CardPayment : IPaymentStrategy
	{
		public void pay(int amount)
		{
			Console.WriteLine($"paid by card {amount}");
		}
	}
}
