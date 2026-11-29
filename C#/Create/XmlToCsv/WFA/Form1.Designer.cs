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
      this.btXmlToCsv = new System.Windows.Forms.Button();
      this.tbTgtPath = new System.Windows.Forms.TextBox();
      this.btCsvToXml = new System.Windows.Forms.Button();
      this.cbChcp = new System.Windows.Forms.ComboBox();
      this.btHtmlToXml = new System.Windows.Forms.Button();
      this.cbXCApnd = new System.Windows.Forms.CheckBox();
      this.SuspendLayout();
      // 
      // btXmlToCsv
      // 
      this.btXmlToCsv.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
      this.btXmlToCsv.Location = new System.Drawing.Point(199, 83);
      this.btXmlToCsv.Name = "btXmlToCsv";
      this.btXmlToCsv.Size = new System.Drawing.Size(75, 23);
      this.btXmlToCsv.TabIndex = 2;
      this.btXmlToCsv.Text = "XML→CSV";
      this.btXmlToCsv.UseVisualStyleBackColor = true;
      this.btXmlToCsv.Click += new System.EventHandler(this.btXmlToCsv_Click);
      // 
      // tbTgtPath
      // 
      this.tbTgtPath.AllowDrop = true;
      this.tbTgtPath.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.tbTgtPath.Location = new System.Drawing.Point(12, 12);
      this.tbTgtPath.Name = "tbTgtPath";
      this.tbTgtPath.ScrollBars = System.Windows.Forms.ScrollBars.Both;
      this.tbTgtPath.Size = new System.Drawing.Size(342, 19);
      this.tbTgtPath.TabIndex = 4;
      this.tbTgtPath.DragDrop += new System.Windows.Forms.DragEventHandler(this.tbTgtPath_DragDrop);
      this.tbTgtPath.DragEnter += new System.Windows.Forms.DragEventHandler(this.tbTgtPath_DragEnter);
      // 
      // btCsvToXml
      // 
      this.btCsvToXml.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
      this.btCsvToXml.Location = new System.Drawing.Point(280, 83);
      this.btCsvToXml.Name = "btCsvToXml";
      this.btCsvToXml.Size = new System.Drawing.Size(75, 23);
      this.btCsvToXml.TabIndex = 3;
      this.btCsvToXml.Text = "CSV→XML";
      this.btCsvToXml.UseVisualStyleBackColor = true;
      this.btCsvToXml.Click += new System.EventHandler(this.btCsvToXml_Click);
      // 
      // cbChcp
      // 
      this.cbChcp.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
      this.cbChcp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.cbChcp.FormattingEnabled = true;
      this.cbChcp.ItemHeight = 12;
      this.cbChcp.Location = new System.Drawing.Point(11, 85);
      this.cbChcp.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
      this.cbChcp.Name = "cbChcp";
      this.cbChcp.Size = new System.Drawing.Size(87, 20);
      this.cbChcp.TabIndex = 20;
      // 
      // btHtmlToXml
      // 
      this.btHtmlToXml.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
      this.btHtmlToXml.Location = new System.Drawing.Point(102, 83);
      this.btHtmlToXml.Name = "btHtmlToXml";
      this.btHtmlToXml.Size = new System.Drawing.Size(91, 23);
      this.btHtmlToXml.TabIndex = 1;
      this.btHtmlToXml.Text = "HTML→XML";
      this.btHtmlToXml.UseVisualStyleBackColor = true;
      this.btHtmlToXml.Click += new System.EventHandler(this.btHtmlToXml_Click);
      // 
      // cbXCApnd
      // 
      this.cbXCApnd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
      this.cbXCApnd.AutoSize = true;
      this.cbXCApnd.Location = new System.Drawing.Point(214, 61);
      this.cbXCApnd.Name = "cbXCApnd";
      this.cbXCApnd.Size = new System.Drawing.Size(48, 16);
      this.cbXCApnd.TabIndex = 22;
      this.cbXCApnd.Text = "追記";
      this.cbXCApnd.UseVisualStyleBackColor = true;
      // 
      // Form1
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(360, 118);
      this.Controls.Add(this.cbXCApnd);
      this.Controls.Add(this.btHtmlToXml);
      this.Controls.Add(this.cbChcp);
      this.Controls.Add(this.btCsvToXml);
      this.Controls.Add(this.tbTgtPath);
      this.Controls.Add(this.btXmlToCsv);
      this.MinimumSize = new System.Drawing.Size(351, 125);
      this.Name = "Form1";
      this.Text = "Form1";
      this.Load += new System.EventHandler(this.Form1_Load);
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Button btXmlToCsv;
    private System.Windows.Forms.TextBox tbTgtPath;
    private System.Windows.Forms.Button btCsvToXml;
    private System.Windows.Forms.ComboBox cbChcp;
    private System.Windows.Forms.Button btHtmlToXml;
    private System.Windows.Forms.CheckBox cbXCApnd;
  }
}

