using System;

class Order
{ // Order外層類別
    private string OrderNo;
    private OrderStatus ItsStatus;
    class OrderStatus
    { // OrderStatus巢狀類別
        public bool IsShipped;
        public bool IsPaid;
        // 建構子: OrderStatus巢狀類別
        public OrderStatus(bool shipped, bool paid)
        {
            IsShipped = shipped;
            IsPaid = paid;
        }
        // 成員方法: 取得訂單狀態
        public string GetStatus()
        {
            return "\r\n->[巢狀類別]" +
                   "\r\n->是否送貨: " + IsShipped +
                   "\r\n->是否付款: " + IsPaid;
        }
    }
    // 建構子: Order外層類別
    public Order(string no, bool shipped, bool paid)
    {
        OrderNo = no;
        ItsStatus = new OrderStatus(shipped, paid);
    }
    // 成員方法: 取得訂單資料
    public string GetOrder()
    {
        return "====[訂單資料]====" +
            "\r\n編號: " + OrderNo +
            "\r\n送貨: " + ItsStatus.IsShipped +
            " / 付款: " + ItsStatus.IsPaid +
            ItsStatus.GetStatus() + "\r\n";
    }
}

