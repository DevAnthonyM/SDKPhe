namespace QuickAcq
{
    partial class LoadScenesDlg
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
            this.cmbSceneList = new System.Windows.Forms.ComboBox();
            this.Label_Scenes = new System.Windows.Forms.Label();
            this.BtnAppScene = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.textImgOffsetY = new System.Windows.Forms.TextBox();
            this.textImgOffsetX = new System.Windows.Forms.TextBox();
            this.textImgHeight = new System.Windows.Forms.TextBox();
            this.textImgWidth = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.textBinningMode = new System.Windows.Forms.TextBox();
            this.textGain = new System.Windows.Forms.TextBox();
            this.textFPSSet = new System.Windows.Forms.TextBox();
            this.textAcqType = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.PicImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numeric_WindowW)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numeric_WindowL)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_W)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_L)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // BtnStartAcq
            // 
            this.BtnStartAcq.Location = new System.Drawing.Point(44, 446);
            this.BtnStartAcq.Name = "BtnStartAcq";
            this.BtnStartAcq.Size = new System.Drawing.Size(142, 44);
            this.BtnStartAcq.TabIndex = 0;
            this.BtnStartAcq.Text = "开始采集";
            this.BtnStartAcq.UseVisualStyleBackColor = true;
            this.BtnStartAcq.Click += new System.EventHandler(this.BtnStartAcq_Click);
            // 
            // BtnStopAcq
            // 
            this.BtnStopAcq.Location = new System.Drawing.Point(44, 511);
            this.BtnStopAcq.Name = "BtnStopAcq";
            this.BtnStopAcq.Size = new System.Drawing.Size(142, 44);
            this.BtnStopAcq.TabIndex = 1;
            this.BtnStopAcq.Text = "停止采集";
            this.BtnStopAcq.UseVisualStyleBackColor = true;
            this.BtnStopAcq.Click += new System.EventHandler(this.BtnStopAcq_Click);
            // 
            // BtnClose
            // 
            this.BtnClose.Location = new System.Drawing.Point(44, 575);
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
            this.LabelFPS.Location = new System.Drawing.Point(215, 17);
            this.LabelFPS.Name = "LabelFPS";
            this.LabelFPS.Size = new System.Drawing.Size(41, 12);
            this.LabelFPS.TabIndex = 3;
            this.LabelFPS.Text = "帧率：";
            // 
            // LableTotal
            // 
            this.LableTotal.AutoSize = true;
            this.LableTotal.Location = new System.Drawing.Point(367, 16);
            this.LableTotal.Name = "LableTotal";
            this.LableTotal.Size = new System.Drawing.Size(41, 12);
            this.LableTotal.TabIndex = 4;
            this.LableTotal.Text = "帧数：";
            // 
            // TextFPS
            // 
            this.TextFPS.Location = new System.Drawing.Point(263, 12);
            this.TextFPS.Name = "TextFPS";
            this.TextFPS.ReadOnly = true;
            this.TextFPS.Size = new System.Drawing.Size(59, 21);
            this.TextFPS.TabIndex = 5;
            // 
            // TextTotal
            // 
            this.TextTotal.Location = new System.Drawing.Point(414, 11);
            this.TextTotal.Name = "TextTotal";
            this.TextTotal.ReadOnly = true;
            this.TextTotal.Size = new System.Drawing.Size(59, 21);
            this.TextTotal.TabIndex = 6;
            // 
            // PicImage
            // 
            this.PicImage.Location = new System.Drawing.Point(213, 120);
            this.PicImage.Name = "PicImage";
            this.PicImage.Size = new System.Drawing.Size(816, 499);
            this.PicImage.TabIndex = 7;
            this.PicImage.TabStop = false;
            // 
            // btnAutoWL
            // 
            this.btnAutoWL.Location = new System.Drawing.Point(247, 56);
            this.btnAutoWL.Name = "btnAutoWL";
            this.btnAutoWL.Size = new System.Drawing.Size(105, 23);
            this.btnAutoWL.TabIndex = 20;
            this.btnAutoWL.Text = "自动窗宽窗位";
            this.btnAutoWL.UseVisualStyleBackColor = true;
            this.btnAutoWL.Click += new System.EventHandler(this.btnAutoWL_Click);
            // 
            // numeric_WindowW
            // 
            this.numeric_WindowW.Location = new System.Drawing.Point(601, 7);
            this.numeric_WindowW.Maximum = new decimal(new int[] {
            65536,
            0,
            0,
            0});
            this.numeric_WindowW.Name = "numeric_WindowW";
            this.numeric_WindowW.Size = new System.Drawing.Size(60, 21);
            this.numeric_WindowW.TabIndex = 21;
            this.numeric_WindowW.ValueChanged += new System.EventHandler(this.numeric_WindowW_ValueChanged);
            // 
            // labelW
            // 
            this.labelW.AutoSize = true;
            this.labelW.Location = new System.Drawing.Point(554, 12);
            this.labelW.Name = "labelW";
            this.labelW.Size = new System.Drawing.Size(41, 12);
            this.labelW.TabIndex = 22;
            this.labelW.Text = "窗宽：";
            // 
            // labelL
            // 
            this.labelL.AutoSize = true;
            this.labelL.Location = new System.Drawing.Point(815, 12);
            this.labelL.Name = "labelL";
            this.labelL.Size = new System.Drawing.Size(41, 12);
            this.labelL.TabIndex = 24;
            this.labelL.Text = "窗位：";
            // 
            // numeric_WindowL
            // 
            this.numeric_WindowL.Location = new System.Drawing.Point(862, 7);
            this.numeric_WindowL.Maximum = new decimal(new int[] {
            65536,
            0,
            0,
            0});
            this.numeric_WindowL.Name = "numeric_WindowL";
            this.numeric_WindowL.Size = new System.Drawing.Size(60, 21);
            this.numeric_WindowL.TabIndex = 23;
            this.numeric_WindowL.ValueChanged += new System.EventHandler(this.numeric_WindowL_ValueChanged);
            // 
            // trackBar_W
            // 
            this.trackBar_W.Location = new System.Drawing.Point(556, 56);
            this.trackBar_W.Maximum = 65536;
            this.trackBar_W.Name = "trackBar_W";
            this.trackBar_W.Size = new System.Drawing.Size(205, 45);
            this.trackBar_W.TabIndex = 25;
            this.trackBar_W.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trackBar_W.Scroll += new System.EventHandler(this.trackBar_W_Scroll);
            // 
            // trackBar_L
            // 
            this.trackBar_L.Location = new System.Drawing.Point(817, 56);
            this.trackBar_L.Maximum = 65536;
            this.trackBar_L.Name = "trackBar_L";
            this.trackBar_L.Size = new System.Drawing.Size(205, 45);
            this.trackBar_L.TabIndex = 26;
            this.trackBar_L.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trackBar_L.Scroll += new System.EventHandler(this.trackBar_L_Scroll);
            // 
            // cmbSceneList
            // 
            this.cmbSceneList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSceneList.FormattingEnabled = true;
            this.cmbSceneList.Location = new System.Drawing.Point(49, 59);
            this.cmbSceneList.Name = "cmbSceneList";
            this.cmbSceneList.Size = new System.Drawing.Size(142, 20);
            this.cmbSceneList.TabIndex = 8;
            // 
            // Label_Scenes
            // 
            this.Label_Scenes.AutoSize = true;
            this.Label_Scenes.Location = new System.Drawing.Point(13, 62);
            this.Label_Scenes.Name = "Label_Scenes";
            this.Label_Scenes.Size = new System.Drawing.Size(29, 12);
            this.Label_Scenes.TabIndex = 9;
            this.Label_Scenes.Text = "场景";
            // 
            // BtnAppScene
            // 
            this.BtnAppScene.Location = new System.Drawing.Point(116, 88);
            this.BtnAppScene.Name = "BtnAppScene";
            this.BtnAppScene.Size = new System.Drawing.Size(75, 23);
            this.BtnAppScene.TabIndex = 10;
            this.BtnAppScene.Text = "应用";
            this.BtnAppScene.UseVisualStyleBackColor = true;
            this.BtnAppScene.Click += new System.EventHandler(this.BtnAppScene_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 192);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 12);
            this.label1.TabIndex = 11;
            this.label1.Text = "BINNING模式";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(15, 228);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 12);
            this.label2.TabIndex = 12;
            this.label2.Text = "增益档位";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(17, 266);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(29, 12);
            this.label3.TabIndex = 13;
            this.label3.Text = "帧率";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.textImgOffsetY);
            this.groupBox1.Controls.Add(this.textImgOffsetX);
            this.groupBox1.Controls.Add(this.textImgHeight);
            this.groupBox1.Controls.Add(this.textImgWidth);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Location = new System.Drawing.Point(11, 281);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(180, 159);
            this.groupBox1.TabIndex = 14;
            this.groupBox1.TabStop = false;
            // 
            // textImgOffsetY
            // 
            this.textImgOffsetY.Location = new System.Drawing.Point(69, 124);
            this.textImgOffsetY.Name = "textImgOffsetY";
            this.textImgOffsetY.ReadOnly = true;
            this.textImgOffsetY.Size = new System.Drawing.Size(100, 21);
            this.textImgOffsetY.TabIndex = 7;
            // 
            // textImgOffsetX
            // 
            this.textImgOffsetX.Location = new System.Drawing.Point(69, 92);
            this.textImgOffsetX.Name = "textImgOffsetX";
            this.textImgOffsetX.ReadOnly = true;
            this.textImgOffsetX.Size = new System.Drawing.Size(100, 21);
            this.textImgOffsetX.TabIndex = 6;
            // 
            // textImgHeight
            // 
            this.textImgHeight.Location = new System.Drawing.Point(69, 59);
            this.textImgHeight.Name = "textImgHeight";
            this.textImgHeight.ReadOnly = true;
            this.textImgHeight.Size = new System.Drawing.Size(100, 21);
            this.textImgHeight.TabIndex = 5;
            // 
            // textImgWidth
            // 
            this.textImgWidth.Location = new System.Drawing.Point(69, 25);
            this.textImgWidth.Name = "textImgWidth";
            this.textImgWidth.ReadOnly = true;
            this.textImgWidth.Size = new System.Drawing.Size(100, 21);
            this.textImgWidth.TabIndex = 4;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(6, 127);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(59, 12);
            this.label7.TabIndex = 3;
            this.label7.Text = "Y方向偏置";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(6, 96);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(59, 12);
            this.label6.TabIndex = 2;
            this.label6.Text = "X方向偏置";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(8, 62);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(29, 12);
            this.label5.TabIndex = 1;
            this.label5.Text = "高度";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(8, 32);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(29, 12);
            this.label4.TabIndex = 0;
            this.label4.Text = "宽度";
            // 
            // textBinningMode
            // 
            this.textBinningMode.Location = new System.Drawing.Point(91, 188);
            this.textBinningMode.Name = "textBinningMode";
            this.textBinningMode.ReadOnly = true;
            this.textBinningMode.Size = new System.Drawing.Size(100, 21);
            this.textBinningMode.TabIndex = 15;
            // 
            // textGain
            // 
            this.textGain.Location = new System.Drawing.Point(91, 224);
            this.textGain.Name = "textGain";
            this.textGain.ReadOnly = true;
            this.textGain.Size = new System.Drawing.Size(100, 21);
            this.textGain.TabIndex = 16;
            // 
            // textFPSSet
            // 
            this.textFPSSet.Location = new System.Drawing.Point(91, 259);
            this.textFPSSet.Name = "textFPSSet";
            this.textFPSSet.ReadOnly = true;
            this.textFPSSet.Size = new System.Drawing.Size(100, 21);
            this.textFPSSet.TabIndex = 17;
            // 
            // textAcqType
            // 
            this.textAcqType.Location = new System.Drawing.Point(91, 148);
            this.textAcqType.Name = "textAcqType";
            this.textAcqType.ReadOnly = true;
            this.textAcqType.Size = new System.Drawing.Size(100, 21);
            this.textAcqType.TabIndex = 19;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(15, 152);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(53, 12);
            this.label8.TabIndex = 18;
            this.label8.Text = "采集模式";
            // 
            // LoadScenesDlg
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1055, 644);
            this.Controls.Add(this.trackBar_L);
            this.Controls.Add(this.trackBar_W);
            this.Controls.Add(this.labelL);
            this.Controls.Add(this.numeric_WindowL);
            this.Controls.Add(this.labelW);
            this.Controls.Add(this.numeric_WindowW);
            this.Controls.Add(this.btnAutoWL);
            this.Controls.Add(this.textAcqType);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.textFPSSet);
            this.Controls.Add(this.textGain);
            this.Controls.Add(this.textBinningMode);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.BtnAppScene);
            this.Controls.Add(this.Label_Scenes);
            this.Controls.Add(this.cmbSceneList);
            this.Controls.Add(this.PicImage);
            this.Controls.Add(this.TextTotal);
            this.Controls.Add(this.TextFPS);
            this.Controls.Add(this.LableTotal);
            this.Controls.Add(this.LabelFPS);
            this.Controls.Add(this.BtnClose);
            this.Controls.Add(this.BtnStopAcq);
            this.Controls.Add(this.BtnStartAcq);
            this.Name = "LoadScenesDlg";
            this.Text = "LoadScenes";
            ((System.ComponentModel.ISupportInitialize)(this.PicImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numeric_WindowW)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numeric_WindowL)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_W)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_L)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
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
        private System.Windows.Forms.ComboBox cmbSceneList;
        private System.Windows.Forms.Label Label_Scenes;
        private System.Windows.Forms.Button BtnAppScene;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox textImgWidth;
        private System.Windows.Forms.TextBox textImgHeight;
        private System.Windows.Forms.TextBox textImgOffsetX;
        private System.Windows.Forms.TextBox textImgOffsetY;
        private System.Windows.Forms.TextBox textBinningMode;
        private System.Windows.Forms.TextBox textGain;
        private System.Windows.Forms.TextBox textFPSSet;
        private System.Windows.Forms.TextBox textAcqType;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TrackBar trackBar_L;
        private System.Windows.Forms.TrackBar trackBar_W;
        private System.Windows.Forms.Label labelL;
        private System.Windows.Forms.NumericUpDown numeric_WindowL;
        private System.Windows.Forms.Label labelW;
        private System.Windows.Forms.NumericUpDown numeric_WindowW;
        private System.Windows.Forms.Button btnAutoWL;
    }
}

