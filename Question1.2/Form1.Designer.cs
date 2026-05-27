namespace Question1._2
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblEnterYourName = new Label();
            txtEnterYourName = new TextBox();
            btnGreeting = new Button();
            SuspendLayout();
            // 
            // lblEnterYourName
            // 
            lblEnterYourName.AutoSize = true;
            lblEnterYourName.Location = new Point(91, 67);
            lblEnterYourName.Name = "lblEnterYourName";
            lblEnterYourName.Size = new Size(117, 20);
            lblEnterYourName.TabIndex = 0;
            lblEnterYourName.Text = "Enter your name";
            // 
            // txtEnterYourName
            // 
            txtEnterYourName.Location = new Point(229, 63);
            txtEnterYourName.Margin = new Padding(3, 4, 3, 4);
            txtEnterYourName.Name = "txtEnterYourName";
            txtEnterYourName.Size = new Size(171, 27);
            txtEnterYourName.TabIndex = 1;
            // 
            // btnGreeting
            // 
            btnGreeting.Location = new Point(229, 120);
            btnGreeting.Margin = new Padding(3, 4, 3, 4);
            btnGreeting.Name = "btnGreeting";
            btnGreeting.Size = new Size(114, 40);
            btnGreeting.TabIndex = 2;
            btnGreeting.Text = "Greeting";
            btnGreeting.UseVisualStyleBackColor = true;
            btnGreeting.Click += btnGreeting_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(514, 267);
            Controls.Add(btnGreeting);
            Controls.Add(txtEnterYourName);
            Controls.Add(lblEnterYourName);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Greeting App";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblEnterYourName;
        private System.Windows.Forms.TextBox txtEnterYourName;
        private System.Windows.Forms.Button btnGreeting;
    }
}