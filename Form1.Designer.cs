namespace Translator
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
            sourceTextBox = new RichTextBox();
            translatedTextBox = new RichTextBox();
            statusLabel = new Label();
            translateButton = new Button();
            translateLang = new ComboBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            sourceLang = new ComboBox();
            label5 = new Label();
            SuspendLayout();
            // 
            // sourceTextBox
            // 
            sourceTextBox.Location = new Point(114, 12);
            sourceTextBox.Name = "sourceTextBox";
            sourceTextBox.Size = new Size(674, 196);
            sourceTextBox.TabIndex = 0;
            sourceTextBox.Text = "";
            // 
            // translatedTextBox
            // 
            translatedTextBox.Location = new Point(114, 214);
            translatedTextBox.Name = "translatedTextBox";
            translatedTextBox.ReadOnly = true;
            translatedTextBox.Size = new Size(674, 224);
            translatedTextBox.TabIndex = 1;
            translatedTextBox.Text = "";
            // 
            // statusLabel
            // 
            statusLabel.AutoSize = true;
            statusLabel.Location = new Point(12, 399);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(50, 15);
            statusLabel.TabIndex = 2;
            statusLabel.Text = "Durum :";
            // 
            // translateButton
            // 
            translateButton.Location = new Point(12, 373);
            translateButton.Name = "translateButton";
            translateButton.Size = new Size(75, 23);
            translateButton.TabIndex = 3;
            translateButton.Text = "Çevir";
            translateButton.UseVisualStyleBackColor = true;
            translateButton.Click += translateButton_Click;
            // 
            // translateLang
            // 
            translateLang.FormattingEnabled = true;
            translateLang.Items.AddRange(new object[] { "Almanca", "Fransızca", "İngilizce", "İtalyanca", "Lehçe", "Türkçe" });
            translateLang.Location = new Point(8, 344);
            translateLang.Name = "translateLang";
            translateLang.Size = new Size(100, 23);
            translateLang.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(67, 15);
            label2.Name = "label2";
            label2.Size = new Size(41, 15);
            label2.TabIndex = 5;
            label2.Text = "Metin:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(67, 217);
            label3.Name = "label3";
            label3.Size = new Size(46, 15);
            label3.TabIndex = 6;
            label3.Text = "Çeviri : ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 326);
            label4.Name = "label4";
            label4.Size = new Size(90, 15);
            label4.TabIndex = 7;
            label4.Text = "Çevirilecek Dil : ";
            // 
            // sourceLang
            // 
            sourceLang.FormattingEnabled = true;
            sourceLang.Items.AddRange(new object[] { "Almanca", "Fransızca", "İngilizce", "İtalyanca", "Lehçe", "Türkçe" });
            sourceLang.Location = new Point(8, 285);
            sourceLang.Name = "sourceLang";
            sourceLang.Size = new Size(100, 23);
            sourceLang.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(20, 267);
            label5.Name = "label5";
            label5.Size = new Size(67, 15);
            label5.TabIndex = 9;
            label5.Text = "Metin Dili : ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label5);
            Controls.Add(sourceLang);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(translateLang);
            Controls.Add(translateButton);
            Controls.Add(statusLabel);
            Controls.Add(translatedTextBox);
            Controls.Add(sourceTextBox);
            Name = "Form1";
            Text = "Translator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox sourceTextBox;
        private RichTextBox translatedTextBox;
        private Label statusLabel;
        private Button translateButton;
        private ComboBox translateLang;
        private Label label2;
        private Label label3;
        private Label label4;
        private ComboBox sourceLang;
        private Label label5;
    }
}
