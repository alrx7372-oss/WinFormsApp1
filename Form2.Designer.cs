namespace WinFormsApp1
{
    partial class Form2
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
            TextBoxTwoForm = new TextBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // TextBoxTwoForm
            // 
            TextBoxTwoForm.Enabled = false;
            TextBoxTwoForm.Location = new Point(236, 26);
            TextBoxTwoForm.Name = "TextBoxTwoForm";
            TextBoxTwoForm.ReadOnly = true;
            TextBoxTwoForm.Size = new Size(125, 27);
            TextBoxTwoForm.TabIndex = 0;
            TextBoxTwoForm.TextChanged += TextBoxTwoForm_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(4, 29);
            label1.Name = "label1";
            label1.Size = new Size(226, 20);
            label1.TabIndex = 1;
            label1.Text = "Найденно скрытых символов:  ";
            label1.Click += label1_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(394, 84);
            Controls.Add(label1);
            Controls.Add(TextBoxTwoForm);
            Name = "Form2";
            Text = "Form2";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox TextBoxTwoForm;
        private Label label1;
    }
}