namespace GuiThinAppBuilder
{
    partial class frmTA_POSS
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTA_POSS));
            this.sstpTASSSLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.sstp = new System.Windows.Forms.StatusStrip();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.Label1 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.ltvTaCapSelectVer = new System.Windows.Forms.ListView();
            this.label5 = new System.Windows.Forms.Label();
            this.lblProjectName = new System.Windows.Forms.Label();
            this.ckbTA_DirectoryIsolationMode = new System.Windows.Forms.CheckBox();
            this.txtLastCapVerUsed = new System.Windows.Forms.TextBox();
            this.Label2 = new System.Windows.Forms.Label();
            this.lblAI_TAFSS_AlphaRcMessage = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnTA_BuildStart = new System.Windows.Forms.Button();
            this.ckbTA_VirtIE6EntryPoint = new System.Windows.Forms.CheckBox();
            this.sstp.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // sstpTASSSLabel
            // 
            this.sstpTASSSLabel.Name = "sstpTASSSLabel";
            this.sstpTASSSLabel.Size = new System.Drawing.Size(0, 17);
            // 
            // sstp
            // 
            this.sstp.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.sstp.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.sstpTASSSLabel});
            this.sstp.Location = new System.Drawing.Point(0, 543);
            this.sstp.Name = "sstp";
            this.sstp.Padding = new System.Windows.Forms.Padding(1, 0, 19, 0);
            this.sstp.Size = new System.Drawing.Size(403, 22);
            this.sstp.TabIndex = 42;
            this.sstp.Text = "statusStrip1";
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
            this.groupBox1.Location = new System.Drawing.Point(16, 134);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Size = new System.Drawing.Size(368, 265);
            this.groupBox1.TabIndex = 41;
            this.groupBox1.TabStop = false;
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
            // lblProjectName
            // 
            this.lblProjectName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProjectName.ForeColor = System.Drawing.Color.Green;
            this.lblProjectName.Location = new System.Drawing.Point(24, 15);
            this.lblProjectName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblProjectName.Name = "lblProjectName";
            this.lblProjectName.Size = new System.Drawing.Size(351, 21);
            this.lblProjectName.TabIndex = 40;
            this.lblProjectName.Text = "<ProjectName>";
            this.lblProjectName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ckbTA_DirectoryIsolationMode
            // 
            this.ckbTA_DirectoryIsolationMode.AutoSize = true;
            this.ckbTA_DirectoryIsolationMode.Location = new System.Drawing.Point(28, 417);
            this.ckbTA_DirectoryIsolationMode.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ckbTA_DirectoryIsolationMode.Name = "ckbTA_DirectoryIsolationMode";
            this.ckbTA_DirectoryIsolationMode.Size = new System.Drawing.Size(333, 21);
            this.ckbTA_DirectoryIsolationMode.TabIndex = 36;
            this.ckbTA_DirectoryIsolationMode.Text = "Enable WriteCopy Mode (Default-Merged Mode)";
            this.ckbTA_DirectoryIsolationMode.UseVisualStyleBackColor = true;
            // 
            // txtLastCapVerUsed
            // 
            this.txtLastCapVerUsed.Location = new System.Drawing.Point(28, 101);
            this.txtLastCapVerUsed.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtLastCapVerUsed.Name = "txtLastCapVerUsed";
            this.txtLastCapVerUsed.Size = new System.Drawing.Size(345, 22);
            this.txtLastCapVerUsed.TabIndex = 38;
            this.txtLastCapVerUsed.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtLastCapVerUsed.WordWrap = false;
            // 
            // Label2
            // 
            this.Label2.AutoSize = true;
            this.Label2.Location = new System.Drawing.Point(28, 81);
            this.Label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(182, 17);
            this.Label2.TabIndex = 37;
            this.Label2.Text = "Last Capture Version Used:";
            // 
            // lblAI_TAFSS_AlphaRcMessage
            // 
            this.lblAI_TAFSS_AlphaRcMessage.AutoSize = true;
            this.lblAI_TAFSS_AlphaRcMessage.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAI_TAFSS_AlphaRcMessage.ForeColor = System.Drawing.Color.Red;
            this.lblAI_TAFSS_AlphaRcMessage.Location = new System.Drawing.Point(24, 49);
            this.lblAI_TAFSS_AlphaRcMessage.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAI_TAFSS_AlphaRcMessage.Name = "lblAI_TAFSS_AlphaRcMessage";
            this.lblAI_TAFSS_AlphaRcMessage.Size = new System.Drawing.Size(333, 17);
            this.lblAI_TAFSS_AlphaRcMessage.TabIndex = 35;
            this.lblAI_TAFSS_AlphaRcMessage.Text = "Select Alpha/RC version(s) for testing ONLY!";
            this.lblAI_TAFSS_AlphaRcMessage.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(109, 486);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 28);
            this.btnCancel.TabIndex = 34;
            this.btnCancel.Text = "&Back";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnTA_BuildStart
            // 
            this.btnTA_BuildStart.Enabled = false;
            this.btnTA_BuildStart.Location = new System.Drawing.Point(239, 486);
            this.btnTA_BuildStart.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnTA_BuildStart.Name = "btnTA_BuildStart";
            this.btnTA_BuildStart.Size = new System.Drawing.Size(145, 28);
            this.btnTA_BuildStart.TabIndex = 33;
            this.btnTA_BuildStart.Tag = "ASSIGN";
            this.btnTA_BuildStart.Text = " Start Ca&pture";
            this.btnTA_BuildStart.UseVisualStyleBackColor = true;
            this.btnTA_BuildStart.Click += new System.EventHandler(this.btnTA_BuildStart_Click);
            // 
            // ckbTA_VirtIE6EntryPoint
            // 
            this.ckbTA_VirtIE6EntryPoint.AutoSize = true;
            this.ckbTA_VirtIE6EntryPoint.Location = new System.Drawing.Point(28, 446);
            this.ckbTA_VirtIE6EntryPoint.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ckbTA_VirtIE6EntryPoint.Name = "ckbTA_VirtIE6EntryPoint";
            this.ckbTA_VirtIE6EntryPoint.Size = new System.Drawing.Size(260, 21);
            this.ckbTA_VirtIE6EntryPoint.TabIndex = 39;
            this.ckbTA_VirtIE6EntryPoint.Text = "Include full IE6 virtualized entry point";
            this.ckbTA_VirtIE6EntryPoint.UseVisualStyleBackColor = true;
            // 
            // frmTA_POSS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(403, 565);
            this.Controls.Add(this.sstp);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lblProjectName);
            this.Controls.Add(this.ckbTA_DirectoryIsolationMode);
            this.Controls.Add(this.txtLastCapVerUsed);
            this.Controls.Add(this.Label2);
            this.Controls.Add(this.lblAI_TAFSS_AlphaRcMessage);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnTA_BuildStart);
            this.Controls.Add(this.ckbTA_VirtIE6EntryPoint);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.Name = "frmTA_POSS";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "frmTA_POSS";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmTA_POSS_FormClosing);
            this.Load += new System.EventHandler(this.frmTA_POSS_Load);
            this.sstp.ResumeLayout(false);
            this.sstp.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStripStatusLabel sstpTASSSLabel;
        private System.Windows.Forms.StatusStrip sstp;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox1;
        internal System.Windows.Forms.Label Label1;
        private System.Windows.Forms.Label label6;
        internal System.Windows.Forms.ListView ltvTaCapSelectVer;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblProjectName;
        internal System.Windows.Forms.CheckBox ckbTA_DirectoryIsolationMode;
        internal System.Windows.Forms.TextBox txtLastCapVerUsed;
        internal System.Windows.Forms.Label Label2;
        internal System.Windows.Forms.Label lblAI_TAFSS_AlphaRcMessage;
        internal System.Windows.Forms.Button btnCancel;
        internal System.Windows.Forms.Button btnTA_BuildStart;
        internal System.Windows.Forms.CheckBox ckbTA_VirtIE6EntryPoint;
    }
}