namespace MoTaThuatToan_Dijkstra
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
            this.components = new System.ComponentModel.Container();
            this.txtInput = new System.Windows.Forms.TextBox();
            this.btnRun = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnAuto = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.lstLog = new System.Windows.Forms.ListBox();
            this.picGraph = new System.Windows.Forms.PictureBox();
            this.timeline = new System.Windows.Forms.Timer(this.components);
            this.btnReturn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picGraph)).BeginInit();
            this.SuspendLayout();
            // 
            // txtInput
            // 
            this.txtInput.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.txtInput.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtInput.Location = new System.Drawing.Point(24, 10);
            this.txtInput.Multiline = true;
            this.txtInput.Name = "txtInput";
            this.txtInput.Size = new System.Drawing.Size(286, 334);
            this.txtInput.TabIndex = 0;
            this.txtInput.TextChanged += new System.EventHandler(this.txtInput_TextChanged);
            // 
            // btnRun
            // 
            this.btnRun.Location = new System.Drawing.Point(336, 46);
            this.btnRun.Name = "btnRun";
            this.btnRun.Size = new System.Drawing.Size(141, 39);
            this.btnRun.TabIndex = 1;
            this.btnRun.Text = "Chạy thuật toán";
            this.btnRun.UseVisualStyleBackColor = true;
            this.btnRun.Click += new System.EventHandler(this.btnRun_Click);
            // 
            // btnNext
            // 
            this.btnNext.Location = new System.Drawing.Point(502, 125);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(151, 35);
            this.btnNext.TabIndex = 2;
            this.btnNext.Text = "Bước tiếp";
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // btnAuto
            // 
            this.btnAuto.Location = new System.Drawing.Point(502, 46);
            this.btnAuto.Name = "btnAuto";
            this.btnAuto.Size = new System.Drawing.Size(151, 39);
            this.btnAuto.TabIndex = 3;
            this.btnAuto.Text = "Tự chạy";
            this.btnAuto.UseVisualStyleBackColor = true;
            this.btnAuto.Click += new System.EventHandler(this.btnAuto_Click);
            // 
            // lblResult
            // 
            this.lblResult.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.lblResult.Location = new System.Drawing.Point(327, 209);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(337, 135);
            this.lblResult.TabIndex = 4;
            this.lblResult.Text = "Chi phí đường đi";
            this.lblResult.Click += new System.EventHandler(this.lblResult_Click);
            // 
            // lstLog
            // 
            this.lstLog.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.lstLog.FormattingEnabled = true;
            this.lstLog.ItemHeight = 16;
            this.lstLog.Location = new System.Drawing.Point(24, 361);
            this.lstLog.Name = "lstLog";
            this.lstLog.Size = new System.Drawing.Size(640, 340);
            this.lstLog.TabIndex = 5;
            // 
            // picGraph
            // 
            this.picGraph.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picGraph.Location = new System.Drawing.Point(683, 22);
            this.picGraph.Name = "picGraph";
            this.picGraph.Size = new System.Drawing.Size(776, 679);
            this.picGraph.TabIndex = 6;
            this.picGraph.TabStop = false;
            this.picGraph.Click += new System.EventHandler(this.picGraph_Click);
            this.picGraph.Paint += new System.Windows.Forms.PaintEventHandler(this.picGraph_Paint);
            // 
            // timeline
            // 
            this.timeline.Enabled = true;
            this.timeline.Interval = 1000;
            this.timeline.Tick += new System.EventHandler(this.timeline_Tick);
            // 
            // btnReturn
            // 
            this.btnReturn.Location = new System.Drawing.Point(336, 125);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.Size = new System.Drawing.Size(141, 35);
            this.btnReturn.TabIndex = 7;
            this.btnReturn.Text = "Bước trước";
            this.btnReturn.UseVisualStyleBackColor = true;
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Info;
            this.ClientSize = new System.Drawing.Size(1471, 735);
            this.Controls.Add(this.btnReturn);
            this.Controls.Add(this.lstLog);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.btnAuto);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.btnRun);
            this.Controls.Add(this.txtInput);
            this.Controls.Add(this.picGraph);
            this.Name = "Form1";
            this.Text = "Dijkstra";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picGraph)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtInput;
        private System.Windows.Forms.Button btnRun;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Button btnAuto;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.ListBox lstLog;
        private System.Windows.Forms.PictureBox picGraph;
        private System.Windows.Forms.Timer timeline;
        private System.Windows.Forms.Button btnReturn;
    }
}

