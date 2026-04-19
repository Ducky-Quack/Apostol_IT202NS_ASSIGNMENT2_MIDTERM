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
    public partial class _3Note_JournalForm : Form
    {
        public _3Note_JournalForm()
        {
            InitializeComponent();
            this.Text = "Note / Journal";
        }

        private void saveNote_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(journalEntry.Text))
                {
                    MessageBox.Show("Cannot save an empty note.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    journalEntry.Focus();
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving note: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(journalEntry.Text)) return;

            if (MessageBox.Show("Clear all notes?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                journalEntry.Clear();
            }
        }
    }
}
