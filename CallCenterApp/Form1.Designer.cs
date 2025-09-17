namespace CallCenterApp
{
    partial class Form1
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
            this.pnlHeading = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.grpMakeCall = new System.Windows.Forms.GroupBox();
            this.grpCallLog = new System.Windows.Forms.GroupBox();
            this.lblUserName = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.btnMakeCall = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblCallStatus = new System.Windows.Forms.Label();
            this.lblDuration = new System.Windows.Forms.Label();
            this.lblCallDuration = new System.Windows.Forms.Label();
            this.lblHold = new System.Windows.Forms.Label();
            this.lblCallHold = new System.Windows.Forms.Label();
            this.btnHoldCall = new System.Windows.Forms.Button();
            this.btnResumeCall = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.lsvCallLog = new System.Windows.Forms.ListView();
            this.pnlHeading.SuspendLayout();
            this.grpMakeCall.SuspendLayout();
            this.grpCallLog.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeading
            // 
            this.pnlHeading.Controls.Add(this.label1);
            this.pnlHeading.Location = new System.Drawing.Point(25, 28);
            this.pnlHeading.Name = "pnlHeading";
            this.pnlHeading.Size = new System.Drawing.Size(763, 64);
            this.pnlHeading.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(258, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(248, 31);
            this.label1.TabIndex = 0;
            this.label1.Text = "Call Centre System";
            // 
            // grpMakeCall
            // 
            this.grpMakeCall.Controls.Add(this.button3);
            this.grpMakeCall.Controls.Add(this.btnResumeCall);
            this.grpMakeCall.Controls.Add(this.btnHoldCall);
            this.grpMakeCall.Controls.Add(this.lblCallHold);
            this.grpMakeCall.Controls.Add(this.lblHold);
            this.grpMakeCall.Controls.Add(this.lblCallDuration);
            this.grpMakeCall.Controls.Add(this.lblDuration);
            this.grpMakeCall.Controls.Add(this.lblCallStatus);
            this.grpMakeCall.Controls.Add(this.lblStatus);
            this.grpMakeCall.Controls.Add(this.btnMakeCall);
            this.grpMakeCall.Controls.Add(this.textBox1);
            this.grpMakeCall.Controls.Add(this.lblUserName);
            this.grpMakeCall.Location = new System.Drawing.Point(25, 95);
            this.grpMakeCall.Name = "grpMakeCall";
            this.grpMakeCall.Size = new System.Drawing.Size(762, 148);
            this.grpMakeCall.TabIndex = 1;
            this.grpMakeCall.TabStop = false;
            this.grpMakeCall.Text = "Make Calls";
            // 
            // grpCallLog
            // 
            this.grpCallLog.Controls.Add(this.lsvCallLog);
            this.grpCallLog.Controls.Add(this.btnSearch);
            this.grpCallLog.Controls.Add(this.txtSearch);
            this.grpCallLog.Controls.Add(this.lblSearch);
            this.grpCallLog.Location = new System.Drawing.Point(25, 249);
            this.grpCallLog.Name = "grpCallLog";
            this.grpCallLog.Size = new System.Drawing.Size(762, 189);
            this.grpCallLog.TabIndex = 2;
            this.grpCallLog.TabStop = false;
            this.grpCallLog.Text = "Manage Call Log";
            // 
            // lblUserName
            // 
            this.lblUserName.AutoSize = true;
            this.lblUserName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserName.Location = new System.Drawing.Point(140, 35);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(47, 16);
            this.lblUserName.TabIndex = 0;
            this.lblUserName.Text = "Name:";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(264, 34);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(213, 20);
            this.textBox1.TabIndex = 1;
            // 
            // btnMakeCall
            // 
            this.btnMakeCall.Location = new System.Drawing.Point(523, 32);
            this.btnMakeCall.Name = "btnMakeCall";
            this.btnMakeCall.Size = new System.Drawing.Size(79, 23);
            this.btnMakeCall.TabIndex = 2;
            this.btnMakeCall.Text = "Make Call";
            this.btnMakeCall.UseVisualStyleBackColor = true;
            this.btnMakeCall.Click += new System.EventHandler(this.btnMakeCall_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(68, 78);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(60, 13);
            this.lblStatus.TabIndex = 3;
            this.lblStatus.Text = "Call Status:";
            // 
            // lblCallStatus
            // 
            this.lblCallStatus.AutoSize = true;
            this.lblCallStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblCallStatus.Location = new System.Drawing.Point(157, 78);
            this.lblCallStatus.Name = "lblCallStatus";
            this.lblCallStatus.Size = new System.Drawing.Size(99, 15);
            this.lblCallStatus.TabIndex = 4;
            this.lblCallStatus.Text = "                              ";
            // 
            // lblDuration
            // 
            this.lblDuration.AutoSize = true;
            this.lblDuration.Location = new System.Drawing.Point(281, 78);
            this.lblDuration.Name = "lblDuration";
            this.lblDuration.Size = new System.Drawing.Size(50, 13);
            this.lblDuration.TabIndex = 5;
            this.lblDuration.Text = "Duration:";
            // 
            // lblCallDuration
            // 
            this.lblCallDuration.AutoSize = true;
            this.lblCallDuration.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblCallDuration.Location = new System.Drawing.Point(353, 78);
            this.lblCallDuration.Name = "lblCallDuration";
            this.lblCallDuration.Size = new System.Drawing.Size(99, 15);
            this.lblCallDuration.TabIndex = 6;
            this.lblCallDuration.Text = "                              ";
            // 
            // lblHold
            // 
            this.lblHold.AutoSize = true;
            this.lblHold.Location = new System.Drawing.Point(498, 78);
            this.lblHold.Name = "lblHold";
            this.lblHold.Size = new System.Drawing.Size(32, 13);
            this.lblHold.TabIndex = 7;
            this.lblHold.Text = "Hold:";
            // 
            // lblCallHold
            // 
            this.lblCallHold.AutoSize = true;
            this.lblCallHold.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblCallHold.Location = new System.Drawing.Point(558, 78);
            this.lblCallHold.Name = "lblCallHold";
            this.lblCallHold.Size = new System.Drawing.Size(99, 15);
            this.lblCallHold.TabIndex = 8;
            this.lblCallHold.Text = "                              ";
            // 
            // btnHoldCall
            // 
            this.btnHoldCall.Location = new System.Drawing.Point(254, 112);
            this.btnHoldCall.Name = "btnHoldCall";
            this.btnHoldCall.Size = new System.Drawing.Size(67, 23);
            this.btnHoldCall.TabIndex = 9;
            this.btnHoldCall.Text = "Hold Call";
            this.btnHoldCall.UseVisualStyleBackColor = true;
            // 
            // btnResumeCall
            // 
            this.btnResumeCall.Location = new System.Drawing.Point(363, 112);
            this.btnResumeCall.Name = "btnResumeCall";
            this.btnResumeCall.Size = new System.Drawing.Size(61, 23);
            this.btnResumeCall.TabIndex = 10;
            this.btnResumeCall.Text = "Resume Call";
            this.btnResumeCall.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(468, 112);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(62, 23);
            this.button3.TabIndex = 11;
            this.button3.Text = "Hang up";
            this.button3.UseVisualStyleBackColor = true;
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearch.Location = new System.Drawing.Point(6, 57);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(53, 16);
            this.lblSearch.TabIndex = 0;
            this.lblSearch.Text = "Search:";
            this.lblSearch.Click += new System.EventHandler(this.label2_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(65, 53);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(192, 20);
            this.txtSearch.TabIndex = 1;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(263, 52);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(79, 20);
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            // 
            // lsvCallLog
            // 
            this.lsvCallLog.HideSelection = false;
            this.lsvCallLog.Location = new System.Drawing.Point(0, 76);
            this.lsvCallLog.Name = "lsvCallLog";
            this.lsvCallLog.Size = new System.Drawing.Size(756, 107);
            this.lsvCallLog.TabIndex = 3;
            this.lsvCallLog.UseCompatibleStateImageBehavior = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.grpCallLog);
            this.Controls.Add(this.grpMakeCall);
            this.Controls.Add(this.pnlHeading);
            this.Name = "Form1";
            this.Text = "Form1";
            this.pnlHeading.ResumeLayout(false);
            this.pnlHeading.PerformLayout();
            this.grpMakeCall.ResumeLayout(false);
            this.grpMakeCall.PerformLayout();
            this.grpCallLog.ResumeLayout(false);
            this.grpCallLog.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeading;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox grpMakeCall;
        private System.Windows.Forms.GroupBox grpCallLog;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Label lblCallStatus;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnMakeCall;
        private System.Windows.Forms.Label lblCallHold;
        private System.Windows.Forms.Label lblHold;
        private System.Windows.Forms.Label lblCallDuration;
        private System.Windows.Forms.Label lblDuration;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button btnResumeCall;
        private System.Windows.Forms.Button btnHoldCall;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.ListView lsvCallLog;
        private System.Windows.Forms.Button btnSearch;
    }
}

