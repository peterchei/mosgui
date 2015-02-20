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

    enum Side
    {
        Buy,
        Sell,
        ShortSell,
        ShortSellExcempt
    };

    enum FlowType
    {
        SS, PT, DMA, ATS
    };

    enum CommissionType
    {
        BPS, CPS, FLAT, PERCENT
    }

    enum AllocationStatus
    {
        New, Amend, Cancel
    }

    enum AllocationType
    {
        PreAlloc, Manual, External
    }

    enum FillStatus
    {
        New, Amend, Cancel
    }

    enum Capacity
    {
        AGENT, PRINCIPAL, MIXED
    }


    class AveragePriceGroup
    {
        private long averagePriceGroupId;
        private string groupingKey;
        private double averagePrice;
        private long quantity;

    }
    class Order
    {
        private long orderId;
        private String clientOrderId;
        private long counterPartyId;
        private long exchangeId;
        private long instrumentId;
        private long quantity;
        private double price;
        private OrderStatus status;
        private int tradeDate;
        private int settleDate;        
        private Side side;
        private FlowType flowType;
        private double commissionRate;
        private CommissionType commissionType;
        
    }

    
    class Fill
    {
        private long fillId;
        private long orderId;
        private long clientFillId;
        private long quantity;        
        private double executedPrice;
        private FillStatus status;
        private bool isOffMarket;
        private Capacity capacity;
        

    }


    class Allocation
    {
        private long allocationId;
        private long allocAccount;
        private long quantity;
        private AllocationStatus allocStatus;
        private AllocationType allocType;
        private String allocSource;        

    }


}