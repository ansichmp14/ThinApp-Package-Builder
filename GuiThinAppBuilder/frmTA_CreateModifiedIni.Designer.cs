namespace GuiThinAppBuilder
{
    partial class frmTA_CreateModifiedIni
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
            this.btnTAOption_Cancel = new System.Windows.Forms.Button();
            this.btnTAOption_OK = new System.Windows.Forms.Button();
            this.chkAppLink = new System.Windows.Forms.CheckBox();
            this.ltvUserEntryPoints = new System.Windows.Forms.ListView();
            this.lblUserEntryPoints = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnTAOption_Cancel
            // 
            this.btnTAOption_Cancel.Location = new System.Drawing.Point(469, 411);
            this.btnTAOption_Cancel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnTAOption_Cancel.Name = "btnTAOption_Cancel";
            this.btnTAOption_Cancel.Size = new System.Drawing.Size(100, 28);
            this.btnTAOption_Cancel.TabIndex = 14;
            this.btnTAOption_Cancel.Text = "&Back";
            this.btnTAOption_Cancel.UseVisualStyleBackColor = true;
            this.btnTAOption_Cancel.Click += new System.EventHandler(this.btnTAOption_Cancel_Click);
            // 
            // btnTAOption_OK
            // 
            this.btnTAOption_OK.Location = new System.Drawing.Point(577, 411);
            this.btnTAOption_OK.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnTAOption_OK.Name = "btnTAOption_OK";
            this.btnTAOption_OK.Size = new System.Drawing.Size(100, 28);
            this.btnTAOption_OK.TabIndex = 13;
            this.btnTAOption_OK.Tag = "TA_Options";
            this.btnTAOption_OK.Text = "&Next";
            this.btnTAOption_OK.UseVisualStyleBackColor = true;
            this.btnTAOption_OK.Click += new System.EventHandler(this.btnTAOption_OK_Click);
            // 
            // chkAppLink
            // 
            this.chkAppLink.AutoSize = true;
            this.chkAppLink.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkAppLink.Enabled = false;
            this.chkAppLink.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkAppLink.Location = new System.Drawing.Point(36, 356);
            this.chkAppLink.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.chkAppLink.Name = "chkAppLink";
            this.chkAppLink.Size = new System.Drawing.Size(483, 24);
            this.chkAppLink.TabIndex = 12;
            this.chkAppLink.Text = "Does the application have Pre-requisite(s)? [AppLink]";
            this.chkAppLink.UseVisualStyleBackColor = true;
            this.chkAppLink.Visible = false;
            // 
            // ltvUserEntryPoints
            // 
            this.ltvUserEntryPoints.CheckBoxes = true;
            this.ltvUserEntryPoints.Location = new System.Drawing.Point(16, 32);
            this.ltvUserEntryPoints.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ltvUserEntryPoints.Name = "ltvUserEntryPoints";
            this.ltvUserEntryPoints.Size = new System.Drawing.Size(660, 310);
            this.ltvUserEntryPoints.TabIndex = 11;
            this.ltvUserEntryPoints.UseCompatibleStateImageBehavior = false;
            this.ltvUserEntryPoints.View = System.Windows.Forms.View.Details;
            // 
            // lblUserEntryPoints
            // 
            this.lblUserEntryPoints.AutoSize = true;
            this.lblUserEntryPoints.Location = new System.Drawing.Point(12, 12);
            this.lblUserEntryPoints.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUserEntryPoints.Name = "lblUserEntryPoints";
            this.lblUserEntryPoints.Size = new System.Drawing.Size(246, 17);
            this.lblUserEntryPoints.TabIndex = 10;
            this.lblUserEntryPoints.Text = "Select user accessable entry point(s):";
            // 
            // frmTA_CreateModifiedIni
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(692, 455);
            this.Controls.Add(this.btnTAOption_Cancel);
            this.Controls.Add(this.btnTAOption_OK);
            this.Controls.Add(this.chkAppLink);
            this.Controls.Add(this.ltvUserEntryPoints);
            this.Controls.Add(this.lblUserEntryPoints);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.Name = "frmTA_CreateModifiedIni";
            this.Text = "frmTA_CreateModifiedIni";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmTA_CreateModifiedIni_FormClosing);
            this.Load += new System.EventHandler(this.frmTA_CreateModifiedIni_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.Button btnTAOption_Cancel;
        internal System.Windows.Forms.Button btnTAOption_OK;
        internal System.Windows.Forms.CheckBox chkAppLink;
        internal System.Windows.Forms.ListView ltvUserEntryPoints;
        internal System.Windows.Forms.Label lblUserEntryPoints;
    }
}