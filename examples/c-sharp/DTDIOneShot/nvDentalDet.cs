using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Detector.Types;

namespace Detector
{
    public abstract class DetectorDet
    {
        ////////////////////////////////////////////////
        // 探测器操作方法
        ////////////////////////////////////////////////
        // 判断探测器是否创建成功
        public abstract bool IsValid();
        // 打开设备
        public abstract NV_StatusCodes OpenDet();
        public abstract bool IsDetOpen();
        // 关闭设备
        public abstract NV_StatusCodes CloseDet();
        // 摧毁实例
        public abstract void DestoryDetectorInstance();
        // 获取最后的错误信息
        public abstract NV_StatusCodes LastErrorMsg([In, Out] Byte[] errorMsg, uint bufflen);
        // 开始采集
        public abstract NV_StatusCodes StartAcq();
        public abstract bool IsAcqing();
        // 停止采集
        public abstract NV_StatusCodes StopAcq();
        // 启动暗场校正模板
        public abstract NV_StatusCodes SetOffsetCal(NV_CorrType type);
        // 启用亮场校正模板
        public abstract NV_StatusCodes SetGainCal(NV_CorrType type);
        // 启动坏点校正模板
        public abstract NV_StatusCodes SetDefectCal(NV_CorrType type);
        // 获取暗场模板是否启用
        public abstract NV_StatusCodes GetOffsetCal(out NV_CorrType type);
        // 获取亮场模板是否启用
        public abstract NV_StatusCodes GetGainCal(out NV_CorrType type);
        // 获取坏点模板是否启用
        public abstract NV_StatusCodes GetDefectCal(out NV_CorrType type);
        public abstract NV_StatusCodes SetFrameType(NV_FRAME_TYPE frameType);

        // 设置曝光时间
        public abstract NV_StatusCodes SetExpTime(float expTime);
        public abstract NV_StatusCodes SetFramePerSecond(float iFPS);
        public abstract NV_StatusCodes SetAcqSpeedCtrlMode(NV_AcqSpeedCtrlType eAcqSpeedCtrlMode);
        public abstract NV_StatusCodes SetAcqSpeedCtrlParam(float iParam);
        // 设置最大采集帧率
        public abstract NV_StatusCodes SetMaxFrames(int maxFrames);
        // 获取曝光时间
        public abstract NV_StatusCodes GetExpTime(out float expTime);
        public abstract NV_StatusCodes GetFramePerSecond(out float iFPS);

        // 获取ROI模式图像范围
        public abstract NV_StatusCodes GetImageRange(out int offsetX, out int offsetY, out int width, out int height);


    }

    public static partial class NVDentalSDK
    {
        public static DetectorDet CreateInstance(System.UInt64 iDetID, [MarshalAs(UnmanagedType.LPStr)] StringBuilder workDir, nvEventCallbackHandler pEventHandle, System.IntPtr context)
        {
            DetectorDet det = new DetectorImpl(iDetID,workDir, pEventHandle, context);
            return (DetectorDet)det;
        }

        public static void DestroyInstance(ref DetectorDet det)
        {
            NV_DestoryDetectorInstance(((DetectorImpl)det).DetHandle);
        }
    }

    public class CImageGroupBuffer
    {
        public struct SV_ImageInfo
        {
            public Int32 iPixelType;        ///< 像素格式
            public Int32 iSizeX;            ///< 图像宽
            public Int32 iSizeY;            ///< 图像高
            public Int32 iImageSize;        ///< 图像所占的字节数

            public ushort[] usImageBuffer;  ///< 图像数据
            public Int32 iTimeStamp;		///< 时间戳
            public Int32 iMissingPackets;   ///< 丢失的包数量
            public Int32 iAnnouncedBuffers; ///< 声明缓存区大小[暂为0]
            public Int32 iQueuedBuffers;    ///< 队列缓存区大小[暂为0]
            public Int32 iOffsetX;          ///< x方向偏移量[暂未设置]
            public Int32 iOffsetY;          ///< y方向偏移量[暂未设置]
            public Int32 iAwaitDelivery;    ///< 等待传送的帧数[暂为0]
            public Int32 iBlockId;			///< GVSP协议的block-id
        }

        // 图像环形缓冲
        private SV_ImageInfo[] m_acqBuffer;
        // 已经使用缓冲长度
        private int m_iAcqBufferLen = 0;
        // 即将写入缓冲的下标
        private int m_iWriteIndex = 0;
        // 即将读取缓冲的下标
        private int m_iReadIndex = 0;
        // 保证读写数据安全的锁
        private readonly System.Threading.Mutex m_mutexAcqBuffer = new System.Threading.Mutex();

        public void CreateAcqBuffer(int iWidth, int iHeight, int iImageCount)
        {
            // 初始化图像缓冲
            m_acqBuffer = new SV_ImageInfo[iImageCount];

            // 每张图数据大小
            int iSize = iWidth * iHeight;

            // 初始化图像缓冲中的数据
            for (int i = 0; i < iImageCount; i++)
            {
                m_acqBuffer[i].usImageBuffer = new ushort[iSize];
            }
        }

        public unsafe bool WriteImageBuffer(NV_ImageInfo stImgInfo)
        {
            m_mutexAcqBuffer.WaitOne();
            int iMaxLen = m_acqBuffer.Length;

            // 已经使用缓冲长度>=缓冲最大长度
            if (m_iAcqBufferLen >= iMaxLen)
            {
                m_mutexAcqBuffer.ReleaseMutex();
                return false;
            }

            // 保持写入下标在缓冲区内
            m_iWriteIndex = m_iWriteIndex % iMaxLen;

            // 将图像数据拷贝到缓冲区内
            m_acqBuffer[m_iWriteIndex].iPixelType = stImgInfo.iPixelType;
            m_acqBuffer[m_iWriteIndex].iSizeX = stImgInfo.iSizeX;
            m_acqBuffer[m_iWriteIndex].iSizeY = stImgInfo.iSizeY;
            m_acqBuffer[m_iWriteIndex].iImageSize = stImgInfo.iImageSize;
            m_acqBuffer[m_iWriteIndex].iTimeStamp = stImgInfo.iTimeStamp;
            m_acqBuffer[m_iWriteIndex].iMissingPackets = stImgInfo.iMissingPackets;
            m_acqBuffer[m_iWriteIndex].iAnnouncedBuffers = stImgInfo.iAnnouncedBuffers;
            m_acqBuffer[m_iWriteIndex].iQueuedBuffers = stImgInfo.iQueuedBuffers;
            m_acqBuffer[m_iWriteIndex].iOffsetX = stImgInfo.iOffsetX;
            m_acqBuffer[m_iWriteIndex].iOffsetY = stImgInfo.iOffsetY;
            m_acqBuffer[m_iWriteIndex].iAwaitDelivery = stImgInfo.iAwaitDelivery;
            m_acqBuffer[m_iWriteIndex].iBlockId = stImgInfo.iBlockId;

            int iSize = m_acqBuffer[m_iWriteIndex].usImageBuffer.Length;
            for (int i = 0; i < iSize; i++)
            {
                m_acqBuffer[m_iWriteIndex].usImageBuffer[i] = stImgInfo.pImageBuffer[i];
            }

            // 已使用长度、下次写入下标增加
            m_iAcqBufferLen++;
            m_iWriteIndex++;
            m_mutexAcqBuffer.ReleaseMutex();

            return true;
        }

        public bool ReadImageBuffer(ref SV_ImageInfo stImgInfo)
        {
            m_mutexAcqBuffer.WaitOne();

            int iMaxLen = m_acqBuffer.Length;

            // 已经使用缓冲长度<=0,这表示没有数据存进来
            if (m_iAcqBufferLen <= 0)
            {
                m_mutexAcqBuffer.ReleaseMutex();
                return false;
            }

            // 保持读取下标在缓冲区内
            m_iReadIndex = m_iReadIndex % iMaxLen;

            // 确认读取的数据缓冲长度
            if (stImgInfo.usImageBuffer.Length < m_acqBuffer[m_iReadIndex].usImageBuffer.Length)
            {
                m_mutexAcqBuffer.ReleaseMutex();
                return false;
            }

            // 将图像数据读取出来
            stImgInfo.iPixelType = m_acqBuffer[m_iReadIndex].iPixelType;
            stImgInfo.iSizeX = m_acqBuffer[m_iReadIndex].iSizeX;
            stImgInfo.iSizeY = m_acqBuffer[m_iReadIndex].iSizeY;
            stImgInfo.iImageSize = m_acqBuffer[m_iReadIndex].iImageSize;
            stImgInfo.iTimeStamp = m_acqBuffer[m_iReadIndex].iTimeStamp;
            stImgInfo.iMissingPackets = m_acqBuffer[m_iReadIndex].iMissingPackets;
            stImgInfo.iAnnouncedBuffers = m_acqBuffer[m_iReadIndex].iAnnouncedBuffers;
            stImgInfo.iQueuedBuffers = m_acqBuffer[m_iReadIndex].iQueuedBuffers;
            stImgInfo.iOffsetX = m_acqBuffer[m_iReadIndex].iOffsetX;
            stImgInfo.iOffsetY = m_acqBuffer[m_iReadIndex].iOffsetY;
            stImgInfo.iAwaitDelivery = m_acqBuffer[m_iReadIndex].iAwaitDelivery;
            stImgInfo.iBlockId = m_acqBuffer[m_iReadIndex].iBlockId;

            m_acqBuffer[m_iReadIndex].usImageBuffer.CopyTo(stImgInfo.usImageBuffer, 0);

            // 已使用长度减少、下次读取下标增加
            m_iAcqBufferLen--;
            m_iReadIndex++;
            m_mutexAcqBuffer.ReleaseMutex();

            return true;
        }

        public void Reset()
        {
            m_mutexAcqBuffer.WaitOne();

            // 复位下标
            m_iWriteIndex = 0;
            m_iReadIndex = 0;
            // 复位已用缓冲
            m_iAcqBufferLen = 0;

            m_mutexAcqBuffer.ReleaseMutex();
        }
    }
}
