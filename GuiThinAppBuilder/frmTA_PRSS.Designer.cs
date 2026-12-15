namespace GuiThinAppBuilder
{
    partial class frmTA_PRSS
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
            this.ckbTA_VirtIE6EntryPoint = new System.Windows.Forms.CheckBox();
            this.ckbTA_DirectoryIsolationMode = new System.Windows.Forms.CheckBox();
            this.lblAI_TAFSS_AlphaRcMessage = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnTA_BuildStart = new System.Windows.Forms.Button();
            this.ltvTaCapSelectVer = new System.Windows.Forms.ListView();
            this.txtLastCapVerUsed = new System.Windows.Forms.TextBox();
            this.Label1 = new System.Windows.Forms.Label();
            this.lblProjectName = new System.Windows.Forms.Label();
            this.Label2 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // ckbTA_VirtIE6EntryPoint
            // 
            this.ckbTA_VirtIE6EntryPoint.AutoSize = true;
            this.ckbTA_VirtIE6EntryPoint.Location = new System.Drawing.Point(28, 538);
            this.ckbTA_VirtIE6EntryPoint.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ckbTA_VirtIE6EntryPoint.Name = "ckbTA_VirtIE6EntryPoint";
            this.ckbTA_VirtIE6EntryPoint.Size = new System.Drawing.Size(260, 21);
            this.ckbTA_VirtIE6EntryPoint.TabIndex = 29;
            this.ckbTA_VirtIE6EntryPoint.Text = "Include full IE6 virtualized entry point";
            this.ckbTA_VirtIE6EntryPoint.UseVisualStyleBackColor = true;
            // 
            // ckbTA_DirectoryIsolationMode
            // 
            this.ckbTA_DirectoryIsolationMode.AutoSize = true;
            this.ckbTA_DirectoryIsolationMode.Location = new System.Drawing.Point(28, 510);
            this.ckbTA_DirectoryIsolationMode.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ckbTA_DirectoryIsolationMode.Name = "ckbTA_DirectoryIsolationMode";
            this.ckbTA_DirectoryIsolationMode.Size = new System.Drawing.Size(333, 21);
            this.ckbTA_DirectoryIsolationMode.TabIndex = 26;
            this.ckbTA_DirectoryIsolationMode.Text = "Enable WriteCopy Mode (Default-Merged Mode)";
            this.ckbTA_DirectoryIsolationMode.UseVisualStyleBackColor = true;
            // 
            // lblAI_TAFSS_AlphaRcMessage
            // 
            this.lblAI_TAFSS_AlphaRcMessage.AutoSize = true;
            this.lblAI_TAFSS_AlphaRcMessage.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAI_TAFSS_AlphaRcMessage.ForeColor = System.Drawing.Color.Red;
            this.lblAI_TAFSS_AlphaRcMessage.Location = new System.Drawing.Point(24, 47);
            this.lblAI_TAFSS_AlphaRcMessage.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAI_TAFSS_AlphaRcMessage.Name = "lblAI_TAFSS_AlphaRcMessage";
            this.lblAI_TAFSS_AlphaRcMessage.Size = new System.Drawing.Size(333, 17);
            this.lblAI_TAFSS_AlphaRcMessage.TabIndex = 25;
            this.lblAI_TAFSS_AlphaRcMessage.Text = "Select Alpha/RC version(s) for testing ONLY!";
            this.lblAI_TAFSS_AlphaRcMessage.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(92, 414);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 28);
            this.btnCancel.TabIndex = 24;
            this.btnCancel.Text = "&Back";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnTA_BuildStart
            // 
            this.btnTA_BuildStart.Enabled = false;
            this.btnTA_BuildStart.Location = new System.Drawing.Point(221, 414);
            this.btnTA_BuildStart.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnTA_BuildStart.Name = "btnTA_BuildStart";
            this.btnTA_BuildStart.Size = new System.Drawing.Size(145, 28);
            this.btnTA_BuildStart.TabIndex = 23;
            this.btnTA_BuildStart.Tag = "ASSIGN";
            this.btnTA_BuildStart.Text = " Start &Snapshot";
            this.btnTA_BuildStart.UseVisualStyleBackColor = true;
            this.btnTA_BuildStart.Click += new System.EventHandler(this.btnTA_BuildStart_Click);
            // 
            // ltvTaCapSelectVer
            // 
            this.ltvTaCapSelectVer.CheckBoxes = true;
            this.ltvTaCapSelectVer.Location = new System.Drawing.Point(12, 44);
            this.ltvTaCapSelectVer.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ltvTaCapSelectVer.MultiSelect = false;
            this.ltvTaCapSelectVer.Name = "ltvTaCapSelectVer";
            this.ltvTaCapSelectVer.Size = new System.Drawing.Size(345, 158);
            this.ltvTaCapSelectVer.TabIndex = 15;
            this.ltvTaCapSelectVer.UseCompatibleStateImageBehavior = false;
            this.ltvTaCapSelectVer.ColumnClick += new System.Windows.Forms.ColumnClickEventHandler(this.ltvTaCapSelectVer_ColumnClick);
            this.ltvTaCapSelectVer.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.ltvTaCapSelectVer_ItemCheck);
            this.ltvTaCapSelectVer.ItemChecked += new System.Windows.Forms.ItemCheckedEventHandler(this.ltvTaCapSelectVer_ItemChecked);
            // 
            // txtLastCapVerUsed
            // 
            this.txtLastCapVerUsed.Location = new System.Drawing.Point(28, 98);
            this.txtLastCapVerUsed.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtLastCapVerUsed.Name = "txtLastCapVerUsed";
            this.txtLastCapVerUsed.Size = new System.Drawing.Size(345, 22);
            this.txtLastCapVerUsed.TabIndex = 28;
            this.txtLastCapVerUsed.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtLastCapVerUsed.WordWrap = false;
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.Location = new System.Drawing.Point(15, 20);
            this.Label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(205, 17);
            this.Label1.TabIndex = 13;
            this.Label1.Text = "Select Version to Capture with: ";
            // 
            // lblProjectName
            // 
            this.lblProjectName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProjectName.ForeColor = System.Drawing.Color.Green;
            this.lblProjectName.Location = new System.Drawing.Point(24, 12);
            this.lblProjectName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblProjectName.Name = "lblProjectName";
            this.lblProjectName.Size = new System.Drawing.Size(351, 21);
            this.lblProjectName.TabIndex = 30;
            this.lblProjectName.Text = "<ProjectName>";
            this.lblProjectName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Label2
            // 
            this.Label2.AutoSize = true;
            this.Label2.Location = new System.Drawing.Point(28, 79);
            this.Label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(182, 17);
            this.Label2.TabIndex = 27;
            this.Label2.Text = "Last Capture Version Used:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.Color.DimGray;
            this.label6.Location = new System.Drawing.Point(139, 208);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(103, 17);
            this.label6.TabIndex = 21;
            this.label6.Text = "*AR = Archived";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.Blue;
            this.label5.Location = new System.Drawing.Point(272, 208);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(89, 17);
            this.label5.TabIndex = 20;
            this.label5.Text = "Beta Version";
            // 
            // label4
            // 
            this.label4.ForeColor = System.Drawing.Color.Red;
            this.label4.Location = new System.Drawing.Point(12, 236);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(347, 16);
            this.label4.TabIndex = 19;
            this.label4.Text = "ALPHA / RC = Alpha && Release Candidate";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.Green;
            this.label3.Location = new System.Drawing.Point(12, 208);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(107, 17);
            this.label3.TabIndex = 18;
            this.label3.Text = "Current Version";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.Label1);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.ltvTaCapSelectVer);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Location = new System.Drawing.Point(16, 132);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Size = new System.Drawing.Size(368, 265);
            this.groupBox1.TabIndex = 31;
            this.groupBox1.TabStop = false;
            // 
            // frmTA_PRSS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(403, 460);
            this.Controls.Add(this.ckbTA_VirtIE6EntryPoint);
            this.Controls.Add(this.ckbTA_DirectoryIsolationMode);
            this.Controls.Add(this.lblAI_TAFSS_AlphaRcMessage);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnTA_BuildStart);
            this.Controls.Add(this.txtLastCapVerUsed);
            this.Controls.Add(this.lblProjectName);
            this.Controls.Add(this.Label2);
            this.Controls.Add(this.groupBox1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.Name = "frmTA_PRSS";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "frmTA_PRSS";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmTA_PRSS_FormClosing);
            this.Load += new System.EventHandler(this.frmTA_PRSS_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.CheckBox ckbTA_VirtIE6EntryPoint;
        internal System.Windows.Forms.CheckBox ckbTA_DirectoryIsolationMode;
        internal System.Windows.Forms.Label lblAI_TAFSS_AlphaRcMessage;
        internal System.Windows.Forms.Button btnCancel;
        internal System.Windows.Forms.Button btnTA_BuildStart;
        internal System.Windows.Forms.ListView ltvTaCapSelectVer;
        internal System.Windows.Forms.TextBox txtLastCapVerUsed;
        internal System.Windows.Forms.Label Label1;
        private System.Windows.Forms.Label lblProjectName;
        internal System.Windows.Forms.Label Label2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}