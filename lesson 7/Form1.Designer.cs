namespace lesson_7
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
            codeTextBox = new TextBox();
            numberTextBox = new TextBox();
            enterIfButton = new Button();
            enterSwitchButton = new Button();
            completeOrderButton = new Button();
            totalOutputLabel = new Label();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // codeTextBox
            // 
            codeTextBox.Location = new Point(443, 91);
            codeTextBox.Name = "codeTextBox";
            codeTextBox.Size = new Size(114, 27);
            codeTextBox.TabIndex = 0;
            // 
            // numberTextBox
            // 
            numberTextBox.Location = new Point(591, 91);
            numberTextBox.Name = "numberTextBox";
            numberTextBox.Size = new Size(118, 27);
            numberTextBox.TabIndex = 1;
            // 
            // enterIfButton
            // 
            enterIfButton.Location = new Point(454, 136);
            enterIfButton.Name = "enterIfButton";
            enterIfButton.Size = new Size(86, 67);
            enterIfButton.TabIndex = 2;
            enterIfButton.Text = "Enter \r\n(if..else\r\nif..else)\r\n";
            enterIfButton.UseVisualStyleBackColor = true;
            enterIfButton.Click += enterIfButton_Click;
            // 
            // enterSwitchButton
            // 
            enterSwitchButton.Location = new Point(599, 131);
            enterSwitchButton.Name = "enterSwitchButton";
            enterSwitchButton.Size = new Size(108, 61);
            enterSwitchButton.TabIndex = 3;
            enterSwitchButton.Text = "enter\r\nSwitch\r\n\r\n";
            enterSwitchButton.UseVisualStyleBackColor = true;
            enterSwitchButton.Click += enterSwitchButton_Click;
            // 
            // completeOrderButton
            // 
            completeOrderButton.Location = new Point(480, 246);
            completeOrderButton.Name = "completeOrderButton";
            completeOrderButton.Size = new Size(220, 89);
            completeOrderButton.TabIndex = 4;
            completeOrderButton.Text = "Complete Order";
            completeOrderButton.UseVisualStyleBackColor = true;
            completeOrderButton.Click += completeOrderButton_Click;
            // 
            // totalOutputLabel
            // 
            totalOutputLabel.Location = new Point(465, 368);
            totalOutputLabel.Name = "totalOutputLabel";
            totalOutputLabel.Size = new Size(252, 43);
            totalOutputLabel.TabIndex = 5;
            totalOutputLabel.Text = "label1";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(18, 28);
            label1.Name = "label1";
            label1.Size = new Size(194, 80);
            label1.TabIndex = 6;
            label1.Text = "In this Label we will learn\r\n1. If.. else if.. else statements\r\n2. Switch Statements\r\n\r\n";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(642, 53);
            label2.Name = "label2";
            label2.Size = new Size(18, 20);
            label2.TabIndex = 7;
            label2.Text = "#";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(totalOutputLabel);
            Controls.Add(completeOrderButton);
            Controls.Add(enterSwitchButton);
            Controls.Add(enterIfButton);
            Controls.Add(numberTextBox);
            Controls.Add(codeTextBox);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox codeTextBox;
        private TextBox numberTextBox;
        private Button enterIfButton;
        private Button enterSwitchButton;
        private Button completeOrderButton;
        private Label totalOutputLabel;
        private Label label1;
        private Label label2;
    }
}
