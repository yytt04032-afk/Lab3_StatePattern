namespace OrderProcessing.Core
{
    public interface IOrderState
    {
        string StateName { get; }
        string Ship(Order order);
        string Deliver(Order order);
        string Cancel(Order order);
    }
}