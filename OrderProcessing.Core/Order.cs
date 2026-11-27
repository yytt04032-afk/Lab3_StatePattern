using System;
using System.Collections.Generic;

namespace OrderProcessing.Core
{
    public class Order
    {
        public string OrderId { get; }
        public IOrderState CurrentState { get; private set; }
        public List<string> History { get; } = new();

        public Order(string orderId)
        {
            if (string.IsNullOrWhiteSpace(orderId))
                throw new ArgumentException("Ідентифікатор замовлення не може бути порожнім.", nameof(orderId));

            OrderId = orderId;
            CurrentState = new PendingState();
            History.Add($"Замовлення {OrderId} створено. Поточний стан: {CurrentState.StateName}");
        }

        public void SetState(IOrderState newState)
        {
            CurrentState = newState ?? throw new ArgumentNullException(nameof(newState));
            History.Add($"Стан змінено на: {CurrentState.StateName}");
        }

        public string Ship() => CurrentState.Ship(this);
        public string Deliver() => CurrentState.Deliver(this);
        public string Cancel() => CurrentState.Cancel(this);
    }
}