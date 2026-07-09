using System;
using System.Drawing;
using System.Windows.Forms;

namespace CounterApp
{
    public class Form1 : Form
    {
        private Button btnClick;
        private Label lblCount;
        private int count = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.btnClick = new Button();
            this.lblCount = new Label();
            this.SuspendLayout();
            
            // 
            // btnClick
            // 
            this.btnClick.Location = new Point(85, 80);
            this.btnClick.Name = "btnClick";
            this.btnClick.Size = new Size(100, 40);
            this.btnClick.TabIndex = 0;
            this.btnClick.Text = "Click Me!";
            this.btnClick.UseVisualStyleBackColor = true;
            this.btnClick.Click += new EventHandler(this.btnClick_Click);
            
            // 
            // lblCount
            // 
            this.lblCount.AutoSize = true;
            this.lblCount.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
            this.lblCount.Location = new Point(125, 30);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new Size(25, 26);
            this.lblCount.TabIndex = 1;
            this.lblCount.Text = "0";
            
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(284, 161);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.btnClick);
            this.Name = "Form1";
            this.Text = "Counter App";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void btnClick_Click(object sender, EventArgs e)
        {
            count++;
            lblCount.Text = count.ToString();
        }
    }
}
