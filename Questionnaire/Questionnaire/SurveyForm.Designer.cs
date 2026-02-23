namespace WindowsFormsApp2
{
    partial class SurveyForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 

        private void InitializeComponent()
        {
            this.sendButton = new System.Windows.Forms.Button();
            this.clearButton = new System.Windows.Forms.Button();
            this.labelQuestion1 = new System.Windows.Forms.Label();
            this.labelQuestion2 = new System.Windows.Forms.Label();
            this.labelQuestion3 = new System.Windows.Forms.Label();
            this.question1tb = new System.Windows.Forms.TextBox();
            this.question2tb = new System.Windows.Forms.TextBox();
            this.question3tb = new System.Windows.Forms.TextBox();
            this.eraseButton1 = new System.Windows.Forms.Button();
            this.eraseButton2 = new System.Windows.Forms.Button();
            this.eraseButton3 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // sendButton
            // 
            this.sendButton.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.sendButton.BackColor = System.Drawing.Color.Lime;
            this.sendButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.sendButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sendButton.Location = new System.Drawing.Point(363, 385);
            this.sendButton.Name = "sendButton";
            this.sendButton.Size = new System.Drawing.Size(188, 53);
            this.sendButton.TabIndex = 14;
            this.sendButton.Text = "Надіслати";
            this.sendButton.UseVisualStyleBackColor = false;
            this.sendButton.Click += new System.EventHandler(this.sendButton_Click);
            // 
            // clearButton
            // 
            this.clearButton.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.clearButton.Enabled = false;
            this.clearButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.clearButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.clearButton.Location = new System.Drawing.Point(45, 390);
            this.clearButton.Name = "clearButton";
            this.clearButton.Size = new System.Drawing.Size(147, 43);
            this.clearButton.TabIndex = 15;
            this.clearButton.Text = "Очистити";
            this.clearButton.UseVisualStyleBackColor = true;
            this.clearButton.Click += new System.EventHandler(this.clearButton_Click);
            // 
            // labelQuestion1
            // 
            this.labelQuestion1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.labelQuestion1.AutoSize = true;
            this.labelQuestion1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelQuestion1.Location = new System.Drawing.Point(40, 67);
            this.labelQuestion1.Name = "labelQuestion1";
            this.labelQuestion1.Size = new System.Drawing.Size(348, 29);
            this.labelQuestion1.TabIndex = 5;
            this.labelQuestion1.Text = "Ваш улюблений жанр музики";
            // 
            // labelQuestion2
            // 
            this.labelQuestion2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.labelQuestion2.AutoSize = true;
            this.labelQuestion2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelQuestion2.Location = new System.Drawing.Point(40, 163);
            this.labelQuestion2.Name = "labelQuestion2";
            this.labelQuestion2.Size = new System.Drawing.Size(327, 29);
            this.labelQuestion2.TabIndex = 6;
            this.labelQuestion2.Text = "Місяць вашого народження";
            // 
            // labelQuestion3
            // 
            this.labelQuestion3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.labelQuestion3.AutoSize = true;
            this.labelQuestion3.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelQuestion3.Location = new System.Drawing.Point(40, 264);
            this.labelQuestion3.Name = "labelQuestion3";
            this.labelQuestion3.Size = new System.Drawing.Size(271, 29);
            this.labelQuestion3.TabIndex = 7;
            this.labelQuestion3.Text = "Ваша улюблена фраза";
            // 
            // question1tb
            // 
            this.question1tb.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.question1tb.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.question1tb.Location = new System.Drawing.Point(45, 99);
            this.question1tb.Name = "question1tb";
            this.question1tb.Size = new System.Drawing.Size(465, 41);
            this.question1tb.TabIndex = 8;
            this.question1tb.TextChanged += new System.EventHandler(this.question1_TextChanged);
            // 
            // question2tb
            // 
            this.question2tb.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.question2tb.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.question2tb.Location = new System.Drawing.Point(45, 195);
            this.question2tb.Name = "question2tb";
            this.question2tb.Size = new System.Drawing.Size(465, 41);
            this.question2tb.TabIndex = 10;
            this.question2tb.TextChanged += new System.EventHandler(this.question2_TextChanged);
            // 
            // question3tb
            // 
            this.question3tb.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.question3tb.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.question3tb.Location = new System.Drawing.Point(45, 296);
            this.question3tb.Name = "question3tb";
            this.question3tb.Size = new System.Drawing.Size(465, 41);
            this.question3tb.TabIndex = 12;
            this.question3tb.TextChanged += new System.EventHandler(this.question3_TextChanged);
            // 
            // eraseButton1
            // 
            this.eraseButton1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.eraseButton1.Enabled = false;
            this.eraseButton1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.eraseButton1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.eraseButton1.Location = new System.Drawing.Point(516, 99);
            this.eraseButton1.Name = "eraseButton1";
            this.eraseButton1.Size = new System.Drawing.Size(35, 41);
            this.eraseButton1.TabIndex = 9;
            this.eraseButton1.Text = "х";
            this.eraseButton1.UseCompatibleTextRendering = true;
            this.eraseButton1.UseVisualStyleBackColor = true;
            this.eraseButton1.Click += new System.EventHandler(this.eraseButton1_Click);
            // 
            // eraseButton2
            // 
            this.eraseButton2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.eraseButton2.Enabled = false;
            this.eraseButton2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.eraseButton2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.eraseButton2.Location = new System.Drawing.Point(516, 195);
            this.eraseButton2.Name = "eraseButton2";
            this.eraseButton2.Size = new System.Drawing.Size(35, 41);
            this.eraseButton2.TabIndex = 11;
            this.eraseButton2.Text = "х";
            this.eraseButton2.UseCompatibleTextRendering = true;
            this.eraseButton2.UseVisualStyleBackColor = true;
            this.eraseButton2.Click += new System.EventHandler(this.eraseButton2_Click);
            // 
            // eraseButton3
            // 
            this.eraseButton3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.eraseButton3.Enabled = false;
            this.eraseButton3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.eraseButton3.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.eraseButton3.Location = new System.Drawing.Point(516, 296);
            this.eraseButton3.Name = "eraseButton3";
            this.eraseButton3.Size = new System.Drawing.Size(35, 41);
            this.eraseButton3.TabIndex = 13;
            this.eraseButton3.Text = "х";
            this.eraseButton3.UseCompatibleTextRendering = true;
            this.eraseButton3.UseVisualStyleBackColor = true;
            this.eraseButton3.Click += new System.EventHandler(this.eraseButton3_Click);
            // 
            // SurveyForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(589, 484);
            this.Controls.Add(this.eraseButton3);
            this.Controls.Add(this.eraseButton2);
            this.Controls.Add(this.eraseButton1);
            this.Controls.Add(this.question3tb);
            this.Controls.Add(this.question2tb);
            this.Controls.Add(this.question1tb);
            this.Controls.Add(this.labelQuestion3);
            this.Controls.Add(this.labelQuestion2);
            this.Controls.Add(this.labelQuestion1);
            this.Controls.Add(this.clearButton);
            this.Controls.Add(this.sendButton);
            this.Name = "SurveyForm";
            this.Text = "Опитувальник";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button sendButton;
        private System.Windows.Forms.Button clearButton;
        private System.Windows.Forms.Label labelQuestion1;
        private System.Windows.Forms.Label labelQuestion2;
        private System.Windows.Forms.Label labelQuestion3;
        private System.Windows.Forms.TextBox question1tb;
        private System.Windows.Forms.TextBox question2tb;
        private System.Windows.Forms.TextBox question3tb;
        private System.Windows.Forms.Button eraseButton1;
        private System.Windows.Forms.Button eraseButton2;
        private System.Windows.Forms.Button eraseButton3;
    }
}

