namespace OrderProcessing.Core
{
    public class PendingState : IOrderState
    {
        public string StateName => "Очікує";

        public string Ship(Order order)
        {
            order.SetState(new ShippedState());
            return $"Замовлення {order.OrderId} успішно відправлено.";
        }

        public string Deliver(Order order)
        {
            return $"Помилка: неможливо доставити замовлення {order.OrderId}, оскільки воно ще не відправлене.";
        }

        public string Cancel(Order order)
        {
            order.SetState(new CancelledState());
            return $"Замовлення {order.OrderId} скасовано.";
        }
    }

    public class ShippedState : IOrderState
    {
        public string StateName => "Відправлено";

        public string Ship(Order order)
        {
            return $"Помилка: замовлення {order.OrderId} вже відправлено.";
        }

        public string Deliver(Order order)
        {
            order.SetState(new DeliveredState());
            return $"Замовлення {order.OrderId} успішно доставлено клієнту.";
        }

        public string Cancel(Order order)
        {
            return $"Помилка: неможливо скасувати замовлення {order.OrderId}, оскільки воно вже в дорозі.";
        }
    }

    public class DeliveredState : IOrderState
    {
        public string StateName => "Доставлено";

        public string Ship(Order order) =>
            $"Помилка: замовлення {order.OrderId} вже доставлено.";

        public string Deliver(Order order) =>
            $"Помилка: замовлення {order.OrderId} вже має статус 'Доставлено'.";

        public string Cancel(Order order) =>
            $"Помилка: неможливо скасувати доставлене замовлення {order.OrderId}.";
    }

    public class CancelledState : IOrderState
    {
        public string StateName => "Скасовано";

        public string Ship(Order order) =>
            $"Помилка: неможливо відправити скасоване замовлення {order.OrderId}.";

        public string Deliver(Order order) =>
            $"Помилка: неможливо доставити скасоване замовлення {order.OrderId}.";

        public string Cancel(Order order) =>
            $"Помилка: замовлення {order.OrderId} вже скасовано.";
    }
}