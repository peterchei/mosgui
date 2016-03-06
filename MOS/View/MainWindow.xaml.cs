using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

using System.Threading;



namespace MOS
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void WorkFlowButton_Click(object sender, RoutedEventArgs e)
        {
            new MOS.View.WorkflowWindow().Show();
        }

        private void AllocationManagementButton_Click(object sender, RoutedEventArgs e)
        {
            new MOS.View.AllocationManagementWindow().Show();
        }

        private void TaskStationButton_Click(object sender, RoutedEventArgs e)
        {
            new MOS.View.TaskStationWindow().Show();
        }

        private void TradeEnquiryButton_Click(object sender, RoutedEventArgs e)
        {
            new MOS.View.TradeEnquiryWindow().Show();
        }

        private void ExecutionManagementButton_Click(object sender, RoutedEventArgs e)
        {
            
            new MOS.View.ExecutionManagementWindow().Show();
        }

        private void TradeBookingButton_Click(object sender, RoutedEventArgs e)
        {

            new View.TestWindow().Show();
            //Console.WriteLine(new MOS.MOSServiceRef.MyServiceClient().getString());
            //MOS.MOSServiceRef.order od = new MOS.MOSServiceRef.MyServiceClient().getOrder();            
        }

        private void ReportButton_Click(object sender, RoutedEventArgs e)
        {

            new View.TestWindow().Show();
            //Console.WriteLine(new MOS.MOSServiceRef.MyServiceClient().getString());
            //MOS.MOSServiceRef.order od = new MOS.MOSServiceRef.MyServiceClient().getOrder();            
        }

    }
}
