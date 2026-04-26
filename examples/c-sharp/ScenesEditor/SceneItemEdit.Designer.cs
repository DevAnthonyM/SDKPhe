namespace ScenesEditor
{
    partial class SceneItemEdit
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
            this.label1 = new System.Windows.Forms.Label();
            this.textSecneName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbSceneClassify = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.listAppItem = new System.Windows.Forms.ListBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.textItemDesc = new System.Windows.Forms.TextBox();
            this.listBakItem = new System.Windows.Forms.ListBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.textItemVal = new System.Windows.Forms.TextBox();
            this.btnItemDelete = new System.Windows.Forms.Button();
            this.btnAddItem = new System.Windows.Forms.Button();
            this.btnItemOK = new System.Windows.Forms.Button();
            this.btnItemCancel = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "场景名称";
            // 
            // textSecneName
            // 
            this.textSecneName.Location = new System.Drawing.Point(15, 33);
            this.textSecneName.Name = "textSecneName";
            this.textSecneName.Size = new System.Drawing.Size(438, 21);
            this.textSecneName.TabIndex = 1;
            this.textSecneName.TextChanged += new System.EventHandler(this.SceneName_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(13, 68);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 12);
            this.label2.TabIndex = 2;
            this.label2.Text = "场景分类";
            // 
            // cmbSceneClassify
            // 
            this.cmbSceneClassify.FormattingEnabled = true;
            this.cmbSceneClassify.Location = new System.Drawing.Point(15, 88);
            this.cmbSceneClassify.Name = "cmbSceneClassify";
            this.cmbSceneClassify.Size = new System.Drawing.Size(162, 20);
            this.cmbSceneClassify.TabIndex = 3;
            this.cmbSceneClassify.SelectedIndexChanged += new System.EventHandler(this.SceneClassify_SelectionChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(13, 123);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(65, 12);
            this.label3.TabIndex = 4;
            this.label3.Text = "启用的配置";
            // 
            // listAppItem
            // 
            this.listAppItem.FormattingEnabled = true;
            this.listAppItem.ItemHeight = 12;
            this.listAppItem.Location = new System.Drawing.Point(13, 146);
            this.listAppItem.Name = "listAppItem";
            this.listAppItem.Size = new System.Drawing.Size(164, 364);
            this.listAppItem.TabIndex = 5;
            this.listAppItem.SelectedValueChanged += new System.EventHandler(this.listAppItem_SelectionChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.textItemDesc);
            this.groupBox1.Location = new System.Drawing.Point(213, 140);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(239, 217);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            // 
            // textItemDesc
            // 
            this.textItemDesc.Location = new System.Drawing.Point(6, 14);
            this.textItemDesc.Multiline = true;
            this.textItemDesc.Name = "textItemDesc";
            this.textItemDesc.ReadOnly = true;
            this.textItemDesc.Size = new System.Drawing.Size(227, 197);
            this.textItemDesc.TabIndex = 1;
            // 
            // listBakItem
            // 
            this.listBakItem.FormattingEnabled = true;
            this.listBakItem.ItemHeight = 12;
            this.listBakItem.Location = new System.Drawing.Point(490, 146);
            this.listBakItem.Name = "listBakItem";
            this.listBakItem.Size = new System.Drawing.Size(164, 364);
            this.listBakItem.TabIndex = 7;
            this.listBakItem.SelectedValueChanged += new System.EventHandler(this.listBakItem_SelectionChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(488, 123);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(65, 12);
            this.label4.TabIndex = 8;
            this.label4.Text = "备选的配置";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(243, 382);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(41, 12);
            this.label5.TabIndex = 9;
            this.label5.Text = "选项值";
            // 
            // textItemVal
            // 
            this.textItemVal.Location = new System.Drawing.Point(309, 378);
            this.textItemVal.Name = "textItemVal";
            this.textItemVal.Size = new System.Drawing.Size(100, 21);
            this.textItemVal.TabIndex = 10;
            this.textItemVal.TextChanged += new System.EventHandler(this.itemVal_TextChanged);
            // 
            // btnItemDelete
            // 
            this.btnItemDelete.Location = new System.Drawing.Point(245, 418);
            this.btnItemDelete.Name = "btnItemDelete";
            this.btnItemDelete.Size = new System.Drawing.Size(164, 35);
            this.btnItemDelete.TabIndex = 11;
            this.btnItemDelete.Text = "删除- - - - - ->";
            this.btnItemDelete.UseVisualStyleBackColor = true;
            this.btnItemDelete.Click += new System.EventHandler(this.btnItemDelete_Click);
            // 
            // btnAddItem
            // 
            this.btnAddItem.Location = new System.Drawing.Point(245, 475);
            this.btnAddItem.Name = "btnAddItem";
            this.btnAddItem.Size = new System.Drawing.Size(164, 35);
            this.btnAddItem.TabIndex = 12;
            this.btnAddItem.Text = "<- - - - - -添加";
            this.btnAddItem.UseVisualStyleBackColor = true;
            this.btnAddItem.Click += new System.EventHandler(this.btnAddItem_Click);
            // 
            // btnItemOK
            // 
            this.btnItemOK.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnItemOK.Location = new System.Drawing.Point(159, 546);
            this.btnItemOK.Name = "btnItemOK";
            this.btnItemOK.Size = new System.Drawing.Size(95, 40);
            this.btnItemOK.TabIndex = 13;
            this.btnItemOK.Text = "确定";
            this.btnItemOK.UseVisualStyleBackColor = true;
            this.btnItemOK.Click += new System.EventHandler(this.btnItemOK_Click);
            // 
            // btnItemCancel
            // 
            this.btnItemCancel.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnItemCancel.Location = new System.Drawing.Point(381, 546);
            this.btnItemCancel.Name = "btnItemCancel";
            this.btnItemCancel.Size = new System.Drawing.Size(95, 40);
            this.btnItemCancel.TabIndex = 14;
            this.btnItemCancel.Text = "取消";
            this.btnItemCancel.UseVisualStyleBackColor = true;
            this.btnItemCancel.Click += new System.EventHandler(this.btnItemCancel_Click);
            // 
            // SceneItemEdit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(666, 601);
            this.Controls.Add(this.btnItemCancel);
            this.Controls.Add(this.btnItemOK);
            this.Controls.Add(this.btnAddItem);
            this.Controls.Add(this.btnItemDelete);
            this.Controls.Add(this.textItemVal);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.listBakItem);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.listAppItem);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cmbSceneClassify);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textSecneName);
            this.Controls.Add(this.label1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SceneItemEdit";
            this.Text = "场景条目编辑";
            this.Load += new System.EventHandler(this.SceneItemEdit_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textSecneName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbSceneClassify;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ListBox listAppItem;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ListBox listBakItem;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textItemVal;
        private System.Windows.Forms.TextBox textItemDesc;
        private System.Windows.Forms.Button btnItemDelete;
        private System.Windows.Forms.Button btnAddItem;
        private System.Windows.Forms.Button btnItemOK;
        private System.Windows.Forms.Button btnItemCancel;
    }
}