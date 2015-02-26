using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using MOS.Domain;
using System.Windows.Data;
using System.Threading;


namespace MOS
{

    public class WorkflowGridModel
    {
        public ICollectionView Orders { get; private set; }
        public ICollectionView GroupedOrders { get; private set; }


        public WorkflowGridModel()
        {
        
            List<Order> orders = new List<Order>
                                 {
                                     new Order(),
                                     new Order(),
                                     new Order(),
                                     new Order()
                                 };

            Orders = CollectionViewSource.GetDefaultView(orders);

            GroupedOrders = new ListCollectionView(orders);
            GroupedOrders.GroupDescriptions.Add(new PropertyGroupDescription("Account"));


        }
    }
}