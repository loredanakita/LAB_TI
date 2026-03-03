namespace lab1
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
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            btnReadFile = new Button();
            text2 = new TextBox();
            label4 = new Label();
            text1 = new TextBox();
            label3 = new Label();
            btnSaveFile = new Button();
            btnClear = new Button();
            btnDecode = new Button();
            btnEncode = new Button();
            keyText = new TextBox();
            label2 = new Label();
            label1 = new Label();
            tabPage2 = new TabPage();
            btnReadFileVic = new Button();
            text2_2 = new TextBox();
            label5 = new Label();
            text1_2 = new TextBox();
            label6 = new Label();
            btnSaveFileVic = new Button();
            btnClearVic = new Button();
            btnDecodeVic = new Button();
            btnEncodeVic = new Button();
            key_2 = new TextBox();
            label7 = new Label();
            label8 = new Label();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(989, 528);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.Lavender;
            tabPage1.Controls.Add(btnReadFile);
            tabPage1.Controls.Add(text2);
            tabPage1.Controls.Add(label4);
            tabPage1.Controls.Add(text1);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(btnSaveFile);
            tabPage1.Controls.Add(btnClear);
            tabPage1.Controls.Add(btnDecode);
            tabPage1.Controls.Add(btnEncode);
            tabPage1.Controls.Add(keyText);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(label1);
            tabPage1.Location = new Point(4, 34);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(981, 490);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Железнодорожная изгородь";
            // 
            // btnReadFile
            // 
            btnReadFile.FlatAppearance.BorderColor = Color.LavenderBlush;
            btnReadFile.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnReadFile.Location = new Point(750, 122);
            btnReadFile.Name = "btnReadFile";
            btnReadFile.Size = new Size(200, 95);
            btnReadFile.TabIndex = 15;
            btnReadFile.Text = "Прочитать из файла";
            btnReadFile.UseVisualStyleBackColor = true;
            // 
            // text2
            // 
            text2.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 204);
            text2.Location = new Point(27, 293);
            text2.Multiline = true;
            text2.Name = "text2";
            text2.ScrollBars = ScrollBars.Vertical;
            text2.Size = new Size(685, 31);
            text2.TabIndex = 14;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label4.Location = new Point(27, 260);
            label4.Name = "label4";
            label4.Size = new Size(224, 30);
            label4.TabIndex = 13;
            label4.Text = "Получившийся текст";
            // 
            // text1
            // 
            text1.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 204);
            text1.Location = new Point(27, 208);
            text1.Multiline = true;
            text1.Name = "text1";
            text1.ScrollBars = ScrollBars.Vertical;
            text1.Size = new Size(685, 31);
            text1.TabIndex = 12;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label3.Location = new Point(27, 175);
            label3.Name = "label3";
            label3.Size = new Size(173, 30);
            label3.TabIndex = 11;
            label3.Text = "Исходный текст";
            // 
            // btnSaveFile
            // 
            btnSaveFile.FlatAppearance.BorderColor = Color.LavenderBlush;
            btnSaveFile.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnSaveFile.Location = new Point(750, 235);
            btnSaveFile.Name = "btnSaveFile";
            btnSaveFile.Size = new Size(200, 95);
            btnSaveFile.TabIndex = 10;
            btnSaveFile.Text = "Сохранить в файл";
            btnSaveFile.UseVisualStyleBackColor = true;
            btnSaveFile.Click += btnSaveFile_Click_1;
            // 
            // btnClear
            // 
            btnClear.FlatAppearance.BorderColor = Color.LavenderBlush;
            btnClear.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnClear.Location = new Point(266, 391);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(200, 60);
            btnClear.TabIndex = 9;
            btnClear.Text = "Очистить";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnDecode
            // 
            btnDecode.FlatAppearance.BorderColor = Color.LavenderBlush;
            btnDecode.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnDecode.Location = new Point(510, 391);
            btnDecode.Name = "btnDecode";
            btnDecode.Size = new Size(200, 60);
            btnDecode.TabIndex = 8;
            btnDecode.Text = "Расшифровать";
            btnDecode.UseVisualStyleBackColor = true;
            btnDecode.Click += btnDecode_Click;
            // 
            // btnEncode
            // 
            btnEncode.FlatAppearance.BorderColor = Color.LavenderBlush;
            btnEncode.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnEncode.Location = new Point(27, 391);
            btnEncode.Name = "btnEncode";
            btnEncode.Size = new Size(200, 60);
            btnEncode.TabIndex = 7;
            btnEncode.Text = "Зашифровать";
            btnEncode.UseVisualStyleBackColor = true;
            btnEncode.Click += btnEncode_Click;
            // 
            // keyText
            // 
            keyText.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 204);
            keyText.Location = new Point(27, 122);
            keyText.Multiline = true;
            keyText.Name = "keyText";
            keyText.ScrollBars = ScrollBars.Vertical;
            keyText.Size = new Size(685, 31);
            keyText.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label2.Location = new Point(27, 89);
            label2.Name = "label2";
            label2.Size = new Size(68, 30);
            label2.TabIndex = 1;
            label2.Text = "Ключ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.FlatStyle = FlatStyle.Popup;
            label1.Font = new Font("Segoe UI Emoji", 14F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(27, 38);
            label1.Name = "label1";
            label1.Size = new Size(618, 37);
            label1.TabIndex = 0;
            label1.Text = "Метод «железнодорожной изгороди» (рус)";
            // 
            // tabPage2
            // 
            tabPage2.BackColor = Color.Lavender;
            tabPage2.Controls.Add(btnReadFileVic);
            tabPage2.Controls.Add(text2_2);
            tabPage2.Controls.Add(label5);
            tabPage2.Controls.Add(text1_2);
            tabPage2.Controls.Add(label6);
            tabPage2.Controls.Add(btnSaveFileVic);
            tabPage2.Controls.Add(btnClearVic);
            tabPage2.Controls.Add(btnDecodeVic);
            tabPage2.Controls.Add(btnEncodeVic);
            tabPage2.Controls.Add(key_2);
            tabPage2.Controls.Add(label7);
            tabPage2.Controls.Add(label8);
            tabPage2.Location = new Point(4, 34);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(981, 490);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Алгоритм Виженера";
            // 
            // btnReadFileVic
            // 
            btnReadFileVic.FlatAppearance.BorderColor = Color.LavenderBlush;
            btnReadFileVic.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnReadFileVic.Location = new Point(752, 123);
            btnReadFileVic.Name = "btnReadFileVic";
            btnReadFileVic.Size = new Size(200, 95);
            btnReadFileVic.TabIndex = 27;
            btnReadFileVic.Text = "Прочитать из файла";
            btnReadFileVic.UseVisualStyleBackColor = true;
            btnReadFileVic.Click += btnReadFileVic_Click;
            // 
            // text2_2
            // 
            text2_2.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 204);
            text2_2.Location = new Point(29, 294);
            text2_2.Multiline = true;
            text2_2.Name = "text2_2";
            text2_2.ScrollBars = ScrollBars.Vertical;
            text2_2.Size = new Size(685, 31);
            text2_2.TabIndex = 26;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label5.Location = new Point(29, 261);
            label5.Name = "label5";
            label5.Size = new Size(224, 30);
            label5.TabIndex = 25;
            label5.Text = "Получившийся текст";
            // 
            // text1_2
            // 
            text1_2.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 204);
            text1_2.Location = new Point(29, 209);
            text1_2.Multiline = true;
            text1_2.Name = "text1_2";
            text1_2.ScrollBars = ScrollBars.Vertical;
            text1_2.Size = new Size(685, 31);
            text1_2.TabIndex = 24;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label6.Location = new Point(29, 176);
            label6.Name = "label6";
            label6.Size = new Size(173, 30);
            label6.TabIndex = 23;
            label6.Text = "Исходный текст";
            // 
            // btnSaveFileVic
            // 
            btnSaveFileVic.FlatAppearance.BorderColor = Color.LavenderBlush;
            btnSaveFileVic.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnSaveFileVic.Location = new Point(752, 236);
            btnSaveFileVic.Name = "btnSaveFileVic";
            btnSaveFileVic.Size = new Size(200, 95);
            btnSaveFileVic.TabIndex = 22;
            btnSaveFileVic.Text = "Сохранить в файл";
            btnSaveFileVic.UseVisualStyleBackColor = true;
            btnSaveFileVic.Click += btnSaveFileVic_Click;
            // 
            // btnClearVic
            // 
            btnClearVic.FlatAppearance.BorderColor = Color.LavenderBlush;
            btnClearVic.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnClearVic.Location = new Point(268, 392);
            btnClearVic.Name = "btnClearVic";
            btnClearVic.Size = new Size(200, 60);
            btnClearVic.TabIndex = 21;
            btnClearVic.Text = "Очистить";
            btnClearVic.UseVisualStyleBackColor = true;
            btnClearVic.Click += btnClearVic_Click;
            // 
            // btnDecodeVic
            // 
            btnDecodeVic.FlatAppearance.BorderColor = Color.LavenderBlush;
            btnDecodeVic.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnDecodeVic.Location = new Point(512, 392);
            btnDecodeVic.Name = "btnDecodeVic";
            btnDecodeVic.Size = new Size(200, 60);
            btnDecodeVic.TabIndex = 20;
            btnDecodeVic.Text = "Расшифровать";
            btnDecodeVic.UseVisualStyleBackColor = true;
            btnDecodeVic.Click += btnDecodeVic_Click;
            // 
            // btnEncodeVic
            // 
            btnEncodeVic.FlatAppearance.BorderColor = Color.LavenderBlush;
            btnEncodeVic.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnEncodeVic.Location = new Point(29, 392);
            btnEncodeVic.Name = "btnEncodeVic";
            btnEncodeVic.Size = new Size(200, 60);
            btnEncodeVic.TabIndex = 19;
            btnEncodeVic.Text = "Зашифровать";
            btnEncodeVic.UseVisualStyleBackColor = true;
            btnEncodeVic.Click += btnEncodeVic_Click;
            // 
            // key_2
            // 
            key_2.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 204);
            key_2.Location = new Point(29, 123);
            key_2.Multiline = true;
            key_2.Name = "key_2";
            key_2.ScrollBars = ScrollBars.Vertical;
            key_2.Size = new Size(685, 31);
            key_2.TabIndex = 18;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label7.Location = new Point(29, 90);
            label7.Name = "label7";
            label7.Size = new Size(68, 30);
            label7.TabIndex = 17;
            label7.Text = "Ключ";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.FlatStyle = FlatStyle.Popup;
            label8.Font = new Font("Segoe UI Emoji", 14F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label8.Location = new Point(29, 39);
            label8.Name = "label8";
            label8.Size = new Size(747, 37);
            label8.TabIndex = 16;
            label8.Text = "Алгоритм Виженера с прогрессивным ключом (рус)";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 532);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Шифратор / Дешифратор";
            Load += Form1_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private Label label1;
        private TabPage tabPage2;
        private TextBox keyText;
        private Label label2;
        private Button btnReadFile;
        private TextBox text2;
        private Label label4;
        private TextBox text1;
        private Label label3;
        private Button btnSaveFile;
        private Button btnClear;
        private Button btnDecode;
        private Button btnEncode;
        private Button btnReadFileVic;
        private TextBox text2_2;
        private Label label5;
        private TextBox text1_2;
        private Label label6;
        private Button btnSaveFileVic;
        private Button btnClearVic;
        private Button btnDecodeVic;
        private Button btnEncodeVic;
        private TextBox key_2;
        private Label label7;
        private Label label8;
    }
}
