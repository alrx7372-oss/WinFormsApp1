namespace WinFormsApp1
{
    partial class Form1
    {
      
        private System.ComponentModel.IContainer components = null;

        
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удалён; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows


        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pictureBox1 = new PictureBox();
            btnLoadImage = new Button();
            txtMessage = new TextBox();
            btnHide = new Button();
            btnExtract = new Button();
            txtExtracted = new TextBox();
            label1 = new Label();
            label2 = new Label();
            toolTip1 = new ToolTip(components);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Location = new Point(26, 33);
            pictureBox1.Margin = new Padding(3, 4, 3, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(286, 356);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // btnLoadImage
            // 
            btnLoadImage.Location = new Point(12, 398);
            btnLoadImage.Margin = new Padding(3, 4, 3, 4);
            btnLoadImage.Name = "btnLoadImage";
            btnLoadImage.Size = new Size(300, 38);
            btnLoadImage.TabIndex = 1;
            btnLoadImage.Text = "Загрузить картинку";
            btnLoadImage.UseVisualStyleBackColor = true;
            btnLoadImage.Click += btnLoadImage_Click;
            // 
            // txtMessage
            // 
            txtMessage.Location = new Point(534, 33);
            txtMessage.Margin = new Padding(3, 4, 3, 4);
            txtMessage.Multiline = true;
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(300, 99);
            txtMessage.TabIndex = 2;
            // 
            // btnHide
            // 
            btnHide.Location = new Point(534, 140);
            btnHide.Margin = new Padding(3, 4, 3, 4);
            btnHide.Name = "btnHide";
            btnHide.Size = new Size(300, 38);
            btnHide.TabIndex = 3;
            btnHide.Text = "Спрятать сообщение";
            btnHide.UseVisualStyleBackColor = true;
            btnHide.Click += btnHide_Click;
            // 
            // btnExtract
            // 
            btnExtract.Location = new Point(534, 397);
            btnExtract.Margin = new Padding(3, 4, 3, 4);
            btnExtract.Name = "btnExtract";
            btnExtract.Size = new Size(300, 38);
            btnExtract.TabIndex = 4;
            btnExtract.Text = "Извлечь сообщение";
            btnExtract.UseVisualStyleBackColor = true;
            btnExtract.Click += btnExtract_Click;
            // 
            // txtExtracted
            // 
            txtExtracted.Location = new Point(534, 315);
            txtExtracted.Margin = new Padding(3, 4, 3, 4);
            txtExtracted.Multiline = true;
            txtExtracted.Name = "txtExtracted";
            txtExtracted.ReadOnly = true;
            txtExtracted.Size = new Size(300, 74);
            txtExtracted.TabIndex = 5;
            // 
            // label1
            // 
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(100, 29);
            label1.TabIndex = 1;
            // 
            // label2
            // 
            label2.Location = new Point(0, 0);
            label2.Name = "label2";
            label2.Size = new Size(100, 29);
            label2.TabIndex = 0;
            // 
            // toolTip1
            // 
            toolTip1.Popup += toolTip1_Popup;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(846, 603);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtExtracted);
            Controls.Add(btnExtract);
            Controls.Add(btnHide);
            Controls.Add(txtMessage);
            Controls.Add(btnLoadImage);
            Controls.Add(pictureBox1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Стеганография";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnLoadImage;
        private System.Windows.Forms.TextBox txtMessage;
        private System.Windows.Forms.Button btnHide;
        private System.Windows.Forms.Button btnExtract;
        private System.Windows.Forms.TextBox txtExtracted;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private ToolTip toolTip1;
    }
}
