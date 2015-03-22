using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Apache.NMS;
using Apache.NMS.Util;

namespace MOS.Event
{
    public class EventListener
    {

        IMessageConsumer consumer;
        ISession session;
        IConnection connection;

        String destination;
        String serverUri;

        public EventListener(String aDestination, String aServerUri)
        {
            destination = aDestination;
            serverUri = aServerUri;
        }


        public void Start()
        {

            // http://activemq.apache.org/nms/nms-simple-synchornous-consumer-example.html
            // Example connection strings:

            //Uri connecturi = new Uri("activemq:tcp://localhost:8081");
            Uri connecturi = new Uri(serverUri);

            Console.WriteLine("About to connect to " + connecturi);

            // NOTE: ensure the nmsprovider-activemq.config file exists in the executable folder.

            IConnectionFactory factory = new NMSConnectionFactory(connecturi);
            connection = factory.CreateConnection();
            session = connection.CreateSession();

            //IDestination dest = SessionUtil.GetDestination(session, "topic://MOS.HEARTBEAT_OUT");
            IDestination dest = SessionUtil.GetDestination(session, destination);
            Console.WriteLine("Using destination: " + dest);

            // Create a consumer and producer
            consumer = session.CreateConsumer(dest);
            consumer.Listener += new MessageListener(OnMessage);
            connection.Start();
            

        }

        public void Restart()
        {
            if (consumer != null) consumer.Close();
            if (session != null) session.Close();

            Start();

        }

        public void Stop()
        {
            if (consumer != null) consumer.Close();
            if (session != null) session.Close();
        }

        protected void OnMessage(IMessage receivedMsg)
        {
            ITextMessage message = receivedMsg as ITextMessage;
            Console.WriteLine("Received: " + message);

        }
    }
}
