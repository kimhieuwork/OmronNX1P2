
namespace OmronNX1P2
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.btnConnectPLC = new System.Windows.Forms.Button();
            this.btnConfigPLC = new System.Windows.Forms.Button();
            this.lstBxLog = new System.Windows.Forms.ListBox();
            this.lblState = new System.Windows.Forms.Label();
            this.btnClear = new System.Windows.Forms.Button();
            this.pcBx = new System.Windows.Forms.PictureBox();
            this.lblPlcName = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pcBx)).BeginInit();
            this.SuspendLayout();
            // 
            // btnConnectPLC
            // 
            this.btnConnectPLC.Font = new System.Drawing.Font("SimSun", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnConnectPLC.Location = new System.Drawing.Point(30, 80);
            this.btnConnectPLC.Name = "btnConnectPLC";
            this.btnConnectPLC.Size = new System.Drawing.Size(195, 43);
            this.btnConnectPLC.TabIndex = 0;
            this.btnConnectPLC.Text = "Connect PLC";
            this.btnConnectPLC.UseVisualStyleBackColor = true;
            this.btnConnectPLC.Click += new System.EventHandler(this.btnConnectPLC_Click);
            // 
            // btnConfigPLC
            // 
            this.btnConfigPLC.Font = new System.Drawing.Font("SimSun", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnConfigPLC.Location = new System.Drawing.Point(30, 143);
            this.btnConfigPLC.Name = "btnConfigPLC";
            this.btnConfigPLC.Size = new System.Drawing.Size(195, 43);
            this.btnConfigPLC.TabIndex = 1;
            this.btnConfigPLC.Text = "Config PLC";
            this.btnConfigPLC.UseVisualStyleBackColor = true;
            this.btnConfigPLC.Click += new System.EventHandler(this.btnConfigPLC_Click);
            // 
            // lstBxLog
            // 
            this.lstBxLog.Font = new System.Drawing.Font("SimSun", 9F);
            this.lstBxLog.FormattingEnabled = true;
            this.lstBxLog.ItemHeight = 15;
            this.lstBxLog.Location = new System.Drawing.Point(269, 80);
            this.lstBxLog.Name = "lstBxLog";
            this.lstBxLog.Size = new System.Drawing.Size(677, 484);
            this.lstBxLog.TabIndex = 2;
            // 
            // lblState
            // 
            this.lblState.AutoSize = true;
            this.lblState.Font = new System.Drawing.Font("SimSun", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblState.Location = new System.Drawing.Point(265, 26);
            this.lblState.Name = "lblState";
            this.lblState.Size = new System.Drawing.Size(59, 20);
            this.lblState.TabIndex = 3;
            this.lblState.Text = "State";
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(770, 26);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(176, 36);
            this.btnClear.TabIndex = 4;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // pcBx
            // 
            this.pcBx.Image = ((System.Drawing.Image)(resources.GetObject("pcBx.Image")));
            this.pcBx.Location = new System.Drawing.Point(30, 221);
            this.pcBx.Name = "pcBx";
            this.pcBx.Size = new System.Drawing.Size(195, 195);
            this.pcBx.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pcBx.TabIndex = 5;
            this.pcBx.TabStop = false;
            // 
            // lblPlcName
            // 
            this.lblPlcName.AutoSize = true;
            this.lblPlcName.Font = new System.Drawing.Font("SimSun", 12F);
            this.lblPlcName.ForeColor = System.Drawing.Color.DodgerBlue;
            this.lblPlcName.Location = new System.Drawing.Point(36, 435);
            this.lblPlcName.Name = "lblPlcName";
            this.lblPlcName.Size = new System.Drawing.Size(189, 20);
            this.lblPlcName.TabIndex = 6;
            this.lblPlcName.Text = "Tôi là Omron NX1P2";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(988, 609);
            this.Controls.Add(this.lblPlcName);
            this.Controls.Add(this.pcBx);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.lblState);
            this.Controls.Add(this.lstBxLog);
            this.Controls.Add(this.btnConfigPLC);
            this.Controls.Add(this.btnConnectPLC);
            this.Name = "MainForm";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Vơi trò chua";
            ((System.ComponentModel.ISupportInitialize)(this.pcBx)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnConnectPLC;
        private System.Windows.Forms.Button btnConfigPLC;
        private System.Windows.Forms.ListBox lstBxLog;
        private System.Windows.Forms.Label lblState;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.PictureBox pcBx;
        private System.Windows.Forms.Label lblPlcName;
    }
}

