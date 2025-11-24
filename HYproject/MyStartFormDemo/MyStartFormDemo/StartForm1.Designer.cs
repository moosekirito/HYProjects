namespace MyStartFormDemo
{
    partial class StartForm1
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.btnLoadExcel = new System.Windows.Forms.Button();
            this.gvExcel = new System.Windows.Forms.DataGridView();
            this.cmbColKey = new System.Windows.Forms.ComboBox();
            this.cmbColCheck = new System.Windows.Forms.ComboBox();
            this.btnMatch = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gvExcel)).BeginInit();
            this.SuspendLayout();
            // 
            // btnLoadExcel
            // 
            this.btnLoadExcel.Location = new System.Drawing.Point(38, 13);
            this.btnLoadExcel.Name = "btnLoadExcel";
            this.btnLoadExcel.Size = new System.Drawing.Size(178, 46);
            this.btnLoadExcel.TabIndex = 0;
            this.btnLoadExcel.Text = "匯入excel";
            this.btnLoadExcel.UseVisualStyleBackColor = true;
            this.btnLoadExcel.Click += new System.EventHandler(this.btnLoadExcel_Click);
            // 
            // gvExcel
            // 
            this.gvExcel.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvExcel.Location = new System.Drawing.Point(13, 73);
            this.gvExcel.Name = "gvExcel";
            this.gvExcel.RowHeadersWidth = 51;
            this.gvExcel.RowTemplate.Height = 27;
            this.gvExcel.Size = new System.Drawing.Size(759, 349);
            this.gvExcel.TabIndex = 1;
            // 
            // cmbColKey
            // 
            this.cmbColKey.FormattingEnabled = true;
            this.cmbColKey.Location = new System.Drawing.Point(273, 36);
            this.cmbColKey.Name = "cmbColKey";
            this.cmbColKey.Size = new System.Drawing.Size(121, 23);
            this.cmbColKey.TabIndex = 2;
            // 
            // cmbColCheck
            // 
            this.cmbColCheck.FormattingEnabled = true;
            this.cmbColCheck.Location = new System.Drawing.Point(411, 36);
            this.cmbColCheck.Name = "cmbColCheck";
            this.cmbColCheck.Size = new System.Drawing.Size(121, 23);
            this.cmbColCheck.TabIndex = 3;
            // 
            // btnMatch
            // 
            this.btnMatch.Location = new System.Drawing.Point(594, 12);
            this.btnMatch.Name = "btnMatch";
            this.btnMatch.Size = new System.Drawing.Size(178, 47);
            this.btnMatch.TabIndex = 4;
            this.btnMatch.Text = "核對";
            this.btnMatch.UseVisualStyleBackColor = true;
            this.btnMatch.Click += new System.EventHandler(this.btnMatch_Click);
            // 
            // StartForm1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnMatch);
            this.Controls.Add(this.cmbColCheck);
            this.Controls.Add(this.cmbColKey);
            this.Controls.Add(this.gvExcel);
            this.Controls.Add(this.btnLoadExcel);
            this.Name = "StartForm1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.StartForm1_load);
            ((System.ComponentModel.ISupportInitialize)(this.gvExcel)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnLoadExcel;
        private System.Windows.Forms.DataGridView gvExcel;
        private System.Windows.Forms.ComboBox cmbColKey;
        private System.Windows.Forms.ComboBox cmbColCheck;
        private System.Windows.Forms.Button btnMatch;
    }
}

