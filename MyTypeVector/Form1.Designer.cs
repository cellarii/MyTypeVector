namespace MyTypeVector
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
            txtX1 = new TextBox();
            txtX2 = new TextBox();
            txtResult = new TextBox();
            operations = new ComboBox();
            txtY1 = new TextBox();
            txtY2 = new TextBox();
            txtZ1 = new TextBox();
            txtZ2 = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // txtX1
            // 
            txtX1.Location = new Point(239, 34);
            txtX1.Name = "txtX1";
            txtX1.Size = new Size(73, 31);
            txtX1.TabIndex = 0;
            txtX1.TextChanged += txtX1_TextChanged;
            // 
            // txtX2
            // 
            txtX2.Location = new Point(239, 91);
            txtX2.Name = "txtX2";
            txtX2.Size = new Size(73, 31);
            txtX2.TabIndex = 1;
            txtX2.TextChanged += txtX2_TextChanged;
            // 
            // txtResult
            // 
            txtResult.Location = new Point(203, 174);
            txtResult.Name = "txtResult";
            txtResult.Size = new Size(355, 31);
            txtResult.TabIndex = 2;
            // 
            // operations
            // 
            operations.FormattingEnabled = true;
            operations.Items.AddRange(new object[] { "+", "-", "vector*", "scalar*", "length" });
            operations.Location = new Point(34, 89);
            operations.Name = "operations";
            operations.Size = new Size(113, 33);
            operations.TabIndex = 3;
            operations.Text = "+";
            operations.SelectedIndexChanged += operations_SelectedIndexChanged;
            // 
            // txtY1
            // 
            txtY1.Location = new Point(366, 34);
            txtY1.Name = "txtY1";
            txtY1.Size = new Size(73, 31);
            txtY1.TabIndex = 5;
            txtY1.TextChanged += txtY1_TextChanged;
            // 
            // txtY2
            // 
            txtY2.Location = new Point(366, 91);
            txtY2.Name = "txtY2";
            txtY2.Size = new Size(73, 31);
            txtY2.TabIndex = 6;
            txtY2.TextChanged += txtY2_TextChanged;
            // 
            // txtZ1
            // 
            txtZ1.Location = new Point(485, 37);
            txtZ1.Name = "txtZ1";
            txtZ1.Size = new Size(73, 31);
            txtZ1.TabIndex = 7;
            txtZ1.TextChanged += txtZ1_TextChanged;
            // 
            // txtZ2
            // 
            txtZ2.Location = new Point(485, 91);
            txtZ2.Name = "txtZ2";
            txtZ2.Size = new Size(73, 31);
            txtZ2.TabIndex = 8;
            txtZ2.TextChanged += txtZ2_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(203, 37);
            label2.Name = "label2";
            label2.Size = new Size(30, 25);
            label2.TabIndex = 9;
            label2.Text = "x1";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(203, 94);
            label3.Name = "label3";
            label3.Size = new Size(30, 25);
            label3.TabIndex = 10;
            label3.Text = "x2";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(329, 37);
            label4.Name = "label4";
            label4.Size = new Size(31, 25);
            label4.TabIndex = 11;
            label4.Text = "y1";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(329, 94);
            label5.Name = "label5";
            label5.Size = new Size(31, 25);
            label5.TabIndex = 12;
            label5.Text = "y2";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(449, 37);
            label6.Name = "label6";
            label6.Size = new Size(30, 25);
            label6.TabIndex = 13;
            label6.Text = "z1";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(449, 94);
            label7.Name = "label7";
            label7.Size = new Size(30, 25);
            label7.TabIndex = 14;
            label7.Text = "z2";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(64, 74);
            label1.Name = "label1";
            label1.Size = new Size(0, 25);
            label1.TabIndex = 15;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(617, 285);
            Controls.Add(label1);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtZ2);
            Controls.Add(txtZ1);
            Controls.Add(txtY2);
            Controls.Add(txtY1);
            Controls.Add(operations);
            Controls.Add(txtResult);
            Controls.Add(txtX2);
            Controls.Add(txtX1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtX1;
        private TextBox txtX2;
        private TextBox txtResult;
        private ComboBox operations;
        private TextBox txtY1;
        private TextBox txtY2;
        private TextBox txtZ1;
        private TextBox txtZ2;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label1;
    }
}
