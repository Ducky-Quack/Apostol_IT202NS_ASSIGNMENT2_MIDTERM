using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Apostol_IT202NS_ASSIGNMENT2_MIDTERM
{
    public partial class MDIProductivityDashboard : Form
    {
        public MDIProductivityDashboard()
        {
            InitializeComponent();
            this.IsMdiContainer = true;
            this.Text = "Productivity Dashboard";
            this.WindowState = FormWindowState.Maximized;
        }
        // Menu Strip
        private void dailyPlannerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _1DailyPlannerForm dp = new _1DailyPlannerForm();
            dp.MdiParent = this;
            dp.Show();
        }

        private void habitTrackerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _2HabitTrackerForm ht = new _2HabitTrackerForm();
            ht.MdiParent = this;
            ht.Show();
        }

        private void notesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _3Note_JournalForm nj = new _3Note_JournalForm();
            nj.MdiParent = this;
            nj.Show();
        }

        private void focusTimerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _4FocusTimerForm ft = new _4FocusTimerForm();
            ft.MdiParent = this;
            ft.Show();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _5AboutFrom ab = new _5AboutFrom();
            ab.MdiParent = this;
            ab.Show();
        }

        // Tool Strip
        private void dailyPlannerToolStrip_Click(object sender, EventArgs e)
        {
            _1DailyPlannerForm dp = new _1DailyPlannerForm();
            dp.MdiParent = this;
            dp.Show();
        }

        private void habitTrackerToolStrip_Click(object sender, EventArgs e)
        {
            _2HabitTrackerForm ht = new _2HabitTrackerForm();
            ht.MdiParent = this;
            ht.Show();
        }

        private void notesToolStrip_Click(object sender, EventArgs e)
        {
            _3Note_JournalForm nj = new _3Note_JournalForm();
            nj.MdiParent = this;
            nj.Show();
        }

        private void focusTimerToolStrip_Click(object sender, EventArgs e)
        {
            _4FocusTimerForm ft = new _4FocusTimerForm();
            ft.MdiParent = this;
            ft.Show();
        }
    }
}
