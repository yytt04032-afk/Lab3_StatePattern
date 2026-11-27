using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OrderProcessing.Core;

namespace OrderProcessing.Tests
{
    [TestClass]
    public class OrderStateTests
    {
        [TestMethod]
        public void NewOrder_ShouldStartInPendingState()
        {
            var order = new Order("ORD-1");
            Assert.IsInstanceOfType(order.CurrentState, typeof(PendingState));
            Assert.AreEqual("Очікує", order.CurrentState.StateName);
        }

        [TestMethod]
        public void NewOrder_EmptyId_ShouldThrowArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new Order("   "));
        }

        [TestMethod]
        public void PendingOrder_Ship_TransitionsToShipped()
        {
            var order = new Order("ORD-2");
            string result = order.Ship();

            Assert.IsInstanceOfType(order.CurrentState, typeof(ShippedState));
            StringAssert.Contains(result, "успішно відправлено");
        }

        [TestMethod]
        public void PendingOrder_Deliver_StaysPending()
        {
            var order = new Order("ORD-3");
            string result = order.Deliver();

            Assert.IsInstanceOfType(order.CurrentState, typeof(PendingState));
            StringAssert.Contains(result, "Помилка");
        }

        [TestMethod]
        public void PendingOrder_Cancel_TransitionsToCancelled()
        {
            var order = new Order("ORD-4");
            order.Cancel();

            Assert.IsInstanceOfType(order.CurrentState, typeof(CancelledState));
        }

        [TestMethod]
        public void ShippedOrder_Deliver_TransitionsToDelivered()
        {
            var order = new Order("ORD-5");
            order.Ship();
            order.Deliver();

            Assert.IsInstanceOfType(order.CurrentState, typeof(DeliveredState));
        }

        [TestMethod]
        public void ShippedOrder_Cancel_StaysShipped()
        {
            var order = new Order("ORD-6");
            order.Ship();
            string result = order.Cancel();

            Assert.IsInstanceOfType(order.CurrentState, typeof(ShippedState));
            StringAssert.Contains(result, "Помилка");
        }

        [TestMethod]
        public void DeliveredOrder_AllActions_RemainDelivered()
        {
            var order = new Order("ORD-7");
            order.Ship();
            order.Deliver();

            StringAssert.Contains(order.Ship(), "Помилка");
            StringAssert.Contains(order.Deliver(), "Помилка");
            StringAssert.Contains(order.Cancel(), "Помилка");
            Assert.IsInstanceOfType(order.CurrentState, typeof(DeliveredState));
        }

        [TestMethod]
        public void CancelledOrder_AllActions_RemainCancelled()
        {
            var order = new Order("ORD-8");
            order.Cancel();

            StringAssert.Contains(order.Ship(), "Помилка");
            StringAssert.Contains(order.Deliver(), "Помилка");
            StringAssert.Contains(order.Cancel(), "Помилка");
            Assert.IsInstanceOfType(order.CurrentState, typeof(CancelledState));
        }

        // Component test: повний життєвий цикл і запис історії
        [TestMethod]
        public void FullLifecycle_ComponentTest_RecordsHistoryCorrectly()
        {
            var order = new Order("ORD-99");
            order.Ship();
            order.Deliver();

            Assert.AreEqual(3, order.History.Count);
            StringAssert.Contains(order.History[0], "Очікує");
            StringAssert.Contains(order.History[1], "Відправлено");
            StringAssert.Contains(order.History[2], "Доставлено");
        }
    }
}