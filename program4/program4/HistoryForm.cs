using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace program4
{
    public partial class HistoryForm : Form
    {

        public HistoryForm(List<string> history)
        {
            InitializeComponent();
            foreach (var item in history)
            {
                lstHistory.Items.Add(item);

            }
        }
        public HistoryForm()
        {
            InitializeComponent();
        }

        private void lstHistory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
