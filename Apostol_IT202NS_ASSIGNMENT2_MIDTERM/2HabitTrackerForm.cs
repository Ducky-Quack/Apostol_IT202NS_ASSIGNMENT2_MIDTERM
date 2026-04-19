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
    public partial class _2HabitTrackerForm : Form
    {
        public _2HabitTrackerForm()
        {
            InitializeComponent();
            this.Text = "Habit Tracker";
        }

        private void addHabit_Click(object sender, EventArgs e)
        {
            try 
            {
                string habitName = habitNameText.Text;
                if (string.IsNullOrWhiteSpace(habitNameText.Text))
                    MessageBox.Show("Entry should not be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                {
                    habitListbox.Items.Add(habitName);
                    habitNameText.Clear();
                    habitNameText.Focus();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void markDone_Click(object sender, EventArgs e)
        {
            try
            {
                if (habitListbox.SelectedItem == null)
                {
                    MessageBox.Show("Please select a habit to mark as done.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string selected = habitListbox.SelectedItem.ToString();
                habitDone.Items.Add($"{selected} | [{DateTime.Now:hh:mm tt}]");
                habitListbox.Items.Remove(habitListbox.SelectedItem);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
