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
    /// Interaction logic for AllocationManagementWindow.xaml
    /// </summary>
    public partial class AllocationManagementWindow : Window
    {
        public AllocationManagementWindow()
        {
            InitializeComponent();
            DataContext = new MOS.Model.TestModel();
        }

        private void Label_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            new View.SubAccountSelectionWindow().ShowDialog();
        }
    }
}
