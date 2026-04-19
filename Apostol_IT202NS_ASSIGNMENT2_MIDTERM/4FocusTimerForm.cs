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
    public partial class _4FocusTimerForm : Form
    {
        private int _remainingSeconds;

        public _4FocusTimerForm()
        {
            InitializeComponent();
            this.Text = "Focus Timer";

        }

        private void startButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(minuteText.Text))
                    throw new FormatException("Please enter a number of minutes.");

                if (!int.TryParse(minuteText.Text.Trim(), out int minutes))
                    throw new FormatException("Please enter a valid whole number.");

                if (minutes < 1 || minutes > 60)
                    throw new ArgumentOutOfRangeException("minutes", "Duration must be between 1 and 60 minutes.");

                _remainingSeconds = minutes * 60;

                startButton.Enabled = false;
                stopButton.Enabled = true;
                clockTimer.Enabled = false;

                UpdateDisplay();
                Timer.Start();

            }
            catch (FormatException ex)
            {
                MessageBox.Show(ex.Message, "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                MessageBox.Show(ex.Message, "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void stopButton_Click(object sender, EventArgs e)
        {
            Timer.Stop();

            clockTimer.Text = "00:00";
            startButton.Enabled = true;
            stopButton.Enabled = false;
            clockTimer.Enabled = true;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (_remainingSeconds <= 0)
            {
                Timer.Stop();
            }

            _remainingSeconds--;
            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            int m = _remainingSeconds / 60;
            int s = _remainingSeconds % 60;
            clockTimer.Text = $"{m:D2}:{s:D2}";
        }
    }
}
