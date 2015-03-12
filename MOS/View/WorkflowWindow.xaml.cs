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
    /// Interaction logic for Window1.xaml
    /// </summary>
    public partial class WorkflowWindow : Window
    {
        public WorkflowWindow()
        {
            InitializeComponent();
            DataContext = new MOS.Model.WorkflowGridModel();
        }


        private void Window_Activated(object sender, EventArgs e)
        {

        }
    }
}
