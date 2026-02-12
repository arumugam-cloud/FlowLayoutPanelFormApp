namespace FlowLayoutPanelFormApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            button2 = new Button();
            button1 = new Button();
            flowLayoutPanel1 = new FlowLayoutPanel();
            flowLayoutPanel4 = new FlowLayoutPanel();
            flowLayoutPanel5 = new FlowLayoutPanel();
            flowLayoutPanel6 = new FlowLayoutPanel();
            flowLayoutPanel7 = new FlowLayoutPanel();
            flowLayoutPanel8 = new FlowLayoutPanel();
            flowLayoutPanel9 = new FlowLayoutPanel();
            flowLayoutPanel3 = new FlowLayoutPanel();
            flowLayoutPanel2 = new FlowLayoutPanel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Dock = DockStyle.Right;
            panel1.Location = new Point(705, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(133, 682);
            panel1.TabIndex = 0;
            // 
            // button2
            // 
            button2.Dock = DockStyle.Bottom;
            button2.Font = new Font("Segoe UI", 16.2F);
            button2.Location = new Point(0, 599);
            button2.Name = "button2";
            button2.Size = new Size(133, 83);
            button2.TabIndex = 1;
            button2.Text = "Bottom";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 16.2F);
            button1.Location = new Point(3, 0);
            button1.Name = "button1";
            button1.Size = new Size(130, 82);
            button1.TabIndex = 0;
            button1.Text = "Up";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = SystemColors.ActiveCaptionText;
            flowLayoutPanel1.Location = new Point(0, 0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(205, 273);
            flowLayoutPanel1.TabIndex = 1;
            // 
            // flowLayoutPanel4
            // 
            flowLayoutPanel4.BackColor = SystemColors.ActiveCaptionText;
            flowLayoutPanel4.Location = new Point(0, 318);
            flowLayoutPanel4.Name = "flowLayoutPanel4";
            flowLayoutPanel4.Size = new Size(205, 273);
            flowLayoutPanel4.TabIndex = 4;
            // 
            // flowLayoutPanel5
            // 
            flowLayoutPanel5.BackColor = SystemColors.ActiveCaptionText;
            flowLayoutPanel5.Location = new Point(238, 318);
            flowLayoutPanel5.Name = "flowLayoutPanel5";
            flowLayoutPanel5.Size = new Size(205, 273);
            flowLayoutPanel5.TabIndex = 5;
            // 
            // flowLayoutPanel6
            // 
            flowLayoutPanel6.BackColor = SystemColors.ActiveCaptionText;
            flowLayoutPanel6.Location = new Point(469, 318);
            flowLayoutPanel6.Name = "flowLayoutPanel6";
            flowLayoutPanel6.Size = new Size(205, 273);
            flowLayoutPanel6.TabIndex = 6;
            // 
            // flowLayoutPanel7
            // 
            flowLayoutPanel7.BackColor = SystemColors.ActiveCaptionText;
            flowLayoutPanel7.Location = new Point(0, 614);
            flowLayoutPanel7.Name = "flowLayoutPanel7";
            flowLayoutPanel7.Size = new Size(205, 273);
            flowLayoutPanel7.TabIndex = 7;
            // 
            // flowLayoutPanel8
            // 
            flowLayoutPanel8.BackColor = SystemColors.ActiveCaptionText;
            flowLayoutPanel8.Location = new Point(238, 614);
            flowLayoutPanel8.Name = "flowLayoutPanel8";
            flowLayoutPanel8.Size = new Size(205, 273);
            flowLayoutPanel8.TabIndex = 8;
            // 
            // flowLayoutPanel9
            // 
            flowLayoutPanel9.BackColor = SystemColors.ActiveCaptionText;
            flowLayoutPanel9.Location = new Point(469, 614);
            flowLayoutPanel9.Name = "flowLayoutPanel9";
            flowLayoutPanel9.Size = new Size(205, 273);
            flowLayoutPanel9.TabIndex = 9;
            // 
            // flowLayoutPanel3
            // 
            flowLayoutPanel3.BackColor = SystemColors.ActiveCaptionText;
            flowLayoutPanel3.Location = new Point(469, 0);
            flowLayoutPanel3.Name = "flowLayoutPanel3";
            flowLayoutPanel3.Size = new Size(205, 273);
            flowLayoutPanel3.TabIndex = 3;
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.BackColor = SystemColors.ActiveCaptionText;
            flowLayoutPanel2.Location = new Point(238, 0);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(205, 273);
            flowLayoutPanel2.TabIndex = 2;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(838, 682);
            Controls.Add(flowLayoutPanel9);
            Controls.Add(flowLayoutPanel8);
            Controls.Add(flowLayoutPanel7);
            Controls.Add(flowLayoutPanel6);
            Controls.Add(flowLayoutPanel5);
            Controls.Add(flowLayoutPanel4);
            Controls.Add(flowLayoutPanel3);
            Controls.Add(flowLayoutPanel2);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button button2;
        private Button button1;
        private FlowLayoutPanel flowLayoutPanel1;
        private FlowLayoutPanel flowLayoutPanel4;
        private FlowLayoutPanel flowLayoutPanel5;
        private FlowLayoutPanel flowLayoutPanel6;
        private FlowLayoutPanel flowLayoutPanel7;
        private FlowLayoutPanel flowLayoutPanel8;
        private FlowLayoutPanel flowLayoutPanel9;
        private FlowLayoutPanel flowLayoutPanel3;
        private FlowLayoutPanel flowLayoutPanel2;
    }
}
