namespace QuickAcq
{
    partial class QuickAcqDlg
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.BtnStartAcq = new System.Windows.Forms.Button();
            this.BtnStopAcq = new System.Windows.Forms.Button();
            this.BtnClose = new System.Windows.Forms.Button();
            this.LabelFPS = new System.Windows.Forms.Label();
            this.LableTotal = new System.Windows.Forms.Label();
            this.TextFPS = new System.Windows.Forms.TextBox();
            this.TextTotal = new System.Windows.Forms.TextBox();
            this.PicImage = new System.Windows.Forms.PictureBox();
            this.btnAutoWL = new System.Windows.Forms.Button();
            this.numeric_WindowW = new System.Windows.Forms.NumericUpDown();
            this.labelW = new System.Windows.Forms.Label();
            this.labelL = new System.Windows.Forms.Label();
            this.numeric_WindowL = new System.Windows.Forms.NumericUpDown();
            this.trackBar_W = new System.Windows.Forms.TrackBar();
            this.trackBar_L = new System.Windows.Forms.TrackBar();
            ((System.ComponentModel.ISupportInitialize)(this.PicImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numeric_WindowW)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numeric_WindowL)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_W)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_L)).BeginInit();
            this.SuspendLayout();
            // 
            // BtnStartAcq
            // 
            this.BtnStartAcq.Location = new System.Drawing.Point(34, 414);
            this.BtnStartAcq.Name = "BtnStartAcq";
            this.BtnStartAcq.Size = new System.Drawing.Size(142, 44);
            this.BtnStartAcq.TabIndex = 0;
            this.BtnStartAcq.Text = "开始采集";
            this.BtnStartAcq.UseVisualStyleBackColor = true;
            this.BtnStartAcq.Click += new System.EventHandler(this.BtnStartAcq_Click);
            // 
            // BtnStopAcq
            // 
            this.BtnStopAcq.Location = new System.Drawing.Point(34, 496);
            this.BtnStopAcq.Name = "BtnStopAcq";
            this.BtnStopAcq.Size = new System.Drawing.Size(142, 44);
            this.BtnStopAcq.TabIndex = 1;
            this.BtnStopAcq.Text = "停止采集";
            this.BtnStopAcq.UseVisualStyleBackColor = true;
            this.BtnStopAcq.Click += new System.EventHandler(this.BtnStopAcq_Click);
            // 
            // BtnClose
            // 
            this.BtnClose.Location = new System.Drawing.Point(34, 576);
            this.BtnClose.Name = "BtnClose";
            this.BtnClose.Size = new System.Drawing.Size(142, 44);
            this.BtnClose.TabIndex = 2;
            this.BtnClose.Text = "关闭";
            this.BtnClose.UseVisualStyleBackColor = true;
            this.BtnClose.Click += new System.EventHandler(this.BtnClose_Click);
            // 
            // LabelFPS
            // 
            this.LabelFPS.AutoSize = true;
            this.LabelFPS.Location = new System.Drawing.Point(216, 16);
            this.LabelFPS.Name = "LabelFPS";
            this.LabelFPS.Size = new System.Drawing.Size(41, 12);
            this.LabelFPS.TabIndex = 3;
            this.LabelFPS.Text = "帧率：";
            // 
            // LableTotal
            // 
            this.LableTotal.AutoSize = true;
            this.LableTotal.Location = new System.Drawing.Point(353, 16);
            this.LableTotal.Name = "LableTotal";
            this.LableTotal.Size = new System.Drawing.Size(41, 12);
            this.LableTotal.TabIndex = 4;
            this.LableTotal.Text = "帧数：";
            // 
            // TextFPS
            // 
            this.TextFPS.Location = new System.Drawing.Point(264, 11);
            this.TextFPS.Name = "TextFPS";
            this.TextFPS.ReadOnly = true;
            this.TextFPS.Size = new System.Drawing.Size(59, 21);
            this.TextFPS.TabIndex = 5;
            // 
            // TextTotal
            // 
            this.TextTotal.Location = new System.Drawing.Point(400, 11);
            this.TextTotal.Name = "TextTotal";
            this.TextTotal.ReadOnly = true;
            this.TextTotal.Size = new System.Drawing.Size(59, 21);
            this.TextTotal.TabIndex = 6;
            // 
            // PicImage
            // 
            this.PicImage.Location = new System.Drawing.Point(213, 111);
            this.PicImage.Name = "PicImage";
            this.PicImage.Size = new System.Drawing.Size(816, 522);
            this.PicImage.TabIndex = 7;
            this.PicImage.TabStop = false;
            // 
            // btnAutoWL
            // 
            this.btnAutoWL.Location = new System.Drawing.Point(213, 60);
            this.btnAutoWL.Name = "btnAutoWL";
            this.btnAutoWL.Size = new System.Drawing.Size(105, 23);
            this.btnAutoWL.TabIndex = 8;
            this.btnAutoWL.Text = "自动窗宽窗位";
            this.btnAutoWL.UseVisualStyleBackColor = true;
            this.btnAutoWL.Click += new System.EventHandler(this.btnAutoWL_Click);
            // 
            // numeric_WindowW
            // 
            this.numeric_WindowW.Location = new System.Drawing.Point(567, 11);
            this.numeric_WindowW.Maximum = new decimal(new int[] {
            65536,
            0,
            0,
            0});
            this.numeric_WindowW.Name = "numeric_WindowW";
            this.numeric_WindowW.Size = new System.Drawing.Size(60, 21);
            this.numeric_WindowW.TabIndex = 10;
            this.numeric_WindowW.ValueChanged += new System.EventHandler(this.numeric_WindowW_ValueChanged);
            // 
            // labelW
            // 
            this.labelW.AutoSize = true;
            this.labelW.Location = new System.Drawing.Point(520, 16);
            this.labelW.Name = "labelW";
            this.labelW.Size = new System.Drawing.Size(41, 12);
            this.labelW.TabIndex = 11;
            this.labelW.Text = "窗宽：";
            // 
            // labelL
            // 
            this.labelL.AutoSize = true;
            this.labelL.Location = new System.Drawing.Point(781, 16);
            this.labelL.Name = "labelL";
            this.labelL.Size = new System.Drawing.Size(41, 12);
            this.labelL.TabIndex = 13;
            this.labelL.Text = "窗位：";
            // 
            // numeric_WindowL
            // 
            this.numeric_WindowL.Location = new System.Drawing.Point(828, 11);
            this.numeric_WindowL.Maximum = new decimal(new int[] {
            65536,
            0,
            0,
            0});
            this.numeric_WindowL.Name = "numeric_WindowL";
            this.numeric_WindowL.Size = new System.Drawing.Size(60, 21);
            this.numeric_WindowL.TabIndex = 12;
            this.numeric_WindowL.ValueChanged += new System.EventHandler(this.numeric_WindowL_ValueChanged);
            // 
            // trackBar_W
            // 
            this.trackBar_W.Location = new System.Drawing.Point(522, 60);
            this.trackBar_W.Maximum = 65536;
            this.trackBar_W.Name = "trackBar_W";
            this.trackBar_W.Size = new System.Drawing.Size(205, 45);
            this.trackBar_W.TabIndex = 14;
            this.trackBar_W.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trackBar_W.Scroll += new System.EventHandler(this.trackBar_W_Scroll);
            // 
            // trackBar_L
            // 
            this.trackBar_L.Location = new System.Drawing.Point(783, 60);
            this.trackBar_L.Maximum = 65536;
            this.trackBar_L.Name = "trackBar_L";
            this.trackBar_L.Size = new System.Drawing.Size(205, 45);
            this.trackBar_L.TabIndex = 15;
            this.trackBar_L.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trackBar_L.Scroll += new System.EventHandler(this.trackBar_L_Scroll);
            // 
            // QuickAcqDlg
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1055, 644);
            this.ControlBox = false;
            this.Controls.Add(this.trackBar_L);
            this.Controls.Add(this.trackBar_W);
            this.Controls.Add(this.labelL);
            this.Controls.Add(this.numeric_WindowL);
            this.Controls.Add(this.labelW);
            this.Controls.Add(this.numeric_WindowW);
            this.Controls.Add(this.btnAutoWL);
            this.Controls.Add(this.PicImage);
            this.Controls.Add(this.TextTotal);
            this.Controls.Add(this.TextFPS);
            this.Controls.Add(this.LableTotal);
            this.Controls.Add(this.LabelFPS);
            this.Controls.Add(this.BtnClose);
            this.Controls.Add(this.BtnStopAcq);
            this.Controls.Add(this.BtnStartAcq);
            this.Name = "QuickAcqDlg";
            this.Text = "QuickAcq";
            ((System.ComponentModel.ISupportInitialize)(this.PicImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numeric_WindowW)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numeric_WindowL)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_W)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_L)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button BtnStartAcq;
        private System.Windows.Forms.Button BtnStopAcq;
        private System.Windows.Forms.Button BtnClose;
        private System.Windows.Forms.Label LabelFPS;
        private System.Windows.Forms.Label LableTotal;
        private System.Windows.Forms.TextBox TextFPS;
        private System.Windows.Forms.TextBox TextTotal;
        private System.Windows.Forms.PictureBox PicImage;
        private System.Windows.Forms.Button btnAutoWL;
        private System.Windows.Forms.NumericUpDown numeric_WindowW;
        private System.Windows.Forms.Label labelW;
        private System.Windows.Forms.Label labelL;
        private System.Windows.Forms.NumericUpDown numeric_WindowL;
        private System.Windows.Forms.TrackBar trackBar_W;
        private System.Windows.Forms.TrackBar trackBar_L;
    }
}

