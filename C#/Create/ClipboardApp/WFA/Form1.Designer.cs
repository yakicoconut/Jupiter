namespace WFA
{
    partial class Form1
    {
        /// <summary>
        /// 必要なデザイナー変数です。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 使用中のリソースをすべてクリーンアップします。
        /// </summary>
        /// <param name="disposing">マネージ リソースが破棄される場合 true、破棄されない場合は false です。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows フォーム デザイナーで生成されたコード

        /// <summary>
        /// デザイナー サポートに必要なメソッドです。このメソッドの内容を
        /// コード エディターで変更しないでください。
        /// </summary>
        private void InitializeComponent()
        {
      this.components = new System.ComponentModel.Container();
      System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
      this.btCopy = new System.Windows.Forms.Button();
      this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
      this.ToolStripMenuItem不透明度 = new System.Windows.Forms.ToolStripMenuItem();
      this.ToolStripMenuItem不透明度_上げ = new System.Windows.Forms.ToolStripMenuItem();
      this.ToolStripMenuItem不透明度_下げ = new System.Windows.Forms.ToolStripMenuItem();
      this.ToolStripMenuItem最前面 = new System.Windows.Forms.ToolStripMenuItem();
      this.notifyIcon1 = new System.Windows.Forms.NotifyIcon(this.components);
      this.btSaveVal = new System.Windows.Forms.Button();
      this.btOpenExplorer = new System.Windows.Forms.Button();
      this.gbGetPath = new System.Windows.Forms.GroupBox();
      this.cbSelectMode = new System.Windows.Forms.ComboBox();
      this.lbCopyComp = new System.Windows.Forms.Label();
      this.cbIsDirPathMode = new System.Windows.Forms.CheckBox();
      this.cbCopyTgt = new System.Windows.Forms.ComboBox();
      this.btCopyTgtEdit = new System.Windows.Forms.Button();
      this.cbRvlv = new System.Windows.Forms.CheckBox();
      this.cbActvPrc = new System.Windows.Forms.CheckBox();
      this.cbxActvPrc = new System.Windows.Forms.ComboBox();
      this.cbPlayKeySend = new System.Windows.Forms.CheckBox();
      this.tbKeyLstFile = new System.Windows.Forms.TextBox();
      this.btnKeyLstFile = new System.Windows.Forms.Button();
      this.contextMenuStrip1.SuspendLayout();
      this.gbGetPath.SuspendLayout();
      this.SuspendLayout();
      // 
      // btCopy
      // 
      this.btCopy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
      this.btCopy.Location = new System.Drawing.Point(164, 120);
      this.btCopy.Name = "btCopy";
      this.btCopy.Size = new System.Drawing.Size(75, 23);
      this.btCopy.TabIndex = 6;
      this.btCopy.TabStop = false;
      this.btCopy.Text = "Copy";
      this.btCopy.UseVisualStyleBackColor = true;
      this.btCopy.Click += new System.EventHandler(this.btCopy_Click);
      // 
      // contextMenuStrip1
      // 
      this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolStripMenuItem不透明度,
            this.ToolStripMenuItem最前面});
      this.contextMenuStrip1.Name = "contextMenuStrip1";
      this.contextMenuStrip1.Size = new System.Drawing.Size(123, 48);
      // 
      // ToolStripMenuItem不透明度
      // 
      this.ToolStripMenuItem不透明度.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolStripMenuItem不透明度_上げ,
            this.ToolStripMenuItem不透明度_下げ});
      this.ToolStripMenuItem不透明度.Name = "ToolStripMenuItem不透明度";
      this.ToolStripMenuItem不透明度.Size = new System.Drawing.Size(122, 22);
      this.ToolStripMenuItem不透明度.Text = "不透明度";
      this.ToolStripMenuItem不透明度.Click += new System.EventHandler(this.ToolStripMenuItem不透明度_Click);
      // 
      // ToolStripMenuItem不透明度_上げ
      // 
      this.ToolStripMenuItem不透明度_上げ.Name = "ToolStripMenuItem不透明度_上げ";
      this.ToolStripMenuItem不透明度_上げ.Size = new System.Drawing.Size(96, 22);
      this.ToolStripMenuItem不透明度_上げ.Text = "上げ";
      this.ToolStripMenuItem不透明度_上げ.Click += new System.EventHandler(this.ToolStripMenuItem不透明度_上げ_Click);
      // 
      // ToolStripMenuItem不透明度_下げ
      // 
      this.ToolStripMenuItem不透明度_下げ.Name = "ToolStripMenuItem不透明度_下げ";
      this.ToolStripMenuItem不透明度_下げ.Size = new System.Drawing.Size(96, 22);
      this.ToolStripMenuItem不透明度_下げ.Text = "下げ";
      this.ToolStripMenuItem不透明度_下げ.Click += new System.EventHandler(this.ToolStripMenuItem不透明度_下げ_Click);
      // 
      // ToolStripMenuItem最前面
      // 
      this.ToolStripMenuItem最前面.Name = "ToolStripMenuItem最前面";
      this.ToolStripMenuItem最前面.Size = new System.Drawing.Size(122, 22);
      this.ToolStripMenuItem最前面.Text = "最前面";
      this.ToolStripMenuItem最前面.Click += new System.EventHandler(this.ToolStripMenuItem最前面_Click);
      // 
      // notifyIcon1
      // 
      this.notifyIcon1.Icon = ((System.Drawing.Icon)(resources.GetObject("notifyIcon1.Icon")));
      this.notifyIcon1.Text = "notifyIcon1";
      this.notifyIcon1.Visible = true;
      this.notifyIcon1.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.notifyIcon1_MouseDoubleClick);
      // 
      // btSaveVal
      // 
      this.btSaveVal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
      this.btSaveVal.Location = new System.Drawing.Point(149, 148);
      this.btSaveVal.Name = "btSaveVal";
      this.btSaveVal.Size = new System.Drawing.Size(51, 23);
      this.btSaveVal.TabIndex = 21;
      this.btSaveVal.TabStop = false;
      this.btSaveVal.Text = "値保存";
      this.btSaveVal.UseVisualStyleBackColor = true;
      this.btSaveVal.Click += new System.EventHandler(this.btSaveVal_Click);
      // 
      // btOpenExplorer
      // 
      this.btOpenExplorer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
      this.btOpenExplorer.Location = new System.Drawing.Point(206, 148);
      this.btOpenExplorer.Name = "btOpenExplorer";
      this.btOpenExplorer.Size = new System.Drawing.Size(33, 23);
      this.btOpenExplorer.TabIndex = 22;
      this.btOpenExplorer.TabStop = false;
      this.btOpenExplorer.Text = "開く";
      this.btOpenExplorer.UseVisualStyleBackColor = true;
      this.btOpenExplorer.Click += new System.EventHandler(this.btOpenExplorer_Click);
      // 
      // gbGetPath
      // 
      this.gbGetPath.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.gbGetPath.Controls.Add(this.cbSelectMode);
      this.gbGetPath.Controls.Add(this.lbCopyComp);
      this.gbGetPath.Location = new System.Drawing.Point(15, 34);
      this.gbGetPath.Name = "gbGetPath";
      this.gbGetPath.Size = new System.Drawing.Size(224, 82);
      this.gbGetPath.TabIndex = 23;
      this.gbGetPath.TabStop = false;
      this.gbGetPath.DragDrop += new System.Windows.Forms.DragEventHandler(this.gbGetPath_DragDrop);
      this.gbGetPath.DragEnter += new System.Windows.Forms.DragEventHandler(this.gbGetPath_DragEnter);
      // 
      // cbSelectMode
      // 
      this.cbSelectMode.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.cbSelectMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.cbSelectMode.FormattingEnabled = true;
      this.cbSelectMode.Location = new System.Drawing.Point(18, 0);
      this.cbSelectMode.Name = "cbSelectMode";
      this.cbSelectMode.Size = new System.Drawing.Size(188, 20);
      this.cbSelectMode.TabIndex = 1;
      // 
      // lbCopyComp
      // 
      this.lbCopyComp.AutoSize = true;
      this.lbCopyComp.Location = new System.Drawing.Point(16, 33);
      this.lbCopyComp.Name = "lbCopyComp";
      this.lbCopyComp.Size = new System.Drawing.Size(0, 12);
      this.lbCopyComp.TabIndex = 0;
      // 
      // cbIsDirPathMode
      // 
      this.cbIsDirPathMode.AutoSize = true;
      this.cbIsDirPathMode.Location = new System.Drawing.Point(15, 12);
      this.cbIsDirPathMode.Name = "cbIsDirPathMode";
      this.cbIsDirPathMode.Size = new System.Drawing.Size(87, 16);
      this.cbIsDirPathMode.TabIndex = 24;
      this.cbIsDirPathMode.Text = "フォルダモード";
      this.cbIsDirPathMode.UseVisualStyleBackColor = true;
      // 
      // cbCopyTgt
      // 
      this.cbCopyTgt.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.cbCopyTgt.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.cbCopyTgt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
      this.cbCopyTgt.FormattingEnabled = true;
      this.cbCopyTgt.Location = new System.Drawing.Point(12, 122);
      this.cbCopyTgt.Name = "cbCopyTgt";
      this.cbCopyTgt.Size = new System.Drawing.Size(143, 20);
      this.cbCopyTgt.TabIndex = 25;
      // 
      // btCopyTgtEdit
      // 
      this.btCopyTgtEdit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
      this.btCopyTgtEdit.Location = new System.Drawing.Point(12, 148);
      this.btCopyTgtEdit.Name = "btCopyTgtEdit";
      this.btCopyTgtEdit.Size = new System.Drawing.Size(39, 23);
      this.btCopyTgtEdit.TabIndex = 26;
      this.btCopyTgtEdit.TabStop = false;
      this.btCopyTgtEdit.Text = "編集";
      this.btCopyTgtEdit.UseVisualStyleBackColor = true;
      this.btCopyTgtEdit.Click += new System.EventHandler(this.btCopyTgtEdit_Click);
      // 
      // cbRvlv
      // 
      this.cbRvlv.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
      this.cbRvlv.AutoSize = true;
      this.cbRvlv.Checked = true;
      this.cbRvlv.CheckState = System.Windows.Forms.CheckState.Checked;
      this.cbRvlv.Location = new System.Drawing.Point(53, 152);
      this.cbRvlv.Name = "cbRvlv";
      this.cbRvlv.Size = new System.Drawing.Size(48, 16);
      this.cbRvlv.TabIndex = 27;
      this.cbRvlv.Text = "回転";
      this.cbRvlv.UseVisualStyleBackColor = true;
      // 
      // cbActvPrc
      // 
      this.cbActvPrc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
      this.cbActvPrc.AutoSize = true;
      this.cbActvPrc.Location = new System.Drawing.Point(12, 176);
      this.cbActvPrc.Name = "cbActvPrc";
      this.cbActvPrc.Size = new System.Drawing.Size(15, 14);
      this.cbActvPrc.TabIndex = 28;
      this.cbActvPrc.UseVisualStyleBackColor = true;
      // 
      // cbxActvPrc
      // 
      this.cbxActvPrc.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.cbxActvPrc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.cbxActvPrc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
      this.cbxActvPrc.FormattingEnabled = true;
      this.cbxActvPrc.Location = new System.Drawing.Point(33, 173);
      this.cbxActvPrc.Name = "cbxActvPrc";
      this.cbxActvPrc.Size = new System.Drawing.Size(204, 20);
      this.cbxActvPrc.TabIndex = 29;
      this.cbxActvPrc.DropDown += new System.EventHandler(this.cbxActvPrc_DropDown);
      // 
      // cbPlayKeySend
      // 
      this.cbPlayKeySend.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
      this.cbPlayKeySend.AutoSize = true;
      this.cbPlayKeySend.Location = new System.Drawing.Point(12, 202);
      this.cbPlayKeySend.Name = "cbPlayKeySend";
      this.cbPlayKeySend.Size = new System.Drawing.Size(15, 14);
      this.cbPlayKeySend.TabIndex = 30;
      this.cbPlayKeySend.UseVisualStyleBackColor = true;
      // 
      // tbKeyLstFile
      // 
      this.tbKeyLstFile.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.tbKeyLstFile.Location = new System.Drawing.Point(33, 199);
      this.tbKeyLstFile.Name = "tbKeyLstFile";
      this.tbKeyLstFile.Size = new System.Drawing.Size(167, 19);
      this.tbKeyLstFile.TabIndex = 31;
      this.tbKeyLstFile.Text = "KeyPlayLst\\KeyPlay_001.txt";
      // 
      // btnKeyLstFile
      // 
      this.btnKeyLstFile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
      this.btnKeyLstFile.Location = new System.Drawing.Point(206, 197);
      this.btnKeyLstFile.Name = "btnKeyLstFile";
      this.btnKeyLstFile.Size = new System.Drawing.Size(33, 23);
      this.btnKeyLstFile.TabIndex = 32;
      this.btnKeyLstFile.TabStop = false;
      this.btnKeyLstFile.Text = "開く";
      this.btnKeyLstFile.UseVisualStyleBackColor = true;
      this.btnKeyLstFile.Click += new System.EventHandler(this.btnKeyLstFile_Click);
      // 
      // Form1
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(249, 225);
      this.ContextMenuStrip = this.contextMenuStrip1;
      this.Controls.Add(this.btnKeyLstFile);
      this.Controls.Add(this.tbKeyLstFile);
      this.Controls.Add(this.cbPlayKeySend);
      this.Controls.Add(this.cbxActvPrc);
      this.Controls.Add(this.cbActvPrc);
      this.Controls.Add(this.cbRvlv);
      this.Controls.Add(this.btCopyTgtEdit);
      this.Controls.Add(this.cbCopyTgt);
      this.Controls.Add(this.cbIsDirPathMode);
      this.Controls.Add(this.gbGetPath);
      this.Controls.Add(this.btOpenExplorer);
      this.Controls.Add(this.btSaveVal);
      this.Controls.Add(this.btCopy);
      this.Name = "Form1";
      this.Text = "Form1";
      this.Load += new System.EventHandler(this.Form1_Load);
      this.SizeChanged += new System.EventHandler(this.Form1_SizeChanged);
      this.DoubleClick += new System.EventHandler(this.Form1_DoubleClick);
      this.contextMenuStrip1.ResumeLayout(false);
      this.gbGetPath.ResumeLayout(false);
      this.gbGetPath.PerformLayout();
      this.ResumeLayout(false);
      this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btCopy;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItem不透明度;
        private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItem不透明度_上げ;
        private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItem不透明度_下げ;
        private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItem最前面;
        private System.Windows.Forms.NotifyIcon notifyIcon1;
        private System.Windows.Forms.Button btSaveVal;
        private System.Windows.Forms.Button btOpenExplorer;
    private System.Windows.Forms.GroupBox gbGetPath;
    private System.Windows.Forms.CheckBox cbIsDirPathMode;
    private System.Windows.Forms.Label lbCopyComp;
    private System.Windows.Forms.ComboBox cbSelectMode;
    private System.Windows.Forms.ComboBox cbCopyTgt;
    private System.Windows.Forms.Button btCopyTgtEdit;
    private System.Windows.Forms.CheckBox cbRvlv;
    private System.Windows.Forms.CheckBox cbActvPrc;
    private System.Windows.Forms.ComboBox cbxActvPrc;
    private System.Windows.Forms.CheckBox cbPlayKeySend;
    private System.Windows.Forms.TextBox tbKeyLstFile;
    private System.Windows.Forms.Button btnKeyLstFile;
  }
}

