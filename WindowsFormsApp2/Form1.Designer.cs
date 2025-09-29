namespace WindowsFormsApp2
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.checkBox2 = new System.Windows.Forms.CheckBox();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
            this.txtara = new System.Windows.Forms.TextBox();
            this.txttelefongiriş = new System.Windows.Forms.TextBox();
            this.txtmailgiriş = new System.Windows.Forms.TextBox();
            this.txtsoyadgiriş = new System.Windows.Forms.TextBox();
            this.txtadgiriş = new System.Windows.Forms.TextBox();
            this.dg = new System.Windows.Forms.DataGridView();
            this.txtçikiş = new System.Windows.Forms.Label();
            this.txtgiriş = new System.Windows.Forms.Label();
            this.txtodatipi = new System.Windows.Forms.Label();
            this.txttelefon = new System.Windows.Forms.Label();
            this.txtmail = new System.Windows.Forms.Label();
            this.txtsoyad = new System.Windows.Forms.Label();
            this.txtad = new System.Windows.Forms.Label();
            this.btnara = new System.Windows.Forms.Button();
            this.btngüncelle = new System.Windows.Forms.Button();
            this.btnkaydet = new System.Windows.Forms.Button();
            this.btnsil = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dg)).BeginInit();
            this.SuspendLayout();
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(270, 12);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(246, 26);
            this.textBox1.TabIndex = 1;
            this.textBox1.Text = "OTEL REZERVASYON SİSTEMİ";
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.BackColor = System.Drawing.Color.MediumAquamarine;
            this.checkBox1.Location = new System.Drawing.Point(214, 187);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(124, 24);
            this.checkBox1.TabIndex = 7;
            this.checkBox1.Text = "TEK KİŞİLİK";
            this.checkBox1.UseVisualStyleBackColor = false;
            // 
            // checkBox2
            // 
            this.checkBox2.AutoSize = true;
            this.checkBox2.BackColor = System.Drawing.Color.MediumAquamarine;
            this.checkBox2.Location = new System.Drawing.Point(344, 187);
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.Size = new System.Drawing.Size(129, 24);
            this.checkBox2.TabIndex = 8;
            this.checkBox2.Text = "ÇİFT KİŞİLİK";
            this.checkBox2.UseVisualStyleBackColor = false;
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.CalendarMonthBackground = System.Drawing.SystemColors.MenuHighlight;
            this.dateTimePicker1.CalendarTitleBackColor = System.Drawing.SystemColors.Highlight;
            this.dateTimePicker1.CalendarTrailingForeColor = System.Drawing.SystemColors.ControlText;
            this.dateTimePicker1.Location = new System.Drawing.Point(214, 217);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(200, 26);
            this.dateTimePicker1.TabIndex = 12;
            // 
            // dateTimePicker2
            // 
            this.dateTimePicker2.CalendarMonthBackground = System.Drawing.SystemColors.MenuHighlight;
            this.dateTimePicker2.Location = new System.Drawing.Point(214, 255);
            this.dateTimePicker2.Name = "dateTimePicker2";
            this.dateTimePicker2.Size = new System.Drawing.Size(200, 26);
            this.dateTimePicker2.TabIndex = 13;
            // 
            // txtara
            // 
            this.txtara.Location = new System.Drawing.Point(99, 297);
            this.txtara.Name = "txtara";
            this.txtara.Size = new System.Drawing.Size(374, 26);
            this.txtara.TabIndex = 15;
            // 
            // txttelefongiriş
            // 
            this.txttelefongiriş.Location = new System.Drawing.Point(214, 153);
            this.txttelefongiriş.Name = "txttelefongiriş";
            this.txttelefongiriş.Size = new System.Drawing.Size(259, 26);
            this.txttelefongiriş.TabIndex = 19;
            // 
            // txtmailgiriş
            // 
            this.txtmailgiriş.Location = new System.Drawing.Point(214, 121);
            this.txtmailgiriş.Name = "txtmailgiriş";
            this.txtmailgiriş.Size = new System.Drawing.Size(259, 26);
            this.txtmailgiriş.TabIndex = 20;
            // 
            // txtsoyadgiriş
            // 
            this.txtsoyadgiriş.Location = new System.Drawing.Point(214, 89);
            this.txtsoyadgiriş.Name = "txtsoyadgiriş";
            this.txtsoyadgiriş.Size = new System.Drawing.Size(259, 26);
            this.txtsoyadgiriş.TabIndex = 21;
            // 
            // txtadgiriş
            // 
            this.txtadgiriş.Location = new System.Drawing.Point(214, 57);
            this.txtadgiriş.Name = "txtadgiriş";
            this.txtadgiriş.Size = new System.Drawing.Size(259, 26);
            this.txtadgiriş.TabIndex = 22;
            // 
            // dg
            // 
            this.dg.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dg.Location = new System.Drawing.Point(516, 61);
            this.dg.Name = "dg";
            this.dg.RowHeadersWidth = 62;
            this.dg.RowTemplate.Height = 28;
            this.dg.Size = new System.Drawing.Size(240, 150);
            this.dg.TabIndex = 23;
            // 
            // txtçikiş
            // 
            this.txtçikiş.AutoSize = true;
            this.txtçikiş.Location = new System.Drawing.Point(100, 260);
            this.txtçikiş.Name = "txtçikiş";
            this.txtçikiş.Size = new System.Drawing.Size(108, 20);
            this.txtçikiş.TabIndex = 24;
            this.txtçikiş.Text = "ÇIKIŞ TARİH:";
            // 
            // txtgiriş
            // 
            this.txtgiriş.AutoSize = true;
            this.txtgiriş.Location = new System.Drawing.Point(96, 223);
            this.txtgiriş.Name = "txtgiriş";
            this.txtgiriş.Size = new System.Drawing.Size(112, 20);
            this.txtgiriş.TabIndex = 25;
            this.txtgiriş.Text = "GİRİŞ TARİH:";
            // 
            // txtodatipi
            // 
            this.txtodatipi.AutoSize = true;
            this.txtodatipi.Location = new System.Drawing.Point(97, 187);
            this.txtodatipi.Name = "txtodatipi";
            this.txtodatipi.Size = new System.Drawing.Size(81, 20);
            this.txtodatipi.TabIndex = 26;
            this.txtodatipi.Text = "ODA TİPİ:";
            // 
            // txttelefon
            // 
            this.txttelefon.AutoSize = true;
            this.txttelefon.Location = new System.Drawing.Point(97, 156);
            this.txttelefon.Name = "txttelefon";
            this.txttelefon.Size = new System.Drawing.Size(86, 20);
            this.txttelefon.TabIndex = 27;
            this.txttelefon.Text = "TELEFON:";
            // 
            // txtmail
            // 
            this.txtmail.AutoSize = true;
            this.txtmail.Location = new System.Drawing.Point(97, 124);
            this.txtmail.Name = "txtmail";
            this.txtmail.Size = new System.Drawing.Size(51, 20);
            this.txtmail.TabIndex = 28;
            this.txtmail.Text = "MAİL:";
            // 
            // txtsoyad
            // 
            this.txtsoyad.AutoSize = true;
            this.txtsoyad.Location = new System.Drawing.Point(97, 89);
            this.txtsoyad.Name = "txtsoyad";
            this.txtsoyad.Size = new System.Drawing.Size(70, 20);
            this.txtsoyad.TabIndex = 29;
            this.txtsoyad.Text = "SOYAD:";
            // 
            // txtad
            // 
            this.txtad.AutoSize = true;
            this.txtad.Location = new System.Drawing.Point(97, 57);
            this.txtad.Name = "txtad";
            this.txtad.Size = new System.Drawing.Size(36, 20);
            this.txtad.TabIndex = 30;
            this.txtad.Text = "AD:";
            // 
            // btnara
            // 
            this.btnara.Location = new System.Drawing.Point(479, 300);
            this.btnara.Name = "btnara";
            this.btnara.Size = new System.Drawing.Size(56, 23);
            this.btnara.TabIndex = 31;
            this.btnara.Text = "ARA";
            this.btnara.UseVisualStyleBackColor = true;
            this.btnara.Click += new System.EventHandler(this.btnara_Click);
            // 
            // btngüncelle
            // 
            this.btngüncelle.Location = new System.Drawing.Point(541, 297);
            this.btngüncelle.Name = "btngüncelle";
            this.btngüncelle.Size = new System.Drawing.Size(92, 26);
            this.btngüncelle.TabIndex = 32;
            this.btngüncelle.Text = "güncelle";
            this.btngüncelle.UseVisualStyleBackColor = true;
            this.btngüncelle.Click += new System.EventHandler(this.btngüncelle_Click);
            // 
            // btnkaydet
            // 
            this.btnkaydet.Location = new System.Drawing.Point(639, 297);
            this.btnkaydet.Name = "btnkaydet";
            this.btnkaydet.Size = new System.Drawing.Size(67, 26);
            this.btnkaydet.TabIndex = 33;
            this.btnkaydet.Text = "kaydet";
            this.btnkaydet.UseVisualStyleBackColor = true;
            this.btnkaydet.Click += new System.EventHandler(this.btnkaydet_Click);
            // 
            // btnsil
            // 
            this.btnsil.Location = new System.Drawing.Point(712, 297);
            this.btnsil.Name = "btnsil";
            this.btnsil.Size = new System.Drawing.Size(76, 26);
            this.btnsil.TabIndex = 34;
            this.btnsil.Text = "sil";
            this.btnsil.UseVisualStyleBackColor = true;
            this.btnsil.Click += new System.EventHandler(this.btnsil_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnsil);
            this.Controls.Add(this.btnkaydet);
            this.Controls.Add(this.btngüncelle);
            this.Controls.Add(this.btnara);
            this.Controls.Add(this.txtad);
            this.Controls.Add(this.txtsoyad);
            this.Controls.Add(this.txtmail);
            this.Controls.Add(this.txttelefon);
            this.Controls.Add(this.txtodatipi);
            this.Controls.Add(this.txtgiriş);
            this.Controls.Add(this.txtçikiş);
            this.Controls.Add(this.dg);
            this.Controls.Add(this.txtadgiriş);
            this.Controls.Add(this.txtsoyadgiriş);
            this.Controls.Add(this.txtmailgiriş);
            this.Controls.Add(this.txttelefongiriş);
            this.Controls.Add(this.txtara);
            this.Controls.Add(this.dateTimePicker2);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.checkBox2);
            this.Controls.Add(this.checkBox1);
            this.Controls.Add(this.textBox1);
            this.Name = "Form1";
            this.Text = "KUZEYYELİOTOMASYON";
            ((System.ComponentModel.ISupportInitialize)(this.dg)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.CheckBox checkBox2;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.DateTimePicker dateTimePicker2;
        private System.Windows.Forms.TextBox txtara;
        private System.Windows.Forms.TextBox txttelefongiriş;
        private System.Windows.Forms.TextBox txtmailgiriş;
        private System.Windows.Forms.TextBox txtsoyadgiriş;
        private System.Windows.Forms.TextBox txtadgiriş;
        private System.Windows.Forms.DataGridView dg;
        private System.Windows.Forms.Label txtçikiş;
        private System.Windows.Forms.Label txtgiriş;
        private System.Windows.Forms.Label txtodatipi;
        private System.Windows.Forms.Label txttelefon;
        private System.Windows.Forms.Label txtmail;
        private System.Windows.Forms.Label txtsoyad;
        private System.Windows.Forms.Label txtad;
        private System.Windows.Forms.Button btnara;
        private System.Windows.Forms.Button btngüncelle;
        private System.Windows.Forms.Button btnkaydet;
        private System.Windows.Forms.Button btnsil;
    }
}

