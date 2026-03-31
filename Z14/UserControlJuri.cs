using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using Z14.DBCon;

namespace Z14
{
    public partial class UserControlJuri : UserControl
    {
        public UserControlJuri()
        {
            InitializeComponent();
        }

        public void Fill(User user, int number)
        {
            Михайлов.Text = "Жюри - " + number.ToString();
            userBindingSource.DataSource = user;
        }

        private void Михайлов_Click(object sender, EventArgs e)
        {

        }
    }
}
