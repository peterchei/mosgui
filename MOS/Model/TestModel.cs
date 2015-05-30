using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace MOS.Model
{
    class TestModel
    {
        public ICollectionView Orders { get; private set; }

        public ICollectionView Fills { get; private set; }

        public ICollectionView Tasks { get; private set; }

        public ICollectionView Allocations { get; private set; }


        public TestModel()
        {
            
            MOS.Server.MosServicesClient client = new MOS.Server.MosServicesClient();

            List<Server.order> orderList = new List<Server.order>();
            Server.order[] od = client.getAllOrders(10);
            for (int i = 0; i < od.Length; i++)
            {
                orderList.Add(od[i]);
            }
            Console.WriteLine("Orders count" + od.Length);
            Orders = CollectionViewSource.GetDefaultView(orderList);
            

            List<Server.fill> fillList = new List<Server.fill>();
            Server.fill[] fill = client.getAllFills(10);
            for (int i = 0; i < fill.Length; i++)
            {
                fillList.Add(fill[i]);
            }
            Console.WriteLine("Fills count" + fill.Length);
            Fills = CollectionViewSource.GetDefaultView(fillList);

            List<Server.task> taskList = new List<Server.task>();
            Server.task[] task = client.getAllPendingTasks();
            for (int i = 0; i < task.Length; i++)
            {
                taskList.Add(task[i]);
            }
            Console.WriteLine("tasks count" + task.Length);
            Tasks = CollectionViewSource.GetDefaultView(taskList);


            List<Server.allocation> allocationList = new List<Server.allocation>();
            Server.allocation[] allocation = client.getAllAllocations(6);
            for (int i = 0; i < allocation.Length; i++)
            {
                allocationList.Add(allocation[i]);
            }
            Console.WriteLine("allocation count" + allocation.Length);
            Allocations = CollectionViewSource.GetDefaultView(allocationList);


        }
    }
}
