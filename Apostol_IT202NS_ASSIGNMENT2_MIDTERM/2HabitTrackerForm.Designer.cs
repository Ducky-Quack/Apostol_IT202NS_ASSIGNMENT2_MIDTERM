namespace Apostol_IT202NS_ASSIGNMENT2_MIDTERM
{
    partial class _2HabitTrackerForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.habitNameText = new System.Windows.Forms.TextBox();
            this.addHabit = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.habitListbox = new System.Windows.Forms.ListBox();
            this.label4 = new System.Windows.Forms.Label();
            this.habitDone = new System.Windows.Forms.ListBox();
            this.markDone = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.panel1.Controls.Add(this.label3);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(6, 7, 6, 7);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(503, 45);
            this.panel1.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.Control;
            this.label3.Location = new System.Drawing.Point(180, 7);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(143, 30);
            this.label3.TabIndex = 6;
            this.label3.Text = "Habit Tracker";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 65);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(81, 17);
            this.label1.TabIndex = 1;
            this.label1.Text = "Habit Name:";
            // 
            // habitNameText
            // 
            this.habitNameText.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.habitNameText.Location = new System.Drawing.Point(112, 61);
            this.habitNameText.Name = "habitNameText";
            this.habitNameText.Size = new System.Drawing.Size(199, 25);
            this.habitNameText.TabIndex = 2;
            // 
            // addHabit
            // 
            this.addHabit.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.addHabit.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.addHabit.ForeColor = System.Drawing.SystemColors.Control;
            this.addHabit.Location = new System.Drawing.Point(332, 55);
            this.addHabit.Name = "addHabit";
            this.addHabit.Size = new System.Drawing.Size(85, 36);
            this.addHabit.TabIndex = 3;
            this.addHabit.Text = "Add Habit";
            this.addHabit.UseVisualStyleBackColor = false;
            this.addHabit.Click += new System.EventHandler(this.addHabit_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 104);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 17);
            this.label2.TabIndex = 4;
            this.label2.Text = "Habit List:";
            // 
            // habitListbox
            // 
            this.habitListbox.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.habitListbox.FormattingEnabled = true;
            this.habitListbox.ItemHeight = 17;
            this.habitListbox.Location = new System.Drawing.Point(10, 130);
            this.habitListbox.Name = "habitListbox";
            this.habitListbox.Size = new System.Drawing.Size(316, 259);
            this.habitListbox.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(329, 104);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(42, 17);
            this.label4.TabIndex = 6;
            this.label4.Text = "Done:";
            // 
            // habitDone
            // 
            this.habitDone.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.habitDone.FormattingEnabled = true;
            this.habitDone.ItemHeight = 17;
            this.habitDone.Location = new System.Drawing.Point(332, 129);
            this.habitDone.Name = "habitDone";
            this.habitDone.Size = new System.Drawing.Size(159, 293);
            this.habitDone.TabIndex = 7;
            // 
            // markDone
            // 
            this.markDone.BackColor = System.Drawing.Color.Goldenrod;
            this.markDone.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.markDone.ForeColor = System.Drawing.SystemColors.Control;
            this.markDone.Location = new System.Drawing.Point(10, 395);
            this.markDone.Name = "markDone";
            this.markDone.Size = new System.Drawing.Size(316, 36);
            this.markDone.TabIndex = 8;
            this.markDone.Text = "Mark as Done";
            this.markDone.UseVisualStyleBackColor = false;
            this.markDone.Click += new System.EventHandler(this.markDone_Click);
            // 
            // _2HabitTrackerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 30F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(503, 443);
            this.Controls.Add(this.markDone);
            this.Controls.Add(this.habitDone);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.habitListbox);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.addHabit);
            this.Controls.Add(this.habitNameText);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(6, 7, 6, 7);
            this.Name = "_2HabitTrackerForm";
            this.Text = "_2HabitTrackerForm";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox habitNameText;
        private System.Windows.Forms.Button addHabit;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ListBox habitListbox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ListBox habitDone;
        private System.Windows.Forms.Button markDone;
    }
}