using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SDO_POS
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
            this.Icon = new Icon("../../../icons/mainicon.ico");
            // this.pctrIcon.Image = Image.FromFile("../../icons/mainicon.ICO");
        }

        private void btncollapse_Click(object sender, EventArgs e)
        {
            //41, 532
            this.pnlSidebar.Size = new System.Drawing.Size(39, 532);
            this.btncollapse.Visible = false;
            this.btnDecollapse.Visible = true;
            this.pctrLogo.Visible = false;
            this.pctrLogo_sm.Visible = true;
            this.navigator_sm.Visible = true;
        }

        private void btnDecollapse_Click(object sender, EventArgs e)
        {
            this.pnlSidebar.Size = new System.Drawing.Size(194, 532);
            this.btncollapse.Visible = true;
            this.btnDecollapse.Visible = false;
            this.pctrLogo.Visible = true;
            this.pctrLogo_sm.Visible= false;
            this.navigator_sm.Visible = false;
        }
        
        private void btnDashboard_Click(object sender, EventArgs e)
        {
            this.btnNavigator.Location = new System.Drawing.Point(156, 145);
            this.navigator_sm.Location = new System.Drawing.Point(1, 133);
            this.btnNavigator.BackColor = System.Drawing.Color.Transparent;
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            this.btnNavigator.Location = new System.Drawing.Point(156, 189);
            this.navigator_sm.Location = new System.Drawing.Point(1, 177);
            this.btnNavigator.BackColor = System.Drawing.Color.Transparent;
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            this.btnNavigator.Location = new System.Drawing.Point(156, 233);
            this.navigator_sm.Location = new System.Drawing.Point(1, 221);
            this.btnNavigator.BackColor = System.Drawing.Color.Transparent;
        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            this.btnNavigator.Location = new System.Drawing.Point(156, 277);
            this.navigator_sm.Location = new System.Drawing.Point(1, 265);
            this.btnNavigator.BackColor = System.Drawing.Color.Transparent;
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            this.btnNavigator.Location = new System.Drawing.Point(156, 321);
            this.navigator_sm.Location = new System.Drawing.Point(1, 309);
            this.btnNavigator.BackColor = System.Drawing.Color.Transparent;
        }

        private void btnExpenses_Click(object sender, EventArgs e)
        {
            this.btnNavigator.Location = new System.Drawing.Point(156, 365);
            this.navigator_sm.Location = new System.Drawing.Point(1, 353);
            this.btnNavigator.BackColor = System.Drawing.Color.Transparent;
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            this.btnNavigator.Location = new System.Drawing.Point(156, 409);
            this.navigator_sm.Location = new System.Drawing.Point(1, 397);
            this.btnNavigator.BackColor = System.Drawing.Color.Transparent;
        }
    }
}
