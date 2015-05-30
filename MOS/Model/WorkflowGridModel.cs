using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using MOS.Domain;
using System.Windows.Data;
using System.Threading;


namespace MOS.Model
{

    public class WorkflowGridModel
    {
        public ICollectionView Orders { get; private set; }

   

        public ICollectionView GroupedOrders { get; private set; }
        public ICollectionView Countries { get; private set; }

        protected List<string> exchange = new List<string>();
        protected List<string> Book = new List<string>();
        

        public WorkflowGridModel()
        {
             List<Server.order> orderList = new List<Server.order>();
             MOS.Server.MosServicesClient client = new MOS.Server.MosServicesClient();      

            Server.order[] od = client.getAllOrders(10);
            for (int i = 0; i < od.Length; i++)
            {
                orderList.Add(od[i]);
            }

            Console.WriteLine("Orders count" + od.Length);
            Orders = CollectionViewSource.GetDefaultView(orderList);

            GroupedOrders = new ListCollectionView(orderList);
            GroupedOrders.GroupDescriptions.Add(new PropertyGroupDescription("orderId"));

            
        }
    }
}