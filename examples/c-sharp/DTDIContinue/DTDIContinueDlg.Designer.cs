namespace DTDIContinue
{
    partial class DTDIContinueDlg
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
            this.trackBar_L = new System.Windows.Forms.TrackBar();
            this.trackBar_W = new System.Windows.Forms.TrackBar();
            this.labelL = new System.Windows.Forms.Label();
            this.numeric_WindowL = new System.Windows.Forms.NumericUpDown();
            this.labelW = new System.Windows.Forms.Label();
            this.numeric_WindowW = new System.Windows.Forms.NumericUpDown();
            this.btnAutoWL = new System.Windows.Forms.Button();
            this.PicImage = new System.Windows.Forms.PictureBox();
            this.TextTotal = new System.Windows.Forms.TextBox();
            this.TextFPS = new System.Windows.Forms.TextBox();
            this.LableTotal = new System.Windows.Forms.Label();
            this.LabelFPS = new System.Windows.Forms.Label();
            this.BtnClose = new System.Windows.Forms.Button();
            this.BtnStopAcq = new System.Windows.Forms.Button();
            this.BtnStartAcq = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.ExpectSize = new System.Windows.Forms.TextBox();
            this.MotionStep = new System.Windows.Forms.TextBox();
            this.MotionDirect = new System.Windows.Forms.ComboBox();
            this.ImageMode = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_L)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_W)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numeric_WindowL)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numeric_WindowW)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PicImage)).BeginInit();
            this.SuspendLayout();
            // 
            // trackBar_L
            // 
            this.trackBar_L.Location = new System.Drawing.Point(774, 77);
            this.trackBar_L.Maximum = 65536;
            this.trackBar_L.Name = "trackBar_L";
            this.trackBar_L.Size = new System.Drawing.Size(205, 45);
            this.trackBar_L.TabIndex = 30;
            this.trackBar_L.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trackBar_L.Scroll += new System.EventHandler(this.trackBar_L_Scroll);
            // 
            // trackBar_W
            // 
            this.trackBar_W.Location = new System.Drawing.Point(513, 77);
            this.trackBar_W.Maximum = 65536;
            this.trackBar_W.Name = "trackBar_W";
            this.trackBar_W.Size = new System.Drawing.Size(205, 45);
            this.trackBar_W.TabIndex = 29;
            this.trackBar_W.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trackBar_W.Scroll += new System.EventHandler(this.trackBar_W_Scroll);
            // 
            // labelL
            // 
            this.labelL.AutoSize = true;
            this.labelL.Location = new System.Drawing.Point(772, 33);
            this.labelL.Name = "labelL";
            this.labelL.Size = new System.Drawing.Size(41, 12);
            this.labelL.TabIndex = 28;
            this.labelL.Text = "窗位：";
            // 
            // numeric_WindowL
            // 
            this.numeric_WindowL.Location = new System.Drawing.Point(819, 28);
            this.numeric_WindowL.Maximum = new decimal(new int[] {
            65536,
            0,
            0,
            0});
            this.numeric_WindowL.Name = "numeric_WindowL";
            this.numeric_WindowL.Size = new System.Drawing.Size(60, 21);
            this.numeric_WindowL.TabIndex = 27;
            this.numeric_WindowL.ValueChanged += new System.EventHandler(this.numeric_WindowL_ValueChanged);
            // 
            // labelW
            // 
            this.labelW.AutoSize = true;
            this.labelW.Location = new System.Drawing.Point(511, 33);
            this.labelW.Name = "labelW";
            this.labelW.Size = new System.Drawing.Size(41, 12);
            this.labelW.TabIndex = 26;
            this.labelW.Text = "窗宽：";
            // 
            // numeric_WindowW
            // 
            this.numeric_WindowW.Location = new System.Drawing.Point(558, 28);
            this.numeric_WindowW.Maximum = new decimal(new int[] {
            65536,
            0,
            0,
            0});
            this.numeric_WindowW.Name = "numeric_WindowW";
            this.numeric_WindowW.Size = new System.Drawing.Size(60, 21);
            this.numeric_WindowW.TabIndex = 25;
            this.numeric_WindowW.ValueChanged += new System.EventHandler(this.numeric_WindowW_ValueChanged);
            // 
            // btnAutoWL
            // 
            this.btnAutoWL.Location = new System.Drawing.Point(204, 77);
            this.btnAutoWL.Name = "btnAutoWL";
            this.btnAutoWL.Size = new System.Drawing.Size(105, 23);
            this.btnAutoWL.TabIndex = 24;
            this.btnAutoWL.Text = "自动窗宽窗位";
            this.btnAutoWL.UseVisualStyleBackColor = true;
            this.btnAutoWL.Click += new System.EventHandler(this.btnAutoWL_Click);
            // 
            // PicImage
            // 
            this.PicImage.Location = new System.Drawing.Point(204, 128);
            this.PicImage.Name = "PicImage";
            this.PicImage.Size = new System.Drawing.Size(816, 522);
            this.PicImage.TabIndex = 23;
            this.PicImage.TabStop = false;
            // 
            // TextTotal
            // 
            this.TextTotal.Location = new System.Drawing.Point(391, 28);
            this.TextTotal.Name = "TextTotal";
            this.TextTotal.ReadOnly = true;
            this.TextTotal.Size = new System.Drawing.Size(59, 21);
            this.TextTotal.TabIndex = 22;
            // 
            // TextFPS
            // 
            this.TextFPS.Location = new System.Drawing.Point(255, 28);
            this.TextFPS.Name = "TextFPS";
            this.TextFPS.ReadOnly = true;
            this.TextFPS.Size = new System.Drawing.Size(59, 21);
            this.TextFPS.TabIndex = 21;
            // 
            // LableTotal
            // 
            this.LableTotal.AutoSize = true;
            this.LableTotal.Location = new System.Drawing.Point(344, 33);
            this.LableTotal.Name = "LableTotal";
            this.LableTotal.Size = new System.Drawing.Size(41, 12);
            this.LableTotal.TabIndex = 20;
            this.LableTotal.Text = "帧数：";
            // 
            // LabelFPS
            // 
            this.LabelFPS.AutoSize = true;
            this.LabelFPS.Location = new System.Drawing.Point(207, 33);
            this.LabelFPS.Name = "LabelFPS";
            this.LabelFPS.Size = new System.Drawing.Size(41, 12);
            this.LabelFPS.TabIndex = 19;
            this.LabelFPS.Text = "帧率：";
            // 
            // BtnClose
            // 
            this.BtnClose.Location = new System.Drawing.Point(25, 593);
            this.BtnClose.Name = "BtnClose";
            this.BtnClose.Size = new System.Drawing.Size(142, 44);
            this.BtnClose.TabIndex = 18;
            this.BtnClose.Text = "关闭";
            this.BtnClose.UseVisualStyleBackColor = true;
            this.BtnClose.Click += new System.EventHandler(this.BtnClose_Click);
            // 
            // BtnStopAcq
            // 
            this.BtnStopAcq.Location = new System.Drawing.Point(25, 513);
            this.BtnStopAcq.Name = "BtnStopAcq";
            this.BtnStopAcq.Size = new System.Drawing.Size(142, 44);
            this.BtnStopAcq.TabIndex = 17;
            this.BtnStopAcq.Text = "停止采集";
            this.BtnStopAcq.UseVisualStyleBackColor = true;
            this.BtnStopAcq.Click += new System.EventHandler(this.BtnStopAcq_Click);
            // 
            // BtnStartAcq
            // 
            this.BtnStartAcq.Location = new System.Drawing.Point(25, 431);
            this.BtnStartAcq.Name = "BtnStartAcq";
            this.BtnStartAcq.Size = new System.Drawing.Size(142, 44);
            this.BtnStartAcq.TabIndex = 16;
            this.BtnStartAcq.Text = "开始采集";
            this.BtnStartAcq.UseVisualStyleBackColor = true;
            this.BtnStartAcq.Click += new System.EventHandler(this.BtnStartAcq_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(25, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(149, 12);
            this.label1.TabIndex = 31;
            this.label1.Text = "注：参数为SnapShot模式时";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(47, 48);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(137, 12);
            this.label2.TabIndex = 32;
            this.label2.Text = "结束数据转换后输出图像";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(23, 109);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(53, 12);
            this.label3.TabIndex = 33;
            this.label3.Text = "图像宽度";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(23, 173);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(101, 12);
            this.label4.TabIndex = 34;
            this.label4.Text = "待测物体移动方向";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(23, 232);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(77, 12);
            this.label5.TabIndex = 35;
            this.label5.Text = "触发移动间距";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(23, 296);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(77, 12);
            this.label6.TabIndex = 36;
            this.label6.Text = "DTDI图像模式";
            // 
            // ExpectSize
            // 
            this.ExpectSize.Location = new System.Drawing.Point(46, 132);
            this.ExpectSize.Name = "ExpectSize";
            this.ExpectSize.Size = new System.Drawing.Size(121, 21);
            this.ExpectSize.TabIndex = 37;
            // 
            // MotionStep
            // 
            this.MotionStep.Location = new System.Drawing.Point(46, 257);
            this.MotionStep.Name = "MotionStep";
            this.MotionStep.Size = new System.Drawing.Size(121, 21);
            this.MotionStep.TabIndex = 38;
            // 
            // MotionDirect
            // 
            this.MotionDirect.FormattingEnabled = true;
            this.MotionDirect.Location = new System.Drawing.Point(46, 198);
            this.MotionDirect.Name = "MotionDirect";
            this.MotionDirect.Size = new System.Drawing.Size(121, 20);
            this.MotionDirect.TabIndex = 39;
            // 
            // ImageMode
            // 
            this.ImageMode.FormattingEnabled = true;
            this.ImageMode.Location = new System.Drawing.Point(46, 327);
            this.ImageMode.Name = "ImageMode";
            this.ImageMode.Size = new System.Drawing.Size(121, 20);
            this.ImageMode.TabIndex = 40;
            // 
            // DTDIContinueDlg
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1044, 679);
            this.Controls.Add(this.ImageMode);
            this.Controls.Add(this.MotionDirect);
            this.Controls.Add(this.MotionStep);
            this.Controls.Add(this.ExpectSize);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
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
            this.Name = "DTDIContinueDlg";
            this.Text = "DTDIContinue";
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_L)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_W)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numeric_WindowL)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numeric_WindowW)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PicImage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TrackBar trackBar_L;
        private System.Windows.Forms.TrackBar trackBar_W;
        private System.Windows.Forms.Label labelL;
        private System.Windows.Forms.NumericUpDown numeric_WindowL;
        private System.Windows.Forms.Label labelW;
        private System.Windows.Forms.NumericUpDown numeric_WindowW;
        private System.Windows.Forms.Button btnAutoWL;
        private System.Windows.Forms.PictureBox PicImage;
        private System.Windows.Forms.TextBox TextTotal;
        private System.Windows.Forms.TextBox TextFPS;
        private System.Windows.Forms.Label LableTotal;
        private System.Windows.Forms.Label LabelFPS;
        private System.Windows.Forms.Button BtnClose;
        private System.Windows.Forms.Button BtnStopAcq;
        private System.Windows.Forms.Button BtnStartAcq;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox ExpectSize;
        private System.Windows.Forms.TextBox MotionStep;
        private System.Windows.Forms.ComboBox MotionDirect;
        private System.Windows.Forms.ComboBox ImageMode;
    }
}

