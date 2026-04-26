using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;
using Detector;
using Detector.Types;
using nvSceneMgr;
using nvSceneMgr.Types;

namespace QuickAcq
{
    public partial class LoadScenesDlg : Form
    {
        /// <探测器事件委托函数>
        public static nvEventCallbackHandler EventCallBackFunc;
        // 探测器句柄
        System.IntPtr m_curDet = System.IntPtr.Zero;

        // 界面刷新变量
        private int m_iFrameCnt = 0;
        private float m_dFps = 0.0f;
        private int m_iLastFrameCnt = 0;
        private int m_lastTimeStamp = System.Environment.TickCount;
        private ushort[] m_vPixel;

        // 场景变量
        private System.IntPtr m_sceneItems;
        private int m_iSceneCnt;

        //////////////////////////////////////////////////////////////////////////
        // 计算窗宽窗位的图像数据
        private readonly object m_mutex = new object();
        private bool m_bHasImage = false;
        private NV_ImageInfo m_curImage;
        private ushort[] m_usImageBuffer = new ushort[1];
        //窗宽
        private int m_iWindowWidth;
        //窗位
        private int m_iWindowLevel;
        private int[] m_wLut = new int[65536];
        private int[] m_byLut = new int[65536];
        /////////////////////////////////////////////////////////////////////////

        public LoadScenesDlg()
        {
            InitializeComponent();
            Initialize();
        }

        private bool Initialize()
        {
            m_iFrameCnt = 0;
            m_dFps = 0.0f;
            TextFPS.Text = "0.0";
            TextTotal.Text = "0";

            InitAcq();
            InitScenesList();
            UpdateDispInfo();
            return true;
        }

        private unsafe void DealEventCallback(System.IntPtr wnd, NV_EVENTTYPE eventID, System.IntPtr lpEventData)
        {
            switch (eventID)
            {
                case NV_EVENTTYPE.NV_EVENTTYPE_ACQ:
                    {
                        if (lpEventData != null)
                        {

                            NV_ImageInfo* pImageInfo = (NV_ImageInfo*)lpEventData;
                            DisplayImage(*pImageInfo);

                            bool lockAcquired = Monitor.TryEnter(m_mutex);
                            if (lockAcquired)
                            {
                                try
                                {
                                    int iSize = pImageInfo->iSizeX * pImageInfo->iSizeY;
                                    // 调整缓冲区大小
                                    if (m_usImageBuffer.Length != iSize)
                                    {
                                        m_usImageBuffer = new ushort[iSize];
                                    }

                                    // 将指针转换为 ushort[]
                                    for (int i = 0; i < iSize; i++)
                                    {
                                        m_usImageBuffer[i] = pImageInfo->pImageBuffer[i];
                                    }
                                    m_curImage.iSizeX = pImageInfo->iSizeX;
                                    m_curImage.iSizeY = pImageInfo->iSizeY;
                                    fixed (ushort* pImageBuffer = m_usImageBuffer)
                                    {
                                        m_curImage.pImageBuffer = pImageBuffer;
                                    }
                                    m_bHasImage = true;
                                }
                                finally
                                {
                                    Monitor.Exit(m_mutex);
                                }
                            }
                        }
                    }
                    break;
            }
        }

        private unsafe void DisplayImage(NV_ImageInfo pImgInfo)
        {
            // 更新帧数显示
            m_iFrameCnt++;
            // 更新帧率显示
            int curTime = System.Environment.TickCount;
            if ((curTime - m_lastTimeStamp) >= 1000)
            {
                int iCnt = m_iFrameCnt - m_iLastFrameCnt;
                if (iCnt > 0)
                {
                    int sub = curTime - m_lastTimeStamp;
                    if (sub > 0 && sub < 100000)
                    {
                        m_dFps = (float)(iCnt * 1.0 / sub) * 1000;
                    }

                }
                m_lastTimeStamp = curTime;
                m_iLastFrameCnt = m_iFrameCnt;
            }

            string strFPS = String.Format("{0:f1}", m_dFps);
            string strTotal = String.Format("{0:d}", m_iFrameCnt);
            // 使用 BeginInvoke 将更新操作分派到 UI 线程
            TextFPS.BeginInvoke(new Action(() => { TextFPS.Text = strFPS; }));
            TextTotal.BeginInvoke(new Action(() => { TextTotal.Text = strTotal; }));

            UpdateImage(pImgInfo);
        }
        
        private unsafe void UpdateImage(NV_ImageInfo pImageInfo)
        {

            // 图像数据4字节对齐
            int iResizeWidth = pImageInfo.iSizeX;
            if (pImageInfo.iSizeX % 4 != 0)
            {
                iResizeWidth = pImageInfo.iSizeX + (4 - pImageInfo.iSizeX % 4);
            }

            ///////////////////////////////////////////////////////
            byte[] buf = new byte[iResizeWidth * pImageInfo.iSizeY];
            /////////////////////////////////////////////////////////

            for (int i = 0; i < pImageInfo.iSizeY; i++)
            {
                for (int j = 0; j < iResizeWidth; j++)
                {
                    if (j < pImageInfo.iSizeX)
                    {
                        buf[i * iResizeWidth + j] = (System.Byte)(m_byLut[pImageInfo.pImageBuffer[i * pImageInfo.iSizeX + j]]);
                    }
                    else
                    {
                        buf[i * iResizeWidth + j] = 0;
                    }
                }
            }

            Bitmap bmp = new Bitmap(pImageInfo.iSizeX, pImageInfo.iSizeY, System.Drawing.Imaging.PixelFormat.Format8bppIndexed);
            var palette = bmp.Palette;
            for (int i = 0; i < 256; i++)
            {
                palette.Entries[i] = Color.FromArgb(i, i, i);
            }
            bmp.Palette = palette;

            var bitmapData = bmp.LockBits(new Rectangle(0, 0, pImageInfo.iSizeX, pImageInfo.iSizeY), System.Drawing.Imaging.ImageLockMode.WriteOnly, System.Drawing.Imaging.PixelFormat.Format8bppIndexed);
            System.Runtime.InteropServices.Marshal.Copy(buf, 0, bitmapData.Scan0, pImageInfo.iSizeX * pImageInfo.iSizeY);
            bmp.UnlockBits(bitmapData);

            PicImage.SizeMode = PictureBoxSizeMode.Zoom;
            PicImage.Anchor = AnchorStyles.None;
            if (PicImage.InvokeRequired)
            {
                PicImage.BeginInvoke(new Action(() => { PicImage.Image = (Bitmap)bmp.Clone(); }));
            }
            else
            {
                PicImage.Image = (Bitmap)bmp.Clone();
            }
        }

        private bool CalculateWidthAndLevel()
        {
            if (!m_bHasImage)
            {
                return false;
            }

            int iSize = m_curImage.iSizeX * m_curImage.iSizeY;
            int max_gray = 65535;
            ushort[] arrayGrayCnt = new ushort[65536];
            Array.Clear(arrayGrayCnt, 0, arrayGrayCnt.Length);
            List<ushort> vGrayVal = new List<ushort>();
            double dGraySum = 0.0;

            int iValue = 0;
            for (int i = 0; i < iSize; ++i)
            {
                iValue = m_usImageBuffer[i];
                dGraySum += iValue;
                arrayGrayCnt[iValue]++;
            }

            for (int i = 0; i <= max_gray; ++i)
            {
                if (arrayGrayCnt[i] != 0)
                {
                    vGrayVal.Add((ushort)i);
                }
            }

            if (vGrayVal.Count > 0)
            {
                vGrayVal.Sort();
                int iMissCnt = (int)(vGrayVal.Count * 0.1);
                m_iWindowWidth = Math.Abs(vGrayVal[vGrayVal.Count - 1] - vGrayVal[iMissCnt]);
            }
            else
            {
                m_iWindowWidth = 200;
            }

            m_iWindowLevel = (int)(dGraySum / iSize);

            return true;
        }

        private bool CalculateByLut()
        {
            if (!m_bHasImage || m_iWindowWidth == 0 || m_iWindowLevel == 0)
            {
                return false;
            }

            int max_gray = 65535;

            double dValue = 0;
            long a = m_iWindowLevel - m_iWindowWidth / 2;
            for (int i = 0; i <= max_gray; ++i)
            {
                dValue = (double)(i - a) / (double)m_iWindowWidth * max_gray + 0.5;
                if (dValue < 0)
                {
                    dValue = 0;
                }
                if (dValue > max_gray)
                {
                    dValue = max_gray;
                }
                m_wLut[i] = (ushort)dValue;
            }

            for (int i = 0; i <= max_gray; ++i)
            {
                m_byLut[i] = m_wLut[i] >> 8;
            }

            return true;
        }

        private unsafe void UpdateDispInfo()
        {
            string[] arrAcqList = { "Continue", "Falling Edge", "Rising Edge", "Low Level", "High Level", "Snapshot" };

            NV_AcquisitionMode eAcqMode;
            NVDentalSDK.NV_GetAcquisitionMode(m_curDet, out eAcqMode);
            textAcqType.Text = arrAcqList[(int)eAcqMode];

            string[] arrBinningList = { "Binning 1x1", "Binning 2x2", "Binning 3x3", "Binning 4x4" };
            NV_BinningMode eBinningMode;
            NVDentalSDK.NV_GetBinningMode(m_curDet, out eBinningMode);
            textBinningMode.Text = arrBinningList[(int)eBinningMode];

            int iGainCnt = 0;
            NVDentalSDK.NV_GetGainEx(m_curDet, out iGainCnt);
            Byte[] arrTmp = new Byte[256];
            NVDentalSDK.NV_GetGainDescription(m_curDet, iGainCnt, arrTmp, 256);
            string strTmp = System.Text.Encoding.UTF8.GetString(arrTmp);
            textGain.Text = strTmp;

            float fFPS = 0.0f;
            NVDentalSDK.NV_GetFramePerSecond(m_curDet, out fFPS);
            string strFPSSet = String.Format("{0:G}", fFPS);
            textFPSSet.Text = strFPSSet;

            int iOffsetX = 0;
            int iOffsetY = 0;
            int iSizeWidth = 0;
            int iSizeHeight = 0;
            NVDentalSDK.NV_GetImageRange(m_curDet, out iOffsetX, out iOffsetY, out iSizeWidth, out iSizeHeight);
            string strOffsetX = String.Format("{0:d}", iOffsetX);
            textImgOffsetX.Text = strOffsetX;

            string strOffsetY = String.Format("{0:d}", iOffsetY);
            textImgOffsetY.Text = strOffsetY;

            string strWidth = String.Format("{0:d}", iSizeWidth);
            textImgWidth.Text = strWidth;

            string strHeight = String.Format("{0:d}", iSizeHeight);
            textImgHeight.Text = strHeight;



        }

        private unsafe bool InitScenesList()
        {
            cmbSceneList.Items.Clear();

            nvSceneMgr.nvSceneMgrSDK.NV_SCENEMGR_EnumAllScenes((int)(nvSceneMgr.Types.NV_SCENE_CLASSIFY.NV_SCENE_CLASSIFY_CUSTOM | nvSceneMgr.Types.NV_SCENE_CLASSIFY.NV_SCENE_CLASSIFY_INDUSTRAL | nvSceneMgr.Types.NV_SCENE_CLASSIFY.NV_SCENE_CLASSIFY_MEDICAL),
                                                               out m_sceneItems,
                                                               out m_iSceneCnt);
            
            int i = 0;
            SCENE_ITEM stItem = new SCENE_ITEM();
            int iSize = Marshal.SizeOf(stItem);

            IntPtr currentPtr = m_sceneItems;
            for (i = 0; i < m_iSceneCnt; i++)
            {
                stItem = (SCENE_ITEM)Marshal.PtrToStructure(m_sceneItems + i * iSize, typeof(SCENE_ITEM));

                string strTmp = Encoding.Default.GetString(stItem._arrName);
                cmbSceneList.Items.Add(strTmp);
            }

            if (m_iSceneCnt > 0)
            {
                cmbSceneList.SelectedIndex = 0;
            }

            return true;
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

        private bool StartAcq()
        {
            if (m_curDet == null)
            {
                return true;
            }

            // 使用默认参数进行采集
            if (NV_StatusCodes.NV_SC_SUCCESS != NVDentalSDK.NV_StartAcq(m_curDet))
            {
                return false;
            }

            return true;
        }

        private bool StopAcq()
        {
            if (m_curDet == null)
            {
                return true;
            }

            NVDentalSDK.NV_StopAcq(m_curDet);
            return true;
        }

        private bool CloseAcq()
        {
            if (m_curDet == null)
            {
                return true;
            }

            // 停止采集
            NVDentalSDK.NV_StopAcq(m_curDet);
            // 关闭探测器设备
            NVDentalSDK.NV_CloseDet(m_curDet);
            //
            NVDentalSDK.NV_DestoryDetectorInstance(m_curDet);
            return true;
        }

        private void BtnStartAcq_Click(object sender, EventArgs e)
        {
            // 复位显示
            m_iFrameCnt = 0;
            m_dFps = 0.0f;
            TextFPS.Text = "0.0";
            TextTotal.Text = "0";

            StartAcq();
        }

        private void BtnStopAcq_Click(object sender, EventArgs e)
        {
            StopAcq();
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            CloseAcq();
            Application.Exit();
        }

        private void BtnAppScene_Click(object sender, EventArgs e)
        {
            if (cmbSceneList.SelectedIndex >= 0 && cmbSceneList.SelectedIndex < m_iSceneCnt)
            {
                SCENE_ITEM stItem = new SCENE_ITEM();

                stItem = (SCENE_ITEM)Marshal.PtrToStructure(m_sceneItems + cmbSceneList.SelectedIndex * Marshal.SizeOf(stItem), typeof(SCENE_ITEM));
                nvSceneMgr.nvSceneMgrSDK.NV_SCENEMGR_LoadScene(m_curDet, stItem._iSceneID);

                UpdateDispInfo();
            }
        }

        private void btnAutoWL_Click(object sender, EventArgs e)
        {
            if (!m_bHasImage)
            {
                return;
            }

            bool lockAcquired = Monitor.TryEnter(m_mutex);
            if (lockAcquired)
            {
                try
                {
                    CalculateWidthAndLevel();
                    CalculateByLut();
                    trackBar_W.Value = m_iWindowWidth;
                    trackBar_L.Value = m_iWindowLevel;
                    numeric_WindowW.Value = m_iWindowWidth;
                    numeric_WindowL.Value = m_iWindowLevel;
                }
                finally
                {
                    Monitor.Exit(m_mutex);
                }
            }

            if (m_curDet != null && !NVDentalSDK.NV_IsAcqing(m_curDet))
            {
                UpdateImage(m_curImage);
            }
        }

        private void numeric_WindowW_ValueChanged(object sender, EventArgs e)
        {
            if (!m_bHasImage)
            {
                return;
            }

            m_iWindowWidth = (int)numeric_WindowW.Value;
            trackBar_W.Value = m_iWindowWidth;
            CalculateByLut();

            if (m_curDet != null && !NVDentalSDK.NV_IsAcqing(m_curDet))
            {
                UpdateImage(m_curImage);
            }
        }

        private void numeric_WindowL_ValueChanged(object sender, EventArgs e)
        {
            if (!m_bHasImage)
            {
                return;
            }

            m_iWindowLevel = (int)numeric_WindowL.Value;
            trackBar_L.Value = m_iWindowLevel;
            CalculateByLut();

            if (m_curDet != null && !NVDentalSDK.NV_IsAcqing(m_curDet))
            {
                UpdateImage(m_curImage);
            }
        }

        private void trackBar_W_Scroll(object sender, EventArgs e)
        {
            if (!m_bHasImage)
            {
                return;
            }

            int iWidthPos = trackBar_W.Value;
            m_iWindowWidth = iWidthPos;
            numeric_WindowW.Value = m_iWindowWidth;
            CalculateByLut();

            if (m_curDet != null && !NVDentalSDK.NV_IsAcqing(m_curDet))
            {
                UpdateImage(m_curImage);
            }
        }

        private void trackBar_L_Scroll(object sender, EventArgs e)
        {
            if (!m_bHasImage)
            {
                return;
            }

            int iWidthPos = trackBar_L.Value;
            m_iWindowLevel = iWidthPos;
            numeric_WindowL.Value = m_iWindowLevel;
            CalculateByLut();

            if (m_curDet != null && !NVDentalSDK.NV_IsAcqing(m_curDet))
            {
                UpdateImage(m_curImage);
            }
        }
    }
}
