using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StrategyPattern
{
	public class UPIPayment : IPaymentStrategy
	{
		public void pay(int amount)
		{
			Console.WriteLine($"Paid by UPI {amount}");
		}
	}
}
