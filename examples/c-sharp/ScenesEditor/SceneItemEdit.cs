using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Detector;
using Detector.Types;
using nvSceneMgr;
using nvSceneMgr.Types;

namespace ScenesEditor
{
    public partial class SceneItemEdit : Form
    {
        private System.IntPtr m_ptrItem = IntPtr.Zero;
        private SCENE_ITEM m_curItem;
        private int m_iClickIndex = 0;

        private NV_SCENE_CLASSIFY[] m_vClassifyList = new NV_SCENE_CLASSIFY[]{
            NV_SCENE_CLASSIFY.NV_SCENE_CLASSIFY_MEDICAL,
            NV_SCENE_CLASSIFY.NV_SCENE_CLASSIFY_INDUSTRAL,
            NV_SCENE_CLASSIFY.NV_SCENE_CLASSIFY_CUSTOM
        };

        private string[] m_vItemNameCn = new string[]{
	                "采集模式", 
	                "快门模式",
	                "Binning模式",
	                "增益档位",
	                "ROI X偏置",
	                "ROI Y偏置",
	                "ROI 宽度",
	                "ROI 高度",
	                "最大采集帧数",
	                "采集速度控制模式",
	                "采集速度控制参数",
	                "暗场校正",
	                "亮场校正",
	                "坏点校正",
	                "数字增益挡位"
                        };

        private string[] m_vItemDescCn = new string[]{
	                    "采集模式\n\n 0:Continue\n 1:Falling Edge Trigger\n 2:Snapshot Trigger", 
	                    "快门模式\n\n 0:Rolling Shutter\n 1:Global Shutter",
	                    "Binning模式\n\n 0:Binning 1x1\n 1:Binning 2x2",
	                    "增益档位\n\n 参数范围是 0~3.\n 0:Gain0(最大增益档位， 最小动态范围)\n 1:Gain1\n 2:Gain2\n 3:Gain3(最小增益档位， 最大动态范围）",
	                    "ROI X偏置\n\n 图像X方向偏置",
	                    "ROI Y偏置\n\n 图像Y方向偏置",
	                    "ROI 宽度\n\n 图像宽度",
	                    "ROI 高度\n\n 图像高度",
	                    "最大采集帧数\n\n 参数范围是0~10000.如果设置为0，表示不限制",
	                    "采集速度控制模式\n\n 0:通过曝光时间进行控制\n 1:通过FPS进行控制",
	                    "采集速度控制参数\n\n 如果控制模式设置为0，参数为曝光时间,它的单位是0.1ms\n 如果控制模式设置为1,参数为FPS",
	                    "暗场校正\n\n 0:关闭\n 1:开启",
	                    "亮场校正\n\n 0:关闭\n 1:开启",
	                    "坏点校正\n\n 0:关闭\n 1:开启",
	                    "数字增益挡位\n\n 参数范围是 0+.\n 数字增益挡位个数请依据探测器确定，这个挡位从0起始",
                         };

        public SceneItemEdit()
        {
            InitializeComponent();

            m_curItem = new SCENE_ITEM();
            m_ptrItem = Marshal.AllocHGlobal(Marshal.SizeOf(m_curItem));
            m_curItem = (SCENE_ITEM)Marshal.PtrToStructure(m_ptrItem, typeof(SCENE_ITEM));

            cmbSceneClassify.Items.Add("医疗");
            cmbSceneClassify.Items.Add("工业");
            cmbSceneClassify.Items.Add("自定义");
        }

        public unsafe void SetSceneItem(SCENE_ITEM sceneItem)
        {
            m_curItem = sceneItem;
        }

        public unsafe void GetSceneItem(out SCENE_ITEM sceneItem)
        {
            sceneItem = m_curItem;
        }

        private unsafe void UpdateDisplay()
        {
            //更新显示
            // 名称
            string strName = Encoding.Default.GetString(m_curItem._arrName);
            textSecneName.Text = strName;
            // 分类
            switch (m_curItem._cClassify)
            {
                case NV_SCENE_CLASSIFY.NV_SCENE_CLASSIFY_MEDICAL:
                    {
                        cmbSceneClassify.SelectedIndex = 0;
                    }
                    break;
                case NV_SCENE_CLASSIFY.NV_SCENE_CLASSIFY_INDUSTRAL:
                    {
                        cmbSceneClassify.SelectedIndex = 1;
                    }
                    break;
                case NV_SCENE_CLASSIFY.NV_SCENE_CLASSIFY_CUSTOM:
                    {
                        cmbSceneClassify.SelectedIndex = 2;
                    }
                    break;
                default:
                    {
                        cmbSceneClassify.SelectedIndex = 0;
                    }
                    break;
            }
            //
            this.UpdateList();
        }

        private unsafe void UpdateList()
        {
            listAppItem.Items.Clear();
            listBakItem.Items.Clear();
            m_iClickIndex = -1;

            listAppItem.DisplayMember = "Text";
            listAppItem.ValueMember = "Value";

            listBakItem.DisplayMember = "Text";
            listBakItem.ValueMember = "Value";
            //
            int i = 0;
            int iDataCnt = 0;
            for (i = 0; i < (int)(NV_SceneItemAcqCellType.NV_SCENEITEM_TOTAL); i++)
            {
                if (m_curItem._stAcqParam._stCells[i]._bValid != false)
                {
                    CMyListboxItem stlistItem = new CMyListboxItem(m_vItemNameCn[i], i);
                    // 加入选择列表中
                    iDataCnt = listAppItem.Items.Count;
                    listAppItem.Items.Insert(iDataCnt, stlistItem);
                }
                else
                {
                    CMyListboxItem stlistItem = new CMyListboxItem(m_vItemNameCn[i], i);
                    // 加入备选列表中
                    iDataCnt = listBakItem.Items.Count;
                    listBakItem.Items.Insert(iDataCnt, stlistItem);
                }
            }

            textItemDesc.Text = "";
        }

        private void listAppItem_SelectionChanged(object sender, EventArgs e)
        {
            int iIndex = listAppItem.SelectedIndex;
            if (iIndex < 0 || iIndex >= listAppItem.Items.Count)
            {
                return;
            }

            CMyListboxItem stListItem = new CMyListboxItem();
            stListItem = (CMyListboxItem)listAppItem.Items[iIndex];

            if (stListItem.Value >= 0 && stListItem.Value < (int)(NV_SceneItemAcqCellType.NV_SCENEITEM_TOTAL))
            {
                m_iClickIndex = stListItem.Value;

                textItemDesc.Text = m_vItemDescCn[stListItem.Value];

                string strItemVal = String.Format("{0:d}", m_curItem._stAcqParam._stCells[stListItem.Value]._uParam);
                textItemVal.Text = strItemVal;
            }
        }

        private void listBakItem_SelectionChanged(object sender, EventArgs e)
        {
            int iIndex = listBakItem.SelectedIndex;
            if (iIndex < 0 || iIndex >= listBakItem.Items.Count)
            {
                return;
            }

            CMyListboxItem stListItem = new CMyListboxItem();
            stListItem = (CMyListboxItem)listBakItem.Items[iIndex];

            if (stListItem.Value >= 0 && stListItem.Value < (int)(NV_SceneItemAcqCellType.NV_SCENEITEM_TOTAL))
            {
                m_iClickIndex = stListItem.Value;

                textItemDesc.Text = m_vItemDescCn[stListItem.Value];

                string strItemVal = String.Format("{0:d}", m_curItem._stAcqParam._stCells[stListItem.Value]._uParam);
                textItemVal.Text = strItemVal;
            }
        }

        private void btnItemDelete_Click(object sender, EventArgs e)
        {
            if (m_iClickIndex < 0 || m_iClickIndex >= (int)(NV_SceneItemAcqCellType.NV_SCENEITEM_TOTAL))
            {
                return;
            }

            m_curItem._stAcqParam._stCells[m_iClickIndex]._bValid = false;
            m_iClickIndex = -1;
            this.UpdateList();
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            if (m_iClickIndex < 0 || m_iClickIndex >= (int)(NV_SceneItemAcqCellType.NV_SCENEITEM_TOTAL))
            {
                return;
            }

            m_curItem._stAcqParam._stCells[m_iClickIndex]._bValid = true;
            m_iClickIndex = -1;
            this.UpdateList();
        }

        private void btnItemOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnItemCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void itemVal_TextChanged(object sender, EventArgs e)
        {
            if (m_iClickIndex < 0 || m_iClickIndex >= (int)(NV_SceneItemAcqCellType.NV_SCENEITEM_TOTAL))
            {
                return;
            }

            m_curItem._stAcqParam._stCells[m_iClickIndex]._uParam = long.Parse(textItemVal.Text);
        }

        private void SceneItemEdit_Load(object sender, EventArgs e)
        {
            this.UpdateDisplay();
        }

        private void SceneName_TextChanged(object sender, EventArgs e)
        {
            byte[] byteVal = Encoding.Default.GetBytes(textSecneName.Text);
            int i = 0;
            for (i = 0; i < 64; i++)
            {
                m_curItem._arrName[i] = 0;
            }
            for (i = 0; i < 64 && i < byteVal.Length; i++)
            {
                m_curItem._arrName[i] = byteVal[i];
            }
        }

        private void SceneClassify_SelectionChanged(object sender, EventArgs e)
        {
            int iIndex = cmbSceneClassify.SelectedIndex;
            if (iIndex < 0 || iIndex >= 3)
            {
                return;
            }

            m_curItem._cClassify = m_vClassifyList[iIndex];
        }
    }

    public class CMyListboxItem
    {
        public CMyListboxItem()
        {
            Value = 0;
            Text = "";
        }

        public CMyListboxItem(string text, int value)
        {
            Value = value;
            Text = text;
        }

        public int Value
        {
            get;
            set;
        }

        public string Text
        {
            get;
            set;
        }
    }
}
