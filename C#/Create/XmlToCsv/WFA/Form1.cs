using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using HtmlAgilityPack;
using Microsoft.VisualBasic.FileIO;

namespace WFA
{
  /// <summary>
  /// メインフォーム
  /// </summary>
  public partial class Form1 : Form
  {
    #region コンストラクタ
    /// <summary>
    /// コンストラクタ
    /// </summary>
    public Form1()
    {
      InitializeComponent();

      #region 【論理雛形】
      WFAComLogic WFACL = new WFAComLogic();
      // アプリ名設定
      Text = WFACL.GetAppName();
      #endregion

      // コンフィグ取得メソッド使用
      GetConfig();
    }
    #endregion

    #region コンフィグ取得メソッド
    /// <summary>
    /// コンフィグ取得メソッド
    /// </summary>
    private void GetConfig()
    {
      string hoge01 = _comLogic.GetConfigValue("Key01", "DefaultValue");
    }
    #endregion


    #region 宣言

    #region 起動モードenum
    /// <summary>
    /// 起動モードenum
    /// </summary>
    private enum LaunchMode
    {
      /// <summary>
      /// エラー
      /// </summary>
      ERR = 0,
      /// <summary>
      /// フォーム表示
      /// </summary>
      FORM,
      /// <summary>
      /// フォーム非表示_HTML→XML
      /// </summary>
      AUTO_HX,
      /// <summary>
      /// フォーム非表示_XML→CSV
      /// </summary>
      AUTO_XC,
      /// <summary>
      /// フォーム非表示_CSV→XML
      /// </summary>
      AUTO_CX,
      /// <summary>
      /// ヘルプ表示
      /// </summary>
      HELP
    }
    #endregion

    // 共通ロジッククラスインスタンス
    MCSComLogic _comLogic = new MCSComLogic();

    // StringReader設定
    XmlReaderSettings xmlSet;

    // タブ文字
    const char TAB = '\t';
    // カンマ文字
    const char COMM = ',';

    #endregion

    #region プロパティ

    // 自動実行用対象ファイルパス
    public string AutoTgtFilePath { get; set; }
    // 自動実行用文字コード(UTF8、SJISなど)
    public Encoding AutoChcp { get; set; }
    // 自動実行用モード(HX、XC、CX)
    public string AutoMode { get; set; }
    // 自動実行用出力ファイルパス
    public string AutoOutFilePath { get; set; }

    #endregion


    #region 初期設定メソッド
    /// <summary>
    /// 初期設定メソッド
    /// </summary>
    private void SetInit()
    {
      // 文字コードコンボボックス設定
      cbChcp.DataSource = new string[] { "UTF8", "SJIS", "UTF7", "BigEndianUnicode", "Unicode", "Default", "ASCII", "UTF32" };

      /* StringReader設定 */
      xmlSet = new XmlReaderSettings();
      // コメントを無視するかどうか
      // ※デフォルトもfalseだが明示的に設定
      xmlSet.IgnoreComments = false;
      // 処理命令(スタイルシートの宣言等)を無視するかどうか
      // ※デフォルトもfalseだが明示的に設定
      xmlSet.IgnoreProcessingInstructions = false;
      // 意味のない空白を無視するかどうか
      xmlSet.IgnoreWhitespace = true;
    }
    #endregion


    #region フォームロードイベント
    /// <summary>
    /// フォームロードイベント
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void Form1_Load(object sender, EventArgs e)
    {
      // コマンドライン引数取得
      string[] cmdArgAry = Environment.GetCommandLineArgs();

      // コマンドライン引数判定メソッド使用
      string errMsg = string.Empty;
      LaunchMode km = IsCrctCmdArg(cmdArgAry, out errMsg);
      switch (km)
      {
        case LaunchMode.ERR:
        case LaunchMode.HELP:
          MessageBox.Show(errMsg, "XmlToCsv");
          this.Close();
          break;
        case LaunchMode.FORM:
          // 初期設定メソッド使用
          SetInit();
          break;

        // 自動実行
        default:
          this.Hide();

          switch (km)
          {
            case LaunchMode.AUTO_HX:
              // HTML→XMLメソッド使用
              HtmlToXml(AutoTgtFilePath, AutoOutFilePath, AutoChcp);
              break;
            case LaunchMode.AUTO_XC:
              // XML→CSV処理メソッド使用
              // ※コマンドは出力ファイルを指定可能なため、追記フラグは固定
              XmlToCsv(AutoTgtFilePath, AutoOutFilePath, AutoChcp, true);
              break;
            case LaunchMode.AUTO_CX:
              // CSV→XMLボタン押下イベント使用
              CsvToXml(AutoTgtFilePath, AutoOutFilePath, AutoChcp);
              break;
          }

          this.Close();
          break;
      }
    }
    #endregion


    #region コマンドライン引数判定メソッド
    private LaunchMode IsCrctCmdArg(string[] cmdArgAry, out string errMsg)
    {
      // 参照引数初期化
      errMsg = string.Empty;
      // 返却用起動モード
      LaunchMode retLm = LaunchMode.ERR;

      // コマンドライン引数が空の場合
      if (cmdArgAry.Length == 1)
      {
        // フォーム表示起動
        return LaunchMode.FORM;
      }

      // ヘルプモード
      if (cmdArgAry.Contains("/?"))
      {
        errMsg = string.Format("HELP{0}  引数:対象ファイルパス 文字コード(UTF8、SJISなど) モード(HX、XC、CX) 出力ファイルパス", Environment.NewLine);
        return LaunchMode.HELP;
      }

      // コマンドライン引数が指定個数でない場合
      int argCnt = cmdArgAry.Length;
      if (argCnt != 5)
      {
        errMsg = string.Format("起動引数の数が一致しません:{0}", (argCnt - 1).ToString());
        return retLm;
      }

      // 対象ファイルパス
      AutoTgtFilePath = cmdArgAry[1];
      if (!File.Exists(AutoTgtFilePath))
      {
        errMsg = string.Format("対象ファイルがありません({0})", AutoTgtFilePath);
        return retLm;
      }
      // 文字コード(UTF8、SJISなど)
      // 文字列文字コード変換メソッド使用
      AutoChcp = Str2Enc(cmdArgAry[2]);
      // モード(HX、XC、CX)
      AutoMode = cmdArgAry[3];
      switch (AutoMode)
      {
        case "HX":
          retLm = LaunchMode.AUTO_HX;
          break;
        case "XC":
          retLm = LaunchMode.AUTO_XC;
          break;
        case "CX":
          retLm = LaunchMode.AUTO_CX;
          break;
        default:
          errMsg = string.Format("モード指定不正({0})", AutoMode);
          return retLm;
      }
      // 出力ファイルパス
      AutoOutFilePath = cmdArgAry[4];

      return retLm;
    }
    #endregion


    #region HTML→XMLボタン押下イベント
    /// <summary>
    /// HTML→XMLボタン押下イベント
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void btHtmlToXml_Click(object sender, EventArgs e)
    {
      // 対象パス取得
      string tgtPath = _comLogic.ExclIniEndWQuot(tbTgtPath.Text);
      // ファイル名称取得
      string tgtName = Path.GetFileName(tgtPath);
      // 文字列文字コード変換メソッド使用
      Encoding enc = Str2Enc(cbChcp.Text);

      // HTML→XMLメソッド使用
      HtmlToXml(tgtPath, $"{tgtName}.xml", enc);
    }
    #endregion

    #region XML→CSVボタン押下イベント
    /// <summary>
    /// XML→CSVボタン押下イベント
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void btXmlToCsv_Click(object sender, EventArgs e)
    {
      // 対象パス
      string tgtPath = _comLogic.ExclIniEndWQuot(tbTgtPath.Text);
      // ファイル名称取得
      string tgtName = Path.GetFileName(tgtPath);
      // 文字列文字コード変換メソッド使用
      Encoding enc = Str2Enc(cbChcp.Text);

      // 追記チェックボックス
      bool isApnd = cbXCApnd.Checked;

      // XML→CSV処理メソッド使用
      XmlToCsv(tgtPath, $"{tgtName}.csv", enc, isApnd);
    }
    #endregion

    #region CSV→XMLボタン押下イベント
    /// <summary>
    /// CSV→XMLボタン押下イベント
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void btCsvToXml_Click(object sender, EventArgs e)
    {
      // 対象パス
      string tgtPath = _comLogic.ExclIniEndWQuot(tbTgtPath.Text);
      // ファイル名称取得
      string tgtName = Path.GetFileName(tgtPath);
      // 文字列文字コード変換メソッド使用
      Encoding enc = Str2Enc(cbChcp.Text);

      // CSV→XML処理メソッド使用
      CsvToXml(tgtPath, $"{tgtName}.xml", enc);
    }
    #endregion


    #region ファイルパステキストボックスドラッグエンターイベント
    private void tbTgtPath_DragEnter(object sender, DragEventArgs e)
    {
      // ねずみ返し_マウスがファイルを持っていない場合、イベント・ハンドラを抜ける
      if (!e.Data.GetDataPresent(DataFormats.FileDrop))
      {
        return;
      }

      // ドラッグ中アイテムの取得
      string[] drags = (string[])e.Data.GetData(DataFormats.FileDrop);

      // ねずみ返し_最初の一つ目がファイルでない場合
      if (!File.Exists(drags[0]))
      {
        return;
      }

      // マウスの表示を「+」に変更する
      e.Effect = DragDropEffects.Copy;
    }
    #endregion

    #region ファイルパステキストボックスドラッグドロップエンターイベント
    private void tbTgtPath_DragDrop(object sender, DragEventArgs e)
    {
      // ドラッグ&ドロップされたアイテムの取得
      string[] drags = (string[])e.Data.GetData(DataFormats.FileDrop);

      // ファイルパス設定
      tbTgtPath.Text = drags[0];
    }
    #endregion


    #region HTML→XML処理メソッド
    private void HtmlToXml(string tgtPath, string outPath, Encoding enc)
    {
      // データセットクラスインスタンス生成
      DataStore ds = new DataStore();

      // Html採掘メソッド使用
      bool bRet = MiningHtml(ds, tgtPath, enc);
      if (!bRet) return;

      // XML出力
      using (StreamWriter swSub = new StreamWriter(outPath, false, enc))
      {
        // 階層数分ループ
        for (int i = 0; i < ds.Html2XmlList.Count; i++)
        {
          // 階層順要素情報リスト
          swSub.WriteLine(ds.Html2XmlList[i]);
        }
      }
    }
    #endregion

    #region Html採掘メソッド
    /// <summary>
    /// Html採掘メソッド
    /// </summary>
    /// <param name="ds">データストア</param>
    /// <param name="tgtPath">対象パス</param>
    /// <param name="enc"></param>
    /// <returns>処理成否</returns>
    private bool MiningHtml(DataStore ds, string tgtPath, Encoding enc)
    {
      bool bRet;
      try
      {
        // Html読込み
        HtmlAgilityPack.HtmlDocument doc = new HtmlAgilityPack.HtmlDocument();
        doc.Load(tgtPath, enc);
        // 先頭要素取得
        IEnumerable<HtmlNode> lstHtmlNode = doc.DocumentNode.Descendants();
        HtmlNode topNode = lstHtmlNode.FirstOrDefault();

        // Html要素解析メソッド使用
        bRet = AnlHtmlElem(ds, 0, topNode);
      }
      catch (Exception ex)
      {
        MessageBox.Show(ex.ToString());
        bRet = false;
      }

      return bRet;
    }
    #endregion

    #region Html要素解析メソッド
    /// <summary>
    /// Html要素解析メソッド
    /// </summary>
    /// <param name="ds">データストア</param>
    /// <param name="dpth">現在階層数</param>
    /// <param name="node">処理対象要素</param>
    /// <returns>処理成否</returns>
    private bool AnlHtmlElem(DataStore ds, int dpth, HtmlNode node)
    {
      bool bRet = true;
      string idnt = new string(TAB, dpth);

      try
      {
        // ノードタイプ分岐
        switch (node.NodeType)
        {
          case HtmlNodeType.Element:
            // 要素内属性取得メソッド使用
            string atrrs = GetAttrs(node);

            // 開始タグリスト追加
            ds.Html2XmlList.Add($"{idnt}<{node.Name}{atrrs}>");

            // 子ノードループ
            foreach (HtmlNode x in node.ChildNodes)
            {
              // Html要素解析メソッド使用(再帰呼び出し)
              AnlHtmlElem(ds, dpth + 1, x);
            }

            // 終了タグリスト追加
            ds.Html2XmlList.Add($"{idnt}</{node.Name}>");
            break;

          case HtmlNodeType.Text:
            // テキストノードトリム
            string trmTxt = node.InnerText.Trim();
            if (string.IsNullOrEmpty(trmTxt)) break;

            // CDATAエスケープ判定メソッド使用
            string txt = trmTxt;
            if (NeedsCData(trmTxt))
            {
              // CDATAエスケープ
              txt = $"<![CDATA[{trmTxt}]]>";
            }

            // リスト追加
            ds.Html2XmlList.Add($"{idnt}{txt}");
            break;

          case HtmlNodeType.Comment:
          case HtmlNodeType.Document:
          default:
            break;
        }
      }
      catch (Exception ex)
      {
        MessageBox.Show(ex.ToString());
        bRet = false;
      }

      return bRet;
    }
    #endregion

    #region CDATAエスケープ判定メソッド
    /// <summary>
    /// CDATAエスケープ判定メソッド
    /// </summary>
    /// <param name="tgtTxt"></param>
    /// <returns>CDATAエスケープ要否</returns>
    private bool NeedsCData(string tgtTxt)
    {
      // XML上エスケープが必要な文字を含むかどうか
      return tgtTxt.Contains("<") ||
             tgtTxt.Contains("&") ||
             tgtTxt.Contains("]]>");
    }
    #endregion

    #region 要素内属性取得メソッド
    /// <summary>
    /// 要素内属性取得メソッド
    /// </summary>
    /// <param name="node">対象要素</param>
    /// <returns>属性文字列</returns>
    private string GetAttrs(HtmlNode node)
    {
      // 属性要素でない場合、終了
      string retAttrs = string.Empty;
      if (!node.HasAttributes) return retAttrs;

      // 対象要素内属性ループ
      foreach (HtmlAttribute x in node.Attributes)
      {
        // 返却用文字列追加
        retAttrs += $" {x.Name}=\"{x.Value}\"";
      }

      return retAttrs;
    }
    #endregion


    #region XML→CSV処理メソッド
    private void XmlToCsv(string tgtPath, string outPath, Encoding enc, bool isApnd)
    {
      // データセットクラスインスタンス生成
      DataStore ds = new DataStore();

      // Xml採掘メソッド使用
      bool bRet = MiningXml(ds, tgtPath, enc);
      if (!bRet) return;

      // ElemInfo識別子付与
      string outPathEI = $"{Path.GetFileNameWithoutExtension(outPath)}_ElemInfo.csv";

      // CSV出力
      using (StreamWriter swMain = new StreamWriter(outPath, isApnd, enc))
      using (StreamWriter swSub = new StreamWriter(outPathEI, isApnd, enc))
      {
        // 階層数分ループ
        for (int i = 0; i <= ds.TotalRowNum; i++)
        {
          // CSV変換後リスト
          swMain.WriteLine(ds.Xml2CsvList[i]);
          // 階層順要素情報リスト
          swSub.WriteLine(ds.ElemInfo2CsvList[i]);
        }
      }
    }
    #endregion

    #region Xml採掘メソッド
    /// <summary>
    /// Xml採掘メソッド
    /// </summary>
    /// <param name="ds">データストア</param>
    /// <param name="tgtPath">対象パス</param>
    /// <param name="enc">エンコード</param>
    /// <returns>処理成否</returns>
    private bool MiningXml(DataStore ds, string tgtPath, Encoding enc)
    {
      bool bRet;

      try
      {
        // ファイルからXMLを取得
        // インスタンスを生成する全てのクラスをusing化(しないとファイルが開放されない)
        using (StreamReader strmRdr = new StreamReader(tgtPath, enc))
        using (XmlReader xmlRdr = XmlReader.Create(strmRdr, xmlSet))
        {
          // ノードループ
          while (xmlRdr.Read())
          {
            // ノードタイプ分岐
            switch (xmlRdr.NodeType)
            {
              case XmlNodeType.Element: // 開始タグ
                // 現在階層取得
                int depNum = xmlRdr.Depth;
                // 要素名取得
                string elemNm = xmlRdr.Name;
                // 空要素フラグ
                bool isEmptyElem = xmlRdr.IsEmptyElement;
                // 属性存在フラグ
                bool hasAttr = xmlRdr.HasAttributes;

                // 合計行数インクリメント
                ds.TotalRowNum++;

                // Xml要素解析メソッド使用
                bRet = AnlXmlElem(ds, depNum, elemNm);
                if (!bRet) return false;

                // 要素情報解析メソッド使用
                bRet = AnlXmlElemInfo(ds, isEmptyElem, depNum, elemNm);
                if (!bRet) return false;

                // 現在階層数を前回階層変数に引継ぎ
                ds.PreDepthNum = depNum;

                /* 属性系 */
                // 属性がない場合
                if (!hasAttr) break;

                // 属性解析メソッド使用
                bRet = AnlXmlAttr(ds, xmlRdr);
                if (!bRet) return false;
                break;

              case XmlNodeType.Text:  // 値
              case XmlNodeType.CDATA: // 値(CDATA)
                /*
                 * TODO:ValueとValueの間に要素がある場合、ノードループ上、
                 *      「hoge」と「piyo」は別Value扱いとなるため、対策が必要
                 *        <a>
                 *          hoge
                 *          <b>
                 *            fuga
                 *          </b>
                 *          piyo
                 *        </a>
                 *      一旦、ディクショナリにキーがすでに登録されている場合、スキップし、破棄とする
                 */
                if (ds.ValColDic.ContainsKey(ds.TotalRowNum)) break;

                // 値カラムディクショナリ追加
                ds.ValColDic.Add(ds.TotalRowNum, string.Format("\"{0}\"", xmlRdr.Value.Trim()));
                break;

              case XmlNodeType.Comment: // コメントタグ
              case XmlNodeType.Attribute: // 属性
              case XmlNodeType.XmlDeclaration: // XML宣言
              case XmlNodeType.EndElement: // 終了タグ
              case XmlNodeType.None:
              default:
                continue;
            }
          }
        }

        // CSV変換後リスト追加メソッド使用
        bRet = AddConvdCsvList(ds);
      }
      catch (Exception ex)
      {
        MessageBox.Show(ex.ToString());
        bRet = false;
      }

      return bRet;
    }
    #endregion

    #region Xml要素解析メソッド
    /// <summary>
    /// Xml要素解析メソッド
    /// </summary>
    /// <param name="ds">データストア</param>
    /// <param name="dpth">現在階層数</param>
    /// <param name="elemNm">要素名称</param>
    /// <returns>処理成否</returns>
    private bool AnlXmlElem(DataStore ds, int dpth, string elemNm)
    {
      bool bRet = true;

      try
      {
        #region 階層数処理

        // 前回階層との差を取得
        int calcI = dpth - ds.PreDepthNum;
        // 前回より深くなった場合は「1」を設定
        int depI = calcI <= 0 ? calcI : 1;

        // 前回階層差ループ
        for (int i = depI; i <= 0; i++)
        {
          // 累計パスリストに要素がない場合
          int cnt = ds.CmlPathList.Count;
          if (cnt == 0)
          {
            break;
          }

          // 累計パスリストの後ろ1要素を削除
          ds.CmlPathList.RemoveAt(cnt - 1);
        }

        #endregion

        #region パス系

        // 累計パスリストに追加
        ds.CmlPathList.Add(elemNm);

        // 累計パスリストを「/」で結合
        string fullPathStr = string.Join("/", ds.CmlPathList);
        // フルパスカラムディクショナリ追加
        ds.FullPathColDic.Add(ds.TotalRowNum, string.Format("\"{0}\"", fullPathStr));

        // 要素階層数カラムディクショナリ追加
        ds.ElemDepthColDic.Add(ds.TotalRowNum, dpth.ToString());

        // 要素名称カラムディクショナリ追加
        ds.ElemNmColDic.Add(ds.TotalRowNum, elemNm);

        #endregion
      }
      catch (Exception ex)
      {
        MessageBox.Show(ex.ToString());
        bRet = false;
      }

      return bRet;
    }
    #endregion

    #region 要素情報解析メソッド
    /// <summary>
    /// 要素情報解析メソッド
    /// </summary>
    /// <param name="ds">データストア</param>
    /// <param name="IsEmptyElem">対象要素が空要素かどうか</param>
    /// <param name="elemNm">要素名称</param>
    /// <param name="depNum">現在階層数</param>
    /// <returns>成否</returns>
    private bool AnlXmlElemInfo(DataStore ds, bool isEmptyElem, int depNum, string elemNm)
    {
      bool bRet = true;

      try
      {
        // 最大要素階層数を更新
        if (ds.ElemMaxDepthNum < depNum)
        {
          ds.ElemMaxDepthNum = depNum;
        }

        // 要素の階層数分カンマをつけて空白パディング
        string depElemColStr = string.Format("{0}{1}", new string(COMM, depNum), elemNm);

        // 階層順要素情報階層カラムディクショナリ追加
        ds.DpElemInfoElemColDic.Add(ds.TotalRowNum, depElemColStr);

        // 空要素の場合
        string isEmptyStr = string.Empty;
        if (isEmptyElem)
        {
          // 空要素判定設定
          isEmptyStr = "空";
        }

        // 階層順要素情報空要素フラグカラムディクショナリ追加
        ds.DpElemInfoEmptyFlgColDic.Add(ds.TotalRowNum, isEmptyStr);
      }
      catch (Exception ex)
      {
        MessageBox.Show(ex.ToString());
        bRet = false;
      }

      return bRet;
    }
    #endregion

    #region 属性解析メソッド
    /// <summary>
    /// 属性解析メソッド
    /// </summary>
    /// <param name="ds">データストア</param>
    /// <param name="xmlRdr">リーダ</param>
    /// <returns>成否</returns>
    private bool AnlXmlAttr(DataStore ds, XmlReader xmlRdr)
    {
      bool bRet = true;

      try
      {
        // 最大属性数を更新
        int attrCnt = xmlRdr.AttributeCount;
        if (ds.AttrMaxDepthNum < attrCnt)
        {
          ds.AttrMaxDepthNum = attrCnt;
        }

        // 属性をループ
        string attrStr = string.Empty;
        string attrStrFmt = "\"{0}\",\"{1}\"";
        for (int i = 0; i < attrCnt; i++)
        {
          // 属性へリーダを移動
          xmlRdr.MoveToAttribute(i);

          // 属性文字列設定
          attrStr += string.Format(attrStrFmt, xmlRdr.Name, xmlRdr.Value);
          // 次のフォーマット作成
          attrStrFmt = ",\"{0}\",\"{1}\"";
        }

        // 属性ディクショナリ追加
        ds.AttrColDic.Add(ds.TotalRowNum, attrStr);
      }
      catch (Exception ex)
      {
        MessageBox.Show(ex.ToString());
        bRet = false;
      }

      return bRet;
    }
    #endregion

    #region CSV変換後リスト追加メソッド
    /// <summary>
    /// CSV変換後リスト追加メソッド
    /// </summary>
    /// <param name="ds">データストア</param>
    /// <returns>成否</returns>
    private bool AddConvdCsvList(DataStore ds)
    {
      bool bRet = true;

      try
      {
        #region CSV変換後リスト

        // ヘッダ初期値
        string xmlHdrStr = "No,フルパス,階層数,空要素,要素名称,値";
        // 属性ヘッダ作成
        for (int i = 1; i <= ds.AttrMaxDepthNum; i++)
        {
          // 名称+二桁階層数
          xmlHdrStr += string.Format(",属性名{0},属性値{0}", i.ToString());
        }
        // CSV変換後リストにヘッダ追加
        ds.Xml2CsvList.Add(xmlHdrStr);

        // タグ行数ループ
        for (int i = 1; i <= ds.TotalRowNum; i++)
        {
          // ディクショナリに該当キーが存在するか
          bool isExistVal = ds.ValColDic.ContainsKey(i);
          bool isExistAttr = ds.AttrColDic.ContainsKey(i);
          bool isExistDpElemInfo = ds.DpElemInfoEmptyFlgColDic.ContainsKey(i);

          // 該当キー設定
          string valStr = string.Empty;
          string emptyFlgStr = string.Empty;
          if (isExistVal)
          {
            // 値を設定
            valStr = ds.ValColDic[i];
            // 空要素フラグ設定
            emptyFlgStr = "値あり";
          }
          else if (isExistDpElemInfo)
          {
            emptyFlgStr = ds.DpElemInfoEmptyFlgColDic[i];
          }
          string attrStr = string.Empty;
          if (isExistAttr)
          {
            attrStr = ds.AttrColDic[i];
          }

          // フルパス、階層数、要素名称取得
          string fullPathStr = ds.FullPathColDic[i];
          string elemDepthStr = ds.ElemDepthColDic[i];
          string elemNmStr = ds.ElemNmColDic[i];

          // 出力行内容作成
          string outRow = string.Format("{0},{1},{2},{3},{4},{5},{6}"
            , i.ToString()
            , fullPathStr
            , elemDepthStr
            , emptyFlgStr
            , elemNmStr
            , valStr
            , attrStr);

          // CSV変換後リスト追加
          ds.Xml2CsvList.Add(outRow);
        }

        #endregion

        #region 階層順要素情報リスト

        // ヘッダ初期値
        string elemInfoHdrStr = string.Empty;
        // 要素ヘッダ作成
        for (int i = 0; i <= ds.ElemMaxDepthNum; i++)
        {
          // 階層数0パディング
          string iStr = (i + 1).ToString();
          string hierarchyStr = iStr.PadLeft(ds.ElemMaxDepthNum.ToString().Length);

          // 階層数
          elemInfoHdrStr += string.Format("階層{0},", hierarchyStr, '0');
        }

        // 階層順要素情報リストにヘッダ追加
        ds.ElemInfo2CsvList.Add(elemInfoHdrStr);

        // タグ行数ループ
        for (int i = 1; i <= ds.TotalRowNum; i++)
        {
          // CSV変換後リスト追加
          ds.ElemInfo2CsvList.Add(ds.DpElemInfoElemColDic[i]);
        }

        #endregion
      }
      catch (Exception ex)
      {
        MessageBox.Show(ex.ToString());
        bRet = false;
      }

      return bRet;
    }
    #endregion


    #region CSV→XML処理メソッド
    private bool CsvToXml(string tgtPath, string outPath, Encoding enc)
    {
      // CSV読み込みメソッド
      List<List<string>> csvContents = DumpCsv(tgtPath, enc);

      #region ヘッダ確認

      // ヘッダ行ループ
      int colIdx = 0;
      bool isErrColOrder = false;
      foreach (string x in csvContents[0])
      {
        colIdx++;

        // 列名分岐
        switch (x)
        {
          case "No":
            // 列番号が正しくない場合、エラーフラグを立てる
            if (colIdx != 1) isErrColOrder = true;
            break;
          case "フルパス":
            if (colIdx != 2) isErrColOrder = true;
            break;
          case "階層数":
            if (colIdx != 3) isErrColOrder = true;
            break;
          case "空要素":
            if (colIdx != 4) isErrColOrder = true;
            break;
          case "要素名称":
            if (colIdx != 5) isErrColOrder = true;
            break;
          case "値":
            if (colIdx != 6) isErrColOrder = true;
            break;

          default:
            // 属性系の場合
            if (x.Contains("属性"))
            {
              break;
            }
            isErrColOrder = true;
            break;
        }

        // 列エラーフラグが立っている場合
        if (isErrColOrder)
        {
          MessageBox.Show("ヘッダ列エラー");
          return false;
        }
      }

      // ヘッダの内容が問題なかった場合、ヘッダ行削除
      csvContents.RemoveAt(0);

      #endregion

      // XML復元メソッド
      RestoreXml(csvContents, outPath, enc);
      return true;
    }
    #endregion

    #region CSV読み込みメソッド
    /// <summary>
    /// CSV読み込みメソッド
    /// </summary>
    /// <param name="file"></param>
    /// <param name="enc"></param>
    /// <returns>CSV内容二次元配列</returns>
    private List<List<string>> DumpCsv(string file, Encoding enc)
    {
      // 戻り値リスト
      List<List<string>> retList = new List<List<string>>();

      using (TextFieldParser csvRdr = new TextFieldParser(file, enc))
      {
        // コメント判断文字
        csvRdr.CommentTokens = new string[] { "#" };
        // 区切り文字
        csvRdr.SetDelimiters(new string[] { "," });
        // クォーテーション有無
        csvRdr.HasFieldsEnclosedInQuotes = true;

        // 行ループ
        while (!csvRdr.EndOfData)
        {
          // 行読み込み
          List<string> row = new List<string>(csvRdr.ReadFields());

          // 戻り値リスト追加
          retList.Add(row);
        }
      }

      return retList;
    }
    #endregion

    #region XML復元メソッド
    /// <summary>
    /// XML復元メソッド
    /// </summary>
    /// <param name="csvContents">CSV内容二次元配列</param>
    /// <param name="savePath">保存パス</param>
    /// <param name="enc">エンコード</param>
    private void RestoreXml(List<List<string>> csvContents, string savePath, Encoding enc)
    {
      // XMLドキュメント
      XDocument doc = new XDocument(new XDeclaration("1.0", enc.ToString(), null));

      // 内容ループ
      int cntr = 0;
      foreach (List<string> tgtRow in csvContents)
      {
        cntr++;

        // フルパス
        string fullPath = tgtRow[1];

        // 行データXML要素変換
        XElement elem = CngRowToXmlElem(tgtRow);

        // 初回ループの場合
        if (cntr == 1)
        {
          // ルート要素として設定
          doc.Add(elem);
          continue;
        }

        // 親パス作成
        List<string> parentPathList = new List<string>(fullPath.Split('/'));
        parentPathList.RemoveAt(parentPathList.Count - 1);
        string parentPath = "/" + string.Join("/", parentPathList);

        // 親要素取得
        IEnumerable<XElement> parents = doc.XPathSelectElements(parentPath);
        List<XElement> elemList = new List<XElement>(parents);

        // 最終要素取得
        XElement parentElem = elemList[elemList.Count - 1];

        // 親要素に追加
        parentElem.Add(elem);
      }

      // XMLの保存
      doc.Save(savePath);
    }
    #endregion

    #region 行データXML要素変換メソッド
    /// <summary>
    /// 行データXML要素変換メソッド
    /// </summary>
    /// <param name="tgtRow">CSV行</param>
    /// <returns>復元XML要素</returns>
    private XElement CngRowToXmlElem(List<string> tgtRow)
    {
      #region 各値取得

      // 要素名
      string elemNm = tgtRow[4];
      // 値
      string val = tgtRow[5];
      // 属性
      List<string> attrNmList = new List<string>();
      List<string> attrValList = new List<string>();
      for (int i = 6; i < tgtRow.Count; i++)
      {
        // 属性名取得
        string attrNmOrVal = tgtRow[i];

        // 偶数(属性名)の場合
        if (i % 2 == 0)
        {
          // 値が空の場合
          if (string.IsNullOrEmpty(attrNmOrVal))
          {
            break;
          }

          // 属性名追加
          attrNmList.Add(attrNmOrVal);
          continue;
        }

        // 属性値追加
        attrValList.Add(attrNmOrVal);
      }

      #endregion

      // 返却用要素作成
      XElement elem = new XElement(elemNm);

      // 値設定
      elem.SetValue(val);

      // 属性付加
      for (int i = 0; i <= attrNmList.Count - 1; i++)
      {
        string attrNm = attrNmList[i];
        string attrVal = attrValList[i];
        XNamespace ns = XNamespace.None;

        // 属性名に「:」が存在する場合
        if (attrNm.Contains(':'))
        {
          // 「:」で分割
          string[] attrNmDivColon = attrNm.Split(':');
          attrNm = attrNmDivColon[1];

          // XML名前空間の場合
          if (attrNmDivColon[0] == "xmlns")
          {
            // XML名前空間文字列設定
            ns = XNamespace.Xmlns;
          }
        }

        // 名前空間属性設定
        elem.SetAttributeValue(ns + attrNm, attrVal);
      }

      return elem;
    }
    #endregion


    #region 文字列文字コード変換メソッド
    /// <summary>
    /// 文字列文字コード変換メソッド
    /// </summary>
    /// <param name="encStr">文字コード文字列</param>
    /// <returns>文字コード</returns>
    public Encoding Str2Enc(string encStr)
    {
      // 拡張子コンボボックスからフォーマットを選判定する
      Encoding enc;
      switch (encStr)
      {
        default:
        case "UTF8":
          enc = Encoding.UTF8;
          break;

        case "SJIS":
          enc = Encoding.GetEncoding("Shift_JIS");
          break;

        case "UTF7":
          enc = Encoding.UTF7;
          break;

        case "BigEndianUnicode":
          enc = Encoding.BigEndianUnicode;
          break;

        case "Unicode":
          enc = Encoding.Unicode;
          break;

        case "Default":
          enc = Encoding.Default;
          break;

        case "ASCII":
          enc = Encoding.ASCII;
          break;

        case "UTF32":
          enc = Encoding.UTF32;
          break;
      }

      return enc;
    }
    #endregion
  }
}
