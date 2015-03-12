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
using System.Windows.Shapes;

namespace MOS.View
{
    /// <summary>
    /// Interaction logic for TradeEnquiryWindow.xaml
    /// </summary>
    public partial class TradeEnquiryWindow : Window
    {
        public TradeEnquiryWindow()
        {
            InitializeComponent();
        }

        private void counterPartyFinderButton_Click(object sender, RoutedEventArgs e)
        {
            new MOS.View.CounterPartyFinderWindow().ShowDialog();
        }
    }
}
