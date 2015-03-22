using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace MOS.Model
{
    class ExecutionGridModel
    {
        public ICollectionView Fills { get; private set; }
        
        protected List<string> exchange = new List<string>();
        protected List<string> Book = new List<string>();


        public ExecutionGridModel()
        {
             List<Server.fill> fillList = new List<Server.fill>();
             MOS.Server.MosServicesClient client = new MOS.Server.MosServicesClient();      

            Server.fill[] fill = client.getAllFills(10);
            for (int i = 0; i < fill.Length; i++)
            {
                fillList.Add(fill[i]);
            }

            Console.WriteLine("Fills count" + fill.Length);
            Fills = CollectionViewSource.GetDefaultView(fillList);

            
        }
    }
}
