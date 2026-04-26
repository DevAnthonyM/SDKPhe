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
    public partial class SceneEditor : Form
    {
        /// <探测器事件委托函数>
        public static nvEventCallbackHandler EventCallBackFunc;
        // 探测器句柄
        System.IntPtr m_curDet = System.IntPtr.Zero;

        private System.IntPtr m_sceneItems;
        private int m_iSceneCnt;

        public SceneEditor()
        {
            InitializeComponent();
            Initialize();
        }

        private bool Initialize()
        {
            InitAcq();

            ColumnHeader stNoHeader = new ColumnHeader();
            stNoHeader.Text = "序号";
            stNoHeader.Width = 80;
            stNoHeader.TextAlign = HorizontalAlignment.Center;

            reportScenes.Columns.Add(stNoHeader);

            ColumnHeader stTypeHeader = new ColumnHeader();
            stTypeHeader.Text = "类型";
            stTypeHeader.Width = 100;
            stTypeHeader.TextAlign = HorizontalAlignment.Center;

            reportScenes.Columns.Add(stTypeHeader);

            ColumnHeader stNameHeader = new ColumnHeader();
            stNameHeader.Text = "场景名称";
            stNameHeader.Width = 380;
            stNameHeader.TextAlign = HorizontalAlignment.Center;

            reportScenes.Columns.Add(stNameHeader);

            ColumnHeader stClassifyHeader = new ColumnHeader();
            stClassifyHeader.Text = "分类";
            stClassifyHeader.Width = 100;
            stClassifyHeader.TextAlign = HorizontalAlignment.Center;

            reportScenes.Columns.Add(stClassifyHeader);

            reportScenes.Visible = true;
            reportScenes.MultiSelect = false;

            UpdateSceneListInfo();
            return true;
        }

        private unsafe void DealEventCallback(System.IntPtr wnd, NV_EVENTTYPE eventID, System.IntPtr lpEventData)
        {
            switch (eventID)
            {
                case NV_EVENTTYPE.NV_EVENTTYPE_ACQ:
                    {
                    }
                    break;
            }
        }

        private bool InitAcq()
        {

            NV_DET[] arrDet = new NV_DET[8];
            int iCnt = 0;
            // 枚举网络上发现的设备
            if (NV_StatusCodes.NV_SC_SUCCESS != NVDentalSDK.NV_EnumDets(arrDet, 8, out iCnt))
            {
                return false;
            }

            if (iCnt <= 0)
            {
                return false;
            }

            // 打开第一个探测器，并完成探测器的初始化操作
            StringBuilder strWorkDir = new StringBuilder("");
            m_curDet = NVDentalSDK.NV_CreateDetectorInstance(arrDet[0]._uDetID, strWorkDir);
            if (m_curDet == System.IntPtr.Zero)
            {
                return false;
            }

            // 设置事件回调处理委托函数
            EventCallBackFunc = new nvEventCallbackHandler(DealEventCallback);
            NVDentalSDK.NV_SetEventCallback(m_curDet, EventCallBackFunc, this.Handle);

            // 打开第一个探测器，并完成探测器的初始化操作
            if (NV_StatusCodes.NV_SC_SUCCESS != NVDentalSDK.NV_OpenDet(m_curDet))
            {
                return false;
            }

            return true;
        }

        private unsafe void UpdateSceneListInfo()
        {
            reportScenes.Items.Clear();

            nvSceneMgrSDK.NV_SCENEMGR_EnumAllScenes((int)(nvSceneMgr.Types.NV_SCENE_CLASSIFY.NV_SCENE_CLASSIFY_CUSTOM | nvSceneMgr.Types.NV_SCENE_CLASSIFY.NV_SCENE_CLASSIFY_INDUSTRAL | nvSceneMgr.Types.NV_SCENE_CLASSIFY.NV_SCENE_CLASSIFY_MEDICAL),
            out m_sceneItems,
            out m_iSceneCnt);

            string[] arrCreatorTypeList = { "预置", "自定义" };
            SCENE_ITEM stItem = new SCENE_ITEM();
            int iSize =  Marshal.SizeOf(stItem);

            reportScenes.BeginUpdate();
            int i = 0;
            for (i = 0;i < m_iSceneCnt;i++)
            {
                ListViewItem stListViewItem = new ListViewItem();

                stItem = (SCENE_ITEM)Marshal.PtrToStructure(m_sceneItems + i * iSize, typeof(SCENE_ITEM));

                string strIndexNo = String.Format("{0:d}", i + 1);
                stListViewItem.Text = strIndexNo;

                stListViewItem.SubItems.Add(arrCreatorTypeList[(int)stItem._cSceneCreator]);

                string strName = Encoding.Default.GetString(stItem._arrName);
                stListViewItem.SubItems.Add(strName);

                switch (stItem._cClassify)
                {
                    case NV_SCENE_CLASSIFY.NV_SCENE_CLASSIFY_MEDICAL:
                        {
                             stListViewItem.SubItems.Add("医疗");
                        }
                        break;
                    case NV_SCENE_CLASSIFY.NV_SCENE_CLASSIFY_INDUSTRAL:
                        {
                             stListViewItem.SubItems.Add("工业");
                        }
                        break;
                    case NV_SCENE_CLASSIFY.NV_SCENE_CLASSIFY_CUSTOM:
                        {
                             stListViewItem.SubItems.Add("自定义");
                        }
                        break;
                    default:
                        {
                             stListViewItem.SubItems.Add("未知");
                        }
                        break;
                }

                reportScenes.Items.Add(stListViewItem);
            }

            reportScenes.EndUpdate();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (reportScenes.SelectedIndices.Count <= 0)
            {
                return;
            }
            int iIndex = reportScenes.Items[reportScenes.SelectedIndices[0]].Index;

            if (iIndex < 0 || iIndex >= m_iSceneCnt)
            {
                return;
            }

            //
            SCENE_ITEM stItem = new SCENE_ITEM();
            stItem = (SCENE_ITEM)Marshal.PtrToStructure(m_sceneItems + iIndex * Marshal.SizeOf(stItem), typeof(SCENE_ITEM));
            if (stItem._cSceneCreator == NV_SCENE_CREATOR.NV_SCENE_CREATOR_DEFAULT)
            {
                MessageBox.Show("缺省场景不允许删除");
                return;
            }
            //
            nvSceneMgrSDK.NV_SCENEMGR_DeleteScene(m_curDet, stItem._iSceneID);
            this.UpdateSceneListInfo();
            //
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (reportScenes.SelectedIndices.Count <= 0)
            {
                return;
            }
            int iIndex = reportScenes.Items[reportScenes.SelectedIndices[0]].Index;

            if (iIndex < 0 || iIndex >= m_iSceneCnt)
            {
                return;
            }

            //
            SCENE_ITEM stItem = new SCENE_ITEM();
            SCENE_ITEM stItemCpy = new SCENE_ITEM();
            System.IntPtr ptrItemCpy = Marshal.AllocHGlobal(Marshal.SizeOf(stItemCpy));
            stItemCpy = (SCENE_ITEM)Marshal.PtrToStructure(ptrItemCpy, typeof(SCENE_ITEM));

            stItem = (SCENE_ITEM)Marshal.PtrToStructure(m_sceneItems + iIndex * Marshal.SizeOf(stItem), typeof(SCENE_ITEM));
            if (stItem._cSceneCreator == NV_SCENE_CREATOR.NV_SCENE_CREATOR_DEFAULT)
            {
                MessageBox.Show("缺省场景不允许编辑");
                return;
            }
            // 显示编辑界面
            SceneItemEdit dlgSceneItemEdit = new SceneItemEdit();
            dlgSceneItemEdit.SetSceneItem(stItem);
            if (dlgSceneItemEdit.ShowDialog() == DialogResult.OK)
            {
                dlgSceneItemEdit.GetSceneItem(out stItemCpy);

                System.IntPtr ptrSave = Marshal.AllocHGlobal(Marshal.SizeOf(stItemCpy));
                Marshal.StructureToPtr(stItemCpy, ptrSave, false);
                nvSceneMgrSDK.NV_SCENEMGR_ModifyScene(m_curDet, stItemCpy._iSceneID, ptrSave);
                Marshal.FreeHGlobal(ptrSave);
                this.UpdateSceneListInfo();
            }
            //
            Marshal.FreeHGlobal(ptrItemCpy);
            //
            this.UpdateSceneListInfo();

        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            SCENE_ITEM stItemCpy = new SCENE_ITEM();
            System.IntPtr ptrItemCpy = Marshal.AllocHGlobal(Marshal.SizeOf(stItemCpy));
            byte[] zeroArray = new byte[Marshal.SizeOf(stItemCpy)];
            Marshal.Copy(zeroArray, 0, ptrItemCpy, Marshal.SizeOf(stItemCpy));

            stItemCpy = (SCENE_ITEM)Marshal.PtrToStructure(ptrItemCpy, typeof(SCENE_ITEM));
            string strSceneName = "DefaultName";
            ///////////////////////////////////////////////////
            byte[] byteVal = Encoding.Default.GetBytes(strSceneName);
            int k = 0;
            for (k = 0; k < 64; k++)
            {
                stItemCpy._arrName[k] = 0;
            }
            for (k = 0; k < 64 && k < byteVal.Length; k++)
            {
                stItemCpy._arrName[k] = byteVal[k];
            }
            ///////////////////////////////////////////////////

            stItemCpy._cClassify = NV_SCENE_CLASSIFY.NV_SCENE_CLASSIFY_MEDICAL;
            stItemCpy._cSceneCreator = NV_SCENE_CREATOR.NV_SCENE_CREATOR_CUSTOM;

             // 显示编辑界面
            SceneItemEdit dlgSceneItemEdit = new SceneItemEdit();
            dlgSceneItemEdit.SetSceneItem(stItemCpy);
            if (dlgSceneItemEdit.ShowDialog() == DialogResult.OK)
            {
                dlgSceneItemEdit.GetSceneItem(out stItemCpy);

                System.IntPtr ptrSave = Marshal.AllocHGlobal(Marshal.SizeOf(stItemCpy));
                Marshal.StructureToPtr(stItemCpy, ptrSave, false);
                System.UInt64 uId = 0;
                nvSceneMgrSDK.NV_SCENEMGR_SaveScene(m_curDet, ptrSave, out uId);
                Marshal.FreeHGlobal(ptrSave);
                this.UpdateSceneListInfo();
            }

            Marshal.FreeHGlobal(ptrItemCpy);
            //
            this.UpdateSceneListInfo();
        }

        private void btnCopyAndEdit_Click(object sender, EventArgs e)
        {
            if (reportScenes.SelectedIndices.Count <= 0)
            {
                return;
            }
            int iIndex = reportScenes.Items[reportScenes.SelectedIndices[0]].Index;

            if (iIndex < 0 || iIndex >= m_iSceneCnt)
            {
                return;
            }

            //
            SCENE_ITEM stItem = new SCENE_ITEM();
            SCENE_ITEM stItemCpy = new SCENE_ITEM();
            System.IntPtr ptrItemCpy = Marshal.AllocHGlobal(Marshal.SizeOf(stItemCpy));
            stItemCpy = (SCENE_ITEM)Marshal.PtrToStructure(ptrItemCpy, typeof(SCENE_ITEM));


            stItem = (SCENE_ITEM)Marshal.PtrToStructure(m_sceneItems + iIndex * Marshal.SizeOf(stItem), typeof(SCENE_ITEM));

           
            stItemCpy = stItem;
            string strSceneName = Encoding.Default.GetString(stItemCpy._arrName);
            strSceneName = strSceneName.Split('\0')[0];
            strSceneName += "_copy";

            ///////////////////////////////////////////////////
            byte[] byteVal = Encoding.Default.GetBytes(strSceneName);
            int k = 0;
            for (k = 0; k < 64; k++)
            {
                stItemCpy._arrName[k] = 0;
            }
            for (k = 0; k < 64 && k < byteVal.Length; k++)
            {
                stItemCpy._arrName[k] = byteVal[k];
            }
            ///////////////////////////////////////////////////
            
            stItemCpy._cSceneCreator = NV_SCENE_CREATOR.NV_SCENE_CREATOR_CUSTOM;
            // 显示编辑界面
            SceneItemEdit dlgSceneItemEdit = new SceneItemEdit();
            dlgSceneItemEdit.SetSceneItem(stItemCpy);
            if (dlgSceneItemEdit.ShowDialog() == DialogResult.OK)
            {
                ulong rltSceneID = 0;
                dlgSceneItemEdit.GetSceneItem(out stItemCpy);

                System.IntPtr ptrSave = Marshal.AllocHGlobal(Marshal.SizeOf(stItemCpy));
                Marshal.StructureToPtr(stItemCpy, ptrSave, false);
                nvSceneMgrSDK.NV_SCENEMGR_SaveScene(m_curDet, ptrSave, out rltSceneID);
                Marshal.FreeHGlobal(ptrSave);

                this.UpdateSceneListInfo();
            }

            Marshal.FreeHGlobal(ptrItemCpy);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            // 停止采集
            NVDentalSDK.NV_StopAcq(m_curDet);
            // 关闭探测器设备
            NVDentalSDK.NV_CloseDet(m_curDet);
            //
            NVDentalSDK.NV_DestoryDetectorInstance(m_curDet);

            this.Close();
        }
    }
}
