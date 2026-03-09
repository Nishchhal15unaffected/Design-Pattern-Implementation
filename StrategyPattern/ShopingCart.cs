using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StrategyPattern
{
	public class ShopingCart
	{
		private IPaymentStrategy paymentStrategy;

		public void SetPaymentStrategy(IPaymentStrategy strategy)
		{
			this.paymentStrategy = strategy;
		}

		public void Checkout(int amount)
		{
			paymentStrategy.pay(amount);
		}
	}
}
