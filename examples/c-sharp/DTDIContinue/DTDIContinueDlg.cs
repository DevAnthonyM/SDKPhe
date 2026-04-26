using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Collections;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;
using Detector;
using Detector.Types;
using nvDTDI;
using nvDTDI.Types;

namespace DTDIContinue
{
    public partial class DTDIContinueDlg : Form
    {
        public static nvEventCallbackHandler EventCallBackFunc;
        public static nvDTDIEventCallbackHandler DTDIEventCallBackFunc;
        /// <探测器事件委托函数>
        private int m_iFrameCnt = 0;
        private float m_dFps = 0.0f;
        private int m_iLastFrameCnt = 0;
        private int m_lastTimeStamp = System.Environment.TickCount;
        private ushort[] m_vPixel;

        private System.IntPtr m_curDet = System.IntPtr.Zero;

        private System.IntPtr m_hDTDIConv = System.IntPtr.Zero;
        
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

        public DTDIContinueDlg()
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
            InitParamList();
            return true;
        }
        
        private void InitParamList()
        {
	        string[] strTDIDirectionType = 
            {
		        "Positive", 
		        "Negative"
            };
            
	        string[] strTDIImageModeType = 
            {
		        "Normal", 
		        "Mirror"
            };

            // 初始物体运动方向选择列表
            MotionDirect.Items.AddRange(strTDIDirectionType);
            MotionDirect.SelectedIndex = 0;

            // 初始化图像模式选择列表
            ImageMode.Items.AddRange(strTDIImageModeType);
            ImageMode.SelectedIndex = 0;

	        MotionStep.Text = "0.1";
	        ExpectSize.Text = "500";
        }

        public unsafe void DealEventCallback(System.IntPtr wnd, NV_EVENTTYPE eventID, System.IntPtr lpEventData)
        {
            switch (eventID)
            {
                case NV_EVENTTYPE.NV_EVENTTYPE_ACQ:
                    {
                        if (lpEventData != System.IntPtr.Zero)
                        {
                            // 将从基础库中获取到的图像数据输入到DTDI转换器中
                            NV_ImageInfo* pImageInfo = (NV_ImageInfo*)lpEventData;
                            nvDTDISDK.NV_DTDI_InputRawData(m_hDTDIConv, ref *pImageInfo);
                        }
                    }
                    break;
            }
        }

        public unsafe void DTDIEventCallback(System.IntPtr wnd, NV_DTDI_EVENTTYPE eventID, System.IntPtr lpEventData)
        {
	        switch (eventID)
	        {
	            case NV_DTDI_EVENTTYPE.NV_DTDI_EVENTTYPE_ACQ:
		            {
			            if (lpEventData != System.IntPtr.Zero)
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

            //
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

        private bool InitAcq()
        {
            NV_DET[] arrDet = new NV_DET[8];
            // 如果没有设置目录，则默认为nvdentaldet.dll 根目录
            StringBuilder strWorkDir = new StringBuilder("");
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

            // 创建一个指定探测器的实例（可根据获取的ID，创建多个实例）
            m_curDet = NVDentalSDK.NV_CreateDetectorInstance(arrDet[0]._uDetID, strWorkDir);

            if (m_curDet == System.IntPtr.Zero)
            {
                MessageBox.Show("所选探测器不存在");
                return false;
            }

            // 事件注册
            EventCallBackFunc = new nvEventCallbackHandler(DealEventCallback);
            NVDentalSDK.NV_SetEventCallback(m_curDet, EventCallBackFunc, this.Handle);

            // 打开第一个探测器，并完成探测器的初始化操作
            if (NV_StatusCodes.NV_SC_SUCCESS != NVDentalSDK.NV_OpenDet(m_curDet))
            {
                return false;
            }

	        // 创建一个DTDI转换器，需要在设备打开后再进行
	        if (NV_StatusCodes.NV_SC_SUCCESS != nvDTDISDK.NV_DTDI_CreateConverter(m_curDet, out m_hDTDIConv))
	        {
		        return false;
	        }
            
            DTDIEventCallBackFunc = new nvDTDIEventCallbackHandler(DTDIEventCallback);
	        // 设置DTDI的图像接收函数
            if (NV_StatusCodes.NV_SC_SUCCESS != nvDTDISDK.NV_DTDI_SetDTDIConvCallback(m_hDTDIConv, DTDIEventCallBackFunc, this.Handle))
	        {
		        return false;
	        }

            return true;
        }

        private void StartAcq()
        {
            if (m_curDet == System.IntPtr.Zero)
            {
                return;
            }
            
	        // 配置成ONESHOT模式
	        nvDTDISDK.NV_DTDI_SetWorkMode(m_hDTDIConv, NV_DTDIWorkMode.NV_DTDI_CONTINUE);
	        // 配置DTDI参数
	        int iCurSel = 0;
	        // 配置运动方向参数
	        iCurSel = MotionDirect.SelectedIndex;
	        nvDTDISDK.NV_DTDI_SetMotionDirection(m_hDTDIConv, (NV_DTDIMotionDirection)iCurSel);
	        // 配置
	        iCurSel = ImageMode.SelectedIndex;
	        nvDTDISDK.NV_DTDI_SetImageMode(m_hDTDIConv, (NV_DTDIImageMode)iCurSel);
	        // 配置
	        int iSize = Convert.ToInt32(ExpectSize.Text);
	        iSize = Math.Max(1, iSize);
	        nvDTDISDK.NV_DTDI_SetExpectCombineSize(m_hDTDIConv, iSize);
	        //
            float fStep = (float)Convert.ToDouble(MotionStep.Text);
	        nvDTDISDK.NV_DTDI_SetMotionStep(m_hDTDIConv, fStep);

	        // 启动DTDI转换
            if (NV_StatusCodes.NV_SC_SUCCESS != nvDTDISDK.NV_DTDI_ConvertStart(m_hDTDIConv))
	        {
		        return;
	        }

            // 使用默认参数进行采集
            if (NV_StatusCodes.NV_SC_SUCCESS != NVDentalSDK.NV_StartAcq(m_curDet))
            {
                return;
            }
        }

        private void StopAcq()
        {
            if (m_curDet == System.IntPtr.Zero)
            {
                return;
            }

            nvDTDISDK.NV_DTDI_ConvertStop(m_hDTDIConv);

            NVDentalSDK.NV_StopAcq(m_curDet);
        }

        private void CloseAcq()
        {
            if (m_curDet != System.IntPtr.Zero)
            {
                // 停止采集
                NVDentalSDK.NV_StopAcq(m_curDet);
                // 关闭探测器设备
                NVDentalSDK.NV_CloseDet(m_curDet);
                //
                NVDentalSDK.NV_DestoryDetectorInstance(m_curDet);
            }

            if (m_hDTDIConv != System.IntPtr.Zero)
            {
                // 停止转换
                nvDTDISDK.NV_DTDI_ConvertStop(m_hDTDIConv);
                // 销毁DTDI转换器
                nvDTDISDK.NV_DTDI_DestroyConverter(m_hDTDIConv);
            }
        }

        private void BtnStartAcq_Click(object sender, EventArgs e)
        {
            // 清除显示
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

            if (m_curDet != System.IntPtr.Zero && !NVDentalSDK.NV_IsAcqing(m_curDet))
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

            if (m_curDet != System.IntPtr.Zero && !NVDentalSDK.NV_IsAcqing(m_curDet))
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

            if (m_curDet != System.IntPtr.Zero && !NVDentalSDK.NV_IsAcqing(m_curDet))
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

            if (m_curDet != System.IntPtr.Zero && !NVDentalSDK.NV_IsAcqing(m_curDet))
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

            if (m_curDet != System.IntPtr.Zero && !NVDentalSDK.NV_IsAcqing(m_curDet))
            {
                UpdateImage(m_curImage);
            }
        }
    }
}
