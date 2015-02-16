using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.Domain
{
    enum OrderStatus
    {
        Open,
        Filled,
        Closed,
        Cancelled,
        Completed
    };

    class Order
    {
        private long orderId;
        private String clientOrderId;
        private long exchangeId;
        private long imntId;
        private long quantity;
        private long price;
        private OrderStatus status;



    }
}
