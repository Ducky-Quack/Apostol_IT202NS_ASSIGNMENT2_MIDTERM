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
    public partial class _1DailyPlannerForm : Form
    {
        public _1DailyPlannerForm()
        {
            InitializeComponent();
            this.Text = "Daily Planner";

            priorityCombo.SelectedIndex = 1;
        }

        private void addTask_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(taskNameText.Text))
                    MessageBox.Show("Entry should not be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                {
                    string taskName = taskNameText.Text;
                    string priority = priorityCombo.SelectedItem.ToString();

                    taskListbox.Items.Add($"{taskName} | {priority}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding task: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            if (priorityCombo.Items.Count == 0) return;

            taskNameText.Clear();
            priorityCombo.SelectedItem = -1;
            taskListbox.Items.Clear();
        }
    }
}
