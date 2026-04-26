using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Detector.Types;

namespace Detector
{
    namespace Types
    {
        /// @brief 探测器设备ID
        using NV_DETID = System.UInt64;
        /// @brief 探测器设备句柄
        using HDET = System.IntPtr;

        /// @brief 硬件系统工作状态，位变量
        using NV_SYSTEMSTATUS = System.Int32;

        /// @brief Api接口返回值类型定义
        using NV_StatusType = System.Int32;

        public class CConstants
        {
            /// @brief 探测器缺省设备ID 用于快速实现连接和采图
            public const NV_DETID DEFAULT_DETID = 0xcfffffffffffffff;

            /// @brief 探测器缺省设备句柄 用于快速实现连接和采图
            public HDET DEFAULT_HDET = (HDET)0xffccccff;
        }

        ///< 采集图像回调
        public delegate void nvEventCallbackHandler(System.IntPtr wnd, NV_EVENTTYPE eventID, System.IntPtr lpEventData);

        /// @brief 像素坐标信息
        public struct SV_PixelPos
        {
            int iPosX;
            int iPosY;
        };

        public unsafe struct NV_ImageInfo
        {
            public Int32 iPixelType;			///< 像素格式
            public Int32 iSizeX;                ///< 图像宽
            public Int32 iSizeY;                ///< 图像高
            public Int32 iImageSize;            ///< 图像所占的字节数

            public ushort* pImageBuffer;		///< 图像数据指针
            public Int32 iTimeStamp;			///< 时间戳
            public Int32 iMissingPackets;       ///< 丢失的包数量
            public Int32 iAnnouncedBuffers;     ///< 声明缓存区大小[暂为0]
            public Int32 iQueuedBuffers;        ///< 队列缓存区大小[暂为0]
            public Int32 iOffsetX;              ///< x方向偏移量[暂未设置]
            public Int32 iOffsetY;              ///< y方向偏移量[暂未设置]
            public Int32 iAwaitDelivery;        ///< 等待传送的帧数[暂为0]
            public Int32 iBlockId;			    ///< GVSP协议的block-id
        }

        public unsafe struct NV_DetectorInfo
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
            public char[] ManufactureName;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
            public char[] ModelName;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
            public char[] DeviceVersion;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 48)]
            public char[] ManufacturerSpecificInformation;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
            public char[] SerialNumber;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
            public char[] UserDefinedName;
        }

        /// @brief 图像像素格式(位数)
        public enum NV_PixelFormat
        {
            NV_PF_Mono16 = 0x01100007,	///< 16位图像数据(默认值)
            NV_PF_Mono14 = 0x01100025,	///< 14位图像数据
            NV_PF_Mono12 = 0x01100005,	///< 12位图像数据
            NV_PF_Mono8 = 0x01080001	///< 8位图像数据
        }

        public unsafe struct NV_Version
        {
            public int FirmwareVersion;	///< 探测器的应用软件版本
            public int KernelVersion;		///< 探测器的系统内核版本
            public int HardwareVersion;	///< 探测器的处理板版本
        }

        public enum NV_AcquisitionMode
        {
            NV_CONTINUE = 0,				///< 连续工作模式(默认值)
            NV_FALLING_EDGE_TRIGGER,	    ///< 下降沿触发模式
            NV_RISING_EDGE_TRIGGER,		    ///< 上升沿触发模式
            NV_LOW_LEVEL_TRIGGER,		    ///< 高电平触发模式
            NV_HIGH_LEVEL_TRIGGER,		    ///< 低电平触发模式
            NV_SNAP_SHOT_TRIGGER			///<快照模式
        }

        public enum NV_ShutterMode
        {
            NV_ROLLING_SHUTTER = 0,			///< 滚动快门(默认值)
            NV_GLOBAL_SHUTTER			    ///< 全局快门
        }

        public enum NV_BinningMode
        {
            NV_BINNING_1X1 = 0,				///< 1x1binning(默认值)
            NV_BINNING_2X2,					///< 2x2binning
            NV_BINNING_3X3,					///< 3x3binning
            NV_BINNING_4X4,					///< 4x4binning
            NV_BINNING_2X1,					///< 2x1binning
        }


        public enum NV_Gain
        {
            NV_GAIN_01,					///< Sensor的增益档位：0.1PF
            NV_GAIN_04,					///< Sensor的增益档位：0.4PF
            NV_GAIN_07,					///< Sensor的增益档位：0.7PF
            NV_GAIN_10					///< Sensor的增益档位：1.0PF
        }

        public enum NV_CorrType
        {
            NV_CORR_OFF = 0,				///< 关闭校正
            NV_CORR_ON			///< 开启校正
        }

        /// @brief 图像输出旋转类型
        public enum NV_RotateType
        {
            NV_ROTATE_NORMAL = 0,       /// < 不旋转
            NV_ROTATE_LEFT_90DEGREE,	/// < 向左旋转90度
            NV_ROTATE_RIGHT_90DEGREE	/// < 向右旋转90度
        };

        public enum NV_AcqSpeedCtrlType
        {
            NV_ACQSPEED_CTRL_EXPTIME = 0,		/// < 使用积分时间控制帧率
            NV_ACQSPEED_CTRL_FPS				/// < 使用FPS控制帧率
        }

        public enum NV_StatusCodes
        {
            NV_SC_SUCCESS = 0,      ///< OK      
            NV_SC_ERROR = -1001,  ///< Generic errorcode
            NV_SC_ERR_NOT_INITIALIZED = -1002,
            NV_SC_ERR_NOT_IMPLEMENTED = -1003,
            NV_SC_ERR_RESOURCE_IN_USE = -1004,
            NV_SC_ACCESS_DENIED = -1005,  ///< Access denied
            NV_SC_INVALID_HANDLE = -1006,  ///< Invalid handle
            NV_SC_INVALID_ID = -1007,  ///< Invalid ID
            NV_SC_NO_DATA = -1008,  ///< No data
            NV_SC_INVALID_PARAMETER = -1009,  ///< Invalid parameter
            NV_SC_FILE_IO = -1010,  ///< File IO error
            NV_SC_TIMEOUT = -1011,  ///< Timeout
            NV_SC_ERR_ABORT = -1012,  /* GenTL v1.1 */
            NV_SC_INVALID_BUFFER_SIZE = -1013,  ///< Invalid buffer size
            NV_SC_ERR_NOT_AVAILABLE = -1014,  /* GenTL v1.2 */
            NV_SC_INVALID_ADDRESS = -1015,  /* GenTL v1.3 */
            NV_SC_INVALID_INDEX = -1016,  /*Invalid Index*/

            NV_SC_ERR_CUSTOM_ID = -10000,
            NV_SC_INVALID_FILENAME = -10001, ///< Invalid file name
            NV_SC_GC_ERROR = -10002, ///< GenICam error. 
            NV_SC_VALIDATION_ERROR = -10003, ///< Settings File Validation Error. 
            NV_SC_VALIDATION_WARNING = -10004, ///< Settings File Validation Warning. 
            NV_SC_UNSUPPORTED = -10005,	///< unsupported function
        }

        public enum NV_FRAME_TYPE
        {
            MTU_1KB = 0,
            MTU_4KB,
            MTU_9KB,
            MTU_16KB
        }

        public enum NV_LANGUAGE
        {
            NV_CHINESE = 0,
            NV_ENGLISH = 1
        }

        /// @brief 探测器对象
        public unsafe struct NV_DET
        {
            public NV_DETID _uDetID;	// 探测器ID
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
            public char[] ManufactureName;		//制造商
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
            public char[] ModelName;		// 模块名
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
            public char[] DeviceVersion;		// 设备版本
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 48)]
            public char[] SerialNumber;		// 设备序号
        };

        public enum NV_EVENTTYPE
        {
            NV_EVENTTYPE_ACQ = 0x00000001,  //采集图像类型回调
            NV_EVENTTYPE_MAXFRAME = 0x00000002,      //采集到最大帧回调
            NV_EVENTTYPE_OFFSETCALFINISH = 0x00000003,  //本地校正完成回调
            NV_EVENTTYPE_GAINCALFINISH = 0x00000004,  //增益校正完成回调
            NV_EVENTTYPE_DEFECTCALFINISH = 0x00000005,  //坏点校正完成回调
            NV_EVENTTYPE_OPENXRAY = 0x00000006,     //打开X光提示回调
            NV_EVENTTYPE_CLOSEXRAY = 0x00000007,     //关闭X光提示回调
            NV_EVENTTYPE_TEMPERATURE = 0x00000008,   //硬件温度变化回调
            NV_EVENTTYPE_SYSTEMSTATUS = 0x00000009,   //系统状态变化回调
            NV_EVENTTYPE_CONNBREAK = 0x0000000a,    //连接断开回调
            NV_EVENTTYPE_AUTOOFFSETCAL = 0x0000000b,  //自动本底校正回调
        };

        /// @note NV_EVENTTYPE_TEMPERATURE 返回的数据
        public unsafe struct NV_EVENTDATA_TEMPERATURE
        {
            public float temperature1;
            public float temperature2;
        };

        /// @note NV_EVENTTYPE_SYSTEMSTATUS 返回的数据
        public unsafe struct NV_EVENTDATA_STATUS
        {
            public int status1;
            public int status2;
        };

        /// @note NV_EVENTTYPE_AUTOOFFSETCAL 返回的数据
        public unsafe struct NV_EVENTDATA_AUTOOFFSET_PROGRESS
        {
            public int total;
            public int progress;
        };

        /// @note NV_EVENTTYPE_OFFSETCALFINISH 
        /// @note NV_EVENTTYPE_GAINCALFINISH 
        /// @note NV_EVENTTYPE_DEFECTCALFINISH 
        /// 返回的数据
        public unsafe struct NV_EVENTDATA_CORR_RESULT
        {
            bool success;		// 校准结果
            char* pTemplateData;	//模板数据指针
            int iTempSize;	// 模板数据大小
        };

        /// @note NV_EVENTTYPE_OPENXRAY 返回的数据
        public unsafe struct NV_EVENTDATA_OPENXRAY_DATA
        {
            public int targetPixelValue;
        };
    }
  
    public class DetectorImpl : DetectorDet
    {
        protected System.IntPtr m_curIntptr = IntPtr.Zero;

        public System.IntPtr DetHandle
        {
            get {return m_curIntptr;}
        }

        public DetectorImpl(System.UInt64 iDetID, [MarshalAs(UnmanagedType.LPStr)] StringBuilder workDir, nvEventCallbackHandler pEventHandle, System.IntPtr context)
        {
            m_curIntptr = NVDentalSDK.NV_CreateDetectorInstance(iDetID, workDir);
            if (m_curIntptr == IntPtr.Zero)
            {
                return;
            }

            SetEventCallback(pEventHandle, context);         
        }

        public override bool IsValid()
        {
            if (IntPtr.Zero == m_curIntptr)
            {
                return false;
            }

            return true;
        }

        public override NV_StatusCodes OpenDet()
        {
            if (IntPtr.Zero == m_curIntptr)
            {
                return NV_StatusCodes.NV_SC_ERROR;
            }
            return NVDentalSDK.NV_OpenDet(m_curIntptr);
          
        }

        public override bool IsDetOpen()
        {
           if (IntPtr.Zero == m_curIntptr)
            {
                return false;
            }
            return NVDentalSDK.NV_IsDetOpen(m_curIntptr);
        }
        public override NV_StatusCodes CloseDet()
        {
            if (IntPtr.Zero == m_curIntptr)
            {
                return NV_StatusCodes.NV_SC_ERROR;
            }
            return NVDentalSDK.NV_CloseDet(m_curIntptr);
        }

        public override void DestoryDetectorInstance()
        {
            if (IntPtr.Zero == m_curIntptr)
            {
                return;
            }

            NVDentalSDK.NV_DestoryDetectorInstance(m_curIntptr);
        }
        
        public NV_StatusCodes SetEventCallback(nvEventCallbackHandler pCallback, System.IntPtr context)
        {
            if (IntPtr.Zero == m_curIntptr)
            {
                return NV_StatusCodes.NV_SC_ERROR;
            }
            return NVDentalSDK.NV_SetEventCallback(m_curIntptr, pCallback, context);
        }
        public override NV_StatusCodes LastErrorMsg([In, Out] Byte[] errorMsg, uint bufflen)
        {
            if (IntPtr.Zero == m_curIntptr)
            {
                return NV_StatusCodes.NV_SC_ERROR;
            }
            return NVDentalSDK.NV_LastErrorMsg(m_curIntptr, errorMsg, bufflen);
        }
        public override NV_StatusCodes StartAcq()
        {
             if (IntPtr.Zero == m_curIntptr)
            {
                return NV_StatusCodes.NV_SC_ERROR;
            }
            return NVDentalSDK.NV_StartAcq(m_curIntptr);
        }
        public override bool IsAcqing()
        {
            if (IntPtr.Zero == m_curIntptr)
            {
                return false;
            }
            return NVDentalSDK.NV_IsAcqing(m_curIntptr);
        }
        public override NV_StatusCodes StopAcq()
        {
            if (IntPtr.Zero == m_curIntptr)
            {
                return NV_StatusCodes.NV_SC_ERROR;
            }
            return NVDentalSDK.NV_StopAcq(m_curIntptr);
        }
        public override NV_StatusCodes SetOffsetCal(NV_CorrType type)
        {
            if (IntPtr.Zero == m_curIntptr)
            {
                return NV_StatusCodes.NV_SC_ERROR;
            }
            return NVDentalSDK.NV_SetOffsetCal(m_curIntptr, type);
        }
        public override NV_StatusCodes SetGainCal(NV_CorrType type)
        {
            if (IntPtr.Zero == m_curIntptr)
            {
                return NV_StatusCodes.NV_SC_ERROR;
            }
            return NVDentalSDK.NV_SetGainCal(m_curIntptr, type);
        }
        public override NV_StatusCodes SetDefectCal(NV_CorrType type)
        {
            if (IntPtr.Zero == m_curIntptr)
            {
                return NV_StatusCodes.NV_SC_ERROR;
            }
            return NVDentalSDK.NV_SetDefectCal(m_curIntptr, type);
        }
        public override NV_StatusCodes GetOffsetCal(out NV_CorrType type)
        {
            if (IntPtr.Zero == m_curIntptr)
            {
                type = NV_CorrType.NV_CORR_OFF;
                return NV_StatusCodes.NV_SC_ERROR;
            }

            return NVDentalSDK.NV_GetOffsetCal(m_curIntptr, out type);
        }
        public override NV_StatusCodes GetGainCal(out NV_CorrType type)
        {
            if (IntPtr.Zero == m_curIntptr)
            {
                type = NV_CorrType.NV_CORR_OFF;
                return NV_StatusCodes.NV_SC_ERROR;
            }
            return NVDentalSDK.NV_GetGainCal(m_curIntptr, out type);
        }
        public override NV_StatusCodes GetDefectCal(out NV_CorrType type)
        {
            if (IntPtr.Zero == m_curIntptr)
            {
                type = NV_CorrType.NV_CORR_OFF;
                return NV_StatusCodes.NV_SC_ERROR;
            }
            return NVDentalSDK.NV_GetDefectCal(m_curIntptr, out type);
        }

        public override NV_StatusCodes SetFrameType(NV_FRAME_TYPE frameType)
        {
            if (IntPtr.Zero == m_curIntptr)
            {
                return NV_StatusCodes.NV_SC_ERROR;
            }
            return NVDentalSDK.NV_SetFrameType(m_curIntptr, frameType);
        }

        public override NV_StatusCodes SetExpTime(float expTime)
        {
            if (IntPtr.Zero == m_curIntptr)
            {
                return NV_StatusCodes.NV_SC_ERROR;
            }
            return NVDentalSDK.NV_SetExpTime(m_curIntptr, expTime);
        }

        public override NV_StatusCodes SetFramePerSecond(float iFPS)
        {
            if (IntPtr.Zero == m_curIntptr)
            {
                return NV_StatusCodes.NV_SC_ERROR;
            }
            return NVDentalSDK.NV_SetFramePerSecond(m_curIntptr, iFPS);
        }

        public override NV_StatusCodes SetAcqSpeedCtrlMode(NV_AcqSpeedCtrlType eAcqSpeedCtrlMode)
        {
            if (IntPtr.Zero == m_curIntptr)
            {
                return NV_StatusCodes.NV_SC_ERROR;
            }
            return NVDentalSDK.NV_SetAcqSpeedCtrlMode(m_curIntptr, eAcqSpeedCtrlMode);
        }

        public override NV_StatusCodes SetAcqSpeedCtrlParam(float iParam)
        {
            if (IntPtr.Zero == m_curIntptr)
            {
                return NV_StatusCodes.NV_SC_ERROR;
            }
            return NVDentalSDK.NV_SetAcqSpeedCtrlParam(m_curIntptr, iParam);
        }

        public override NV_StatusCodes SetMaxFrames(int maxFrames)
        {
            if (IntPtr.Zero == m_curIntptr)
            {
                return NV_StatusCodes.NV_SC_ERROR;
            }
            return NVDentalSDK.NV_SetMaxFrames(m_curIntptr, maxFrames);
        }

        public override NV_StatusCodes GetExpTime(out float expTime)
        {
            if (IntPtr.Zero == m_curIntptr)
            {
                expTime = 0;
                return NV_StatusCodes.NV_SC_ERROR;
            }
            return NVDentalSDK.NV_GetExpTime(m_curIntptr, out expTime);
        }

        public override NV_StatusCodes GetFramePerSecond(out float iFPS)
        {
            if (IntPtr.Zero == m_curIntptr)
            {
                iFPS = 0;
                return NV_StatusCodes.NV_SC_ERROR;
            }
            return NVDentalSDK.NV_GetFramePerSecond(m_curIntptr, out iFPS);
        }

        public override NV_StatusCodes GetImageRange(out int offsetX, out int offsetY, out int width, out int height)
        {
            if (IntPtr.Zero == m_curIntptr)
            {
                offsetX = 0;
                offsetY = 0;
                width = 0;
                height = 0;
                return NV_StatusCodes.NV_SC_ERROR;
            }
            return NVDentalSDK.NV_GetImageRange(m_curIntptr, out offsetX, out offsetY, out width, out height);
        }
        
    }

    public  static partial class NVDentalSDK
    {
        /////////////////////////////////////////////////////////////////////////
        /// @brief						枚举网络上发现的探测器设备
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /// @param [in out] pDetBuffer			探测器缓冲区指针
        /// @param [in] iCount			探测器个数
        /// @note						不允许对获取到的缓冲区进行修改或删除，否则会导致程序崩溃
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_EnumDets([In, Out] NV_DET[] pDets, int iBufferSize, out int iCount);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						创建探测器实例
        /// @retval	HDET					返回设备句柄，该句柄可转换为CDetector 对象指针
        /// @param [in] uDetID				探测器ID
        /// @param [in] pWorkPath			工作目录
        /// @note						该函数创建一个探测器实例，当探测器不再使用时必须调用 @c NV_DestoryDetectorInstance(HDET hDet)
        /// 推荐在打开探测器设备前使用NV_EnumDets 获取探测器的数量，然后使用此函数创建实例
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern System.IntPtr NV_CreateDetectorInstance(System.UInt64 uDetID, [MarshalAs(UnmanagedType.LPStr)] StringBuilder workdir);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						销毁探测器实例
        /// @retval	void		
        /// @param [in] HDET				探测器句柄,由NV_CreateDetectorInstance函数创建
        /// @note						探测器不再使用时必须调用 @c NV_DestoryDetectorInstance(HDET hDet)
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern void NV_DestoryDetectorInstance(System.IntPtr hDet);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						打开探测器，读取配置文件初始化到硬件，并启动温度和状态监控线程
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /// @note						该函数用户打开探测器，当探测器不再使用时必须调用 @c NV_CloseDet(System.IntPtr hDet)
        /// @sa @c NV_CloseDet(System.IntPtr hDet)
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_OpenDet(System.IntPtr hDet);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						是否已经打开了探测器
        /// @retval	bool					返回是否打开的状态值，未打开为false,已打开为true
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool NV_IsDetOpen(System.IntPtr hDet);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						关闭探测器，并停止温度和状态监控线程
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /// @note						当探测器关闭时，清理所用资源
        /// @sa @c NV_OpenDet(System.IntPtr hDet)
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_CloseDet(System.IntPtr hDet);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						设置采集回调
        /// @param [in] pCallback		采集回调函数
        /// @param [in] pCallbackData	回调上下文
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_SetEventCallback(System.IntPtr hDet, nvEventCallbackHandler pCallback, System.IntPtr context);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取时间回调函数，内部温度改变事件、状态改变事件、图像接收到事件等
        /// @param [out] pCallback		回调函数指针
        /// @param [out] pCallbackData	回调函数附带指针，在回调函数中直接返回
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /// @note						一般调用NV_OpenDet后，直接调用次函数
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_GetEventCallback(System.IntPtr hDet, out nvEventCallbackHandler pCallback, out System.IntPtr context);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取传感器尺寸
        /// @param [out] sensorWidth	传感器宽
        /// @param [out] sensorHeight	传感器高
        /// @param [out] bits			传感器位数
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_GetSensorSize(System.IntPtr hDet, out int sensorWidth, out int sensorHeight, out int bits);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取版本信息
        /// @param [out] version		探测器版本信息
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_GetVersion(System.IntPtr hDet, out NV_Version version);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取探测器序列号
        /// @param [out] pBuffer		探测器序列号
        /// @param [out] pSize			序列号缓存长度
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_GetSerialNum(System.IntPtr hDet, [In, Out] Byte[] pBuffer, out  ulong pSize);

        /* AcquisitionControl */
        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取探测器支持的采集模式
        /// @param [in out] pMode			模式缓冲区指针
        /// @param [in] iBufLen			缓冲区长度
        /// @param [out] iCnt			支持的模式总数 
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS

        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_EnumAcquisitionMode(System.IntPtr hDet, [In, Out] NV_AcquisitionMode[] pMode, int iBufLen, out int iCnt);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取探测器支持的快门模式
        /// @param [in out] pMode			模式缓冲区指针
        /// @param [in] iBufLen			缓冲区长度
        /// @param [out] iCnt			支持的模式总数 
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS

        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_EnumShutterMode(System.IntPtr hDet, [In, Out]  NV_ShutterMode[] pMode, int iBufLen, out int iCnt);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取探测器支持的binning模式
        /// @param [in out] pMode			模式缓冲区指针
        /// @param [in] iBufLen			缓冲区长度
        /// @param [out] iCnt			支持的模式总数 
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS

        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_EnumBinningMode(System.IntPtr hDet, [In, Out]  NV_BinningMode[] pMode, int iBufLen, out int iCnt);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取探测器支持的GAIN档位
        /// @param [out] iCnt			支持的增益档位总数 
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESSSSS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_EnumGains(System.IntPtr hDet, out int iCnt);
        
	    /////////////////////////////////////////////////////////////////////////
	    /// @brief						获取探测器支持的数字增益档位
	    /// @param [in] HDET				探测器句柄,由NV_CreateDetectorInstance函数创建
	    /// @param [out] iCnt			支持的数字增益档位总数 
	    /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_EnumDigitalGains(System.IntPtr hDet, out int iCnt);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取探测器档位描述信息
        /// @param [in] iGainIndex			增益档序号
        /// @param [in out] pBuffer			描述信息缓冲区指针
        /// @param [in] iBufLen			缓冲区长度
        /// @note						增益档位序号从0 开始，最大为支持的总数-1
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_GetGainDescription(System.IntPtr hDet, int iGainIndex, [In, Out] Byte[] pBuffer, int iBufLen);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取探测器数字增益档位描述信息
        /// @param [in] HDET				探测器句柄,由NV_CreateDetectorInstance函数创建
        /// @param [in] iGainIndex		数字增益档序号
        /// @param [in out] pBuffer		描述信息缓冲区指针
        /// @param [in] iBufLen			缓冲区长度
        /// @note						增益档位序号从0 开始，最大为支持的总数-1
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_GetDigitalGainDescription(System.IntPtr hDet, int iGainIndex, [In, Out] Byte[] pBuffer, int iBufLen);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						设置采集模式
        /// @param [in] aMode			采集模式 
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_SetAcquisitionMode(System.IntPtr hDet, NV_AcquisitionMode aMode);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						设置快门模式	
        /// @param [in] sMode			快门模式
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_SetShutterMode(System.IntPtr hDet, NV_ShutterMode sMode);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						设置Binning模式
        /// @param [in] bMode			Binning模式
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_SetBinningMode(System.IntPtr hDet, NV_BinningMode bMode);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取采集模式
        /// @param [out] aMode			采集模式
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_GetAcquisitionMode(System.IntPtr hDet, out NV_AcquisitionMode aMode);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取快门模式
        /// @param [out] sMode			快门模式
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_GetShutterMode(System.IntPtr hDet, out NV_ShutterMode sMode);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取Binning模式
        /// @param [out] bMode			Binning模式
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_GetBinningMode(System.IntPtr hDet, out NV_BinningMode bMode);

        /* WorkControl */
        /////////////////////////////////////////////////////////////////////////
        /// @brief						设置触发输入是否反向
        /// @param [out] bReverse			是否反向
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_SetTriggerInReversionStatus(System.IntPtr hDet, bool bReverse);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取触发输入是否反向
        /// @param [out] bReverse			是否反向
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_GetTriggerInReversionStatus(System.IntPtr hDet, out bool bReverse);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						设置触发输出是否反向
        /// @param [out] bReverse			是否反向
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /// 
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_SetTriggerOutReversionStatus(System.IntPtr hDet, bool bReverse);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取触发输出的反向状态
        /// @param [out] bReverse			是否反向
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /// 
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_GetTriggerOutReversionStatus(System.IntPtr hDet, out bool bReverse);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						设置增益档
        /// @param [in] gain			增益档
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_SetGain(System.IntPtr hDet, int gain);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						设置增益档
        /// @param [in] iGainIndex			增益档序号
        /// @note						增益档位序号从0 开始，最大为支持的总数-1
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /// 
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_SetGainEx(System.IntPtr hDet, int iGainIndex);
        
	    /////////////////////////////////////////////////////////////////////////
	    /// @brief						设置数字增益档
	    /// @param [in] HDET				探测器句柄,由NV_CreateDetectorInstance函数创建
	    /// @param [in] iGainIndex			增益档序号
	    /// @note						增益档位序号从0 开始，最大为支持的总数-1
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_SetDigitalGainEx(System.IntPtr hDet, int iGainIndex);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						设置ROI模式图像范围
        /// @param [in] offsetX			图像起始列
        /// @param [in] offsetY			图像起始行
        /// @param [in] width			图像宽
        /// @param [in] height			图像高
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_SetImageRange(System.IntPtr hDet, int offsetX, int offsetY, int width, int height);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						设置探测器的积分时间(System.IntPtr hDet, 即X射线出线时间)，单位0.1ms。当AcquisitionMode是CONTINUE、FALLING_EDGE_TRRIGER及RISING_EDGE_TRIGGER时，以该设定值作为Sensor的积分窗口时间
        /// @param [in] expTime			探测器的积分时间(System.IntPtr hDet, 即X射线出线时间)
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /// @note					v1.3.0.0版之后的SDK不推荐使用该函数，该函数等效于以下两步操作，
        ///                            使用NV_SetAcqSpeedCtrlMode将控制模式切换为通过曝光时间控制速度
        ///						    使用NV_SetAcqSpeedCtrlParam配置了参数
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_SetExpTime(System.IntPtr hDet, float expTime);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						设置探测器的采集帧率
        /// @param [in] iFPS			采集帧率（会自动根据探测器类型计算探测器的积分时间）
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /// @note					v1.3.0.0版之后的SDK不推荐使用该函数，该函数等效于以下两步操作，
        ///                            使用NV_SetAcqSpeedCtrlMode将控制模式切换为FPS
        ///						    使用NV_SetAcqSpeedCtrlParam配置了参数
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_SetFramePerSecond(System.IntPtr hDet, float iFPS);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						设置探测器的采集速度控制模式
        /// @param [in] eAcqSpeedCtrlMode	控制模式（积分时间和FPS控制）
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_SetAcqSpeedCtrlMode(System.IntPtr hDet, NV_AcqSpeedCtrlType eAcqSpeedCtrlMode);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						设置探测器的采集速度控制参数
        /// @param [in] eAcqSpeedCtrlMode	控制参数
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /// @note						当控制模式为NV_ACQSPEED_CTRL_EXPTIME时，设置的参数为积分时间，单位为0.1ms
        ///								当控制模式为NV_ACQSPEED_CTRL_FPS时，设置的参数为帧率，单位为每秒多少张图
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_SetAcqSpeedCtrlParam(System.IntPtr hDet, float iParam);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						设置该序列的最大图像帧数。
        /// @param [in] maxFrames		该序列的最大图像帧数。当为0时，不限制图像帧数
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /// @note						当maxFrames不为0时，达到最大帧数会自动停止采集。
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_SetMaxFrames(System.IntPtr hDet, int maxFrames);

        /*
        v1.0.0.50之后的SDK不推荐使用NV_GetGain的函数，因为它可能会造成编码不便，在探测器更换为其他型号时可能还需要对代码进行更改。
        推荐使用NV_EnumGains函数来获取探测器支持档位个数，使用NV_GetGainDesctription获取档位名称描述。
        推荐使用NV_SetGainEx函数设置增益档位，使用NV_GetGainEx函数获取增益档位。
        */

        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取增益档
        /// @param [out] gain			增益档
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_GetGain(System.IntPtr hDet, out int gain);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取增益档
        /// @param [out] iGainIndex			增益档序号
        /// @note						增益档位序号从0 开始，最大为支持的总数-1
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_GetGainEx(System.IntPtr hDet, out int iGainIndex);
        
	    /////////////////////////////////////////////////////////////////////////
	    /// @brief						获取数字增益档
	    /// @param [in] HDET				探测器句柄,由NV_CreateDetectorInstance函数创建
	    /// @param [out] iGainIndex		增益档序号
	    /// @note						增益档位序号从0 开始，最大为支持的总数-1
	    /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_GetDigitalGainEx(System.IntPtr hDet, out int iGainIndex);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取ROI模式图像范围
        /// @param [out] offsetX		图像起始列
        /// @param [out] offsetY		图像起始行
        /// @param [out] width			图像宽
        /// @param [out] height			图像高
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_GetImageRange(System.IntPtr hDet, out int offsetX, out int offsetY, out int width, out int height);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取探测器的积分时间(System.IntPtr hDet, 即X射线出线时间)，单位0.1ms。当AcquisitionMode是CONTINUE、FALLING_EDGE_TRRIGER及RISING_EDGE_TRIGGER时，以该设定值作为Sensor的积分窗口时间
        /// @param [out] expTime		探测器的积分时间(System.IntPtr hDet, 即X射线出线时间)
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_GetExpTime(System.IntPtr hDet, out float expTime);

        /////////////////////////////////////////////////////////////////////////
        /// @brief					获取探测器的采集帧率
        /// @param [out] iFPS			探测器的采集帧率
        /// @retval	NV_StatusCodes	返回状态码，若成功则返回NV_SC_SUCCESS
        /// @note					v1.3.0.0版之后，如果当前的采集速度控制模式不是FPS模式，则会返回失败
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_GetFramePerSecond(System.IntPtr hDet, out float iFPS);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取探测器的采集速度控制模式
        /// @param [out] eAcqSpeedCtrlMode	控制模式（积分时间和FPS控制）
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_GetAcqSpeedCtrlMode(System.IntPtr hDet, out NV_AcqSpeedCtrlType eAcqSpeedCtrlMode);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取探测器的采集速度控制参数
        /// @param [out] eAcqSpeedCtrlMode	控制参数
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /// @note						当控制模式为NV_ACQSPEED_CTRL_EXPTIME时，返回的参数为积分时间，单位为0.1ms
        ///								当控制模式为NV_ACQSPEED_CTRL_FPS时，返回的参数为帧率，单位为每秒多少张图
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_GetAcqSpeedCtrlParam(System.IntPtr hDet, out float iParam);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取该序列的最大图像帧数。
        /// @param [out] maxFrames		该序列的最大图像帧数。当为0时，不限制图像帧数
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_GetMaxFrames(System.IntPtr hDet, out int maxFrames);

        /* Acq */
        /////////////////////////////////////////////////////////////////////////
        /// @brief						创建采图缓冲区
        /// @param [in] imgCount		要缓存的图像总张数
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /// @note						调用该函数之前必须确保探测器已经打开，否则会返回失败。
        ///								如果缓冲区满则覆盖最早的数据，读索引向后移动。
        ///								不再使用缓冲区时必须调用 @c NV_AcqBufferDestroy(System.IntPtr hDet)释放。如果之前的缓冲区没有释放，则函数返回失败。
        ///								如果图像大小改变(System.IntPtr hDet, 改变Binning模式或设置图像宽高)，SDK自动调整到适合图像宽高的缓冲区，缓存的图像总张数不变。
        /// @sa @c NV_AcqBufferDestroy(System.IntPtr hDet)
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_AcqBufferCreate(System.IntPtr hDet, uint imgCount);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取采图缓冲区可读图像张数
        /// @param [out] readableNum	采图缓冲区可读图像张数
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_AcqBufferReadableNum(System.IntPtr hDet, out uint readableNum);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						读取采图缓冲区一张图像
        /// @param [out] imgInfo		读出的图像内容
        /// @param [in] milliseconds	等待读取的时间
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /// @note						先进先出，顺序读取，即：最早采集到的图像最先读出。
        ///								如果有数据被覆盖，读索引会自动向后移动。读到的数据始终是最先进入队列的数据。
        ///								若设置milliseconds为0，则没有可读数据会立即返回；若设置milliseconds>0，则阻塞milliseconds毫秒直到超时或有数据可读
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_AcqBufferReadImage(System.IntPtr hDet, out NV_ImageInfo imgInfo, ulong milliseconds = 0);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取已缓存的图像张数总数
        /// @retval	NV_StatusCodes		返回状态码图像张数
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern int NV_AcqBufferGetNumFrames(System.IntPtr hDet);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						从缓存中获取一张指定的图像
        /// @param [in] index		图像索引
        /// @param [in out] frame		图像数据缓冲区指针
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_AcqBufferGetImage(System.IntPtr hDet, int index, out ushort[] frame);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						清空采图缓冲区，即全置0
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_AcqBufferClear(System.IntPtr hDet);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						释放采图缓冲区
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /// @note						该函数负责回收资源。
        ///								不再使用采图缓冲区时，必须调用该函数，否则会造成内存泄漏。
        /// @sa @c NV_AcqBufferCreate(System.IntPtr hDet)
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_AcqBufferDestroy(System.IntPtr hDet);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						开始采集
        /// @param [in] pCallback		采集到达最大帧回调函数
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /// @note						该函数创建新线程接收数据，并发送"AcquisitionStart"命令启动采集，然后立即返回。
        ///								如果MaxFrame不为0，采集到最大帧数时，自动发送"AcquisitionStop"命令停止采集，并回调用户提供的回调函数。
        ///								采集过程中用户可以自己调用 @c NV_StopAcq(System.IntPtr hDet)结束采集。
        ///								SDK提供两种方式获取图像数据：1.设置回调函数 @c NV_SetAcqCallback(System.IntPtr hDet); 2.创建缓冲区 @c NV_AcqBufferCreate(System.IntPtr hDet) @c NV_AcqBufferReadImage(System.IntPtr hDet)
        /// @sa @c NV_StopAcq(System.IntPtr hDet) @c NV_SetAcqCallback(System.IntPtr hDet) @c NV_AcqBufferCreate(System.IntPtr hDet) @c NV_AcqBufferReadImage(System.IntPtr hDet) ..
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_StartAcq(System.IntPtr hDet);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						是否正在采集
        /// @retval	bool					返回是否正在采集的状态，未采集为false,已采集为true
        ///								采集过程中用户调用该函数以结束采集。
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool NV_IsAcqing(System.IntPtr hDet);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						结束采集
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /// @note						该函数发送"AcquisitionStop"命令停止采集，并结束 @c NV_StartAcq(System.IntPtr hDet)创建的接收数据线程。
        ///								采集过程中用户调用该函数以结束采集。
        /// @sa @c NV_StartAcq(System.IntPtr hDet)
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_StopAcq(System.IntPtr hDet);


        /////////////////////////////////////////////////////////////////////////
        /// @brief						设置是否启用多帧叠加输出,是否启用运动侦测,同时设置叠加张数，即采集输出的图像为叠加后的图像
        /// @param [in] HDET			探测器句柄,由NV_CreateDetectorInstance函数创建
        /// @param [in] bEnable			是否启用多帧叠加输出
        /// @param [in] bMotionDetection是否启用运动侦测
        /// @param [in] iMeanCnt		设置叠加张数
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /// @note						可在采集过程中或者采集前进行设置
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes SV_SetMeanFrameOutputEnable(System.IntPtr hDet, bool bEnable, bool bMotionDetection, int iMeanCnt);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取是否启用多帧叠加输出,是否启用运动侦测,同时设置叠加张数，即采集输出的图像为叠加后的图像
        /// @param [in] HDET			探测器句柄,由NV_CreateDetectorInstance函数创建
        /// @param [out] bEnable		是否启用多帧叠加输出
        /// @param [out] bMotionDetection 是否启用运动侦测
        /// @param [out] iMeanCnt		设置叠加张数	
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /// @note						可在采集过程中或者采集前进行设置
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes SV_GetMeanFrameOutputEnable(System.IntPtr hDet, out bool bEnable, out bool bMotionDetection, out int iMeanCnt);
        /* Calibration */

        /////////////////////////////////////////////////////////////////////////
        /// @brief						启动本底校正线程，读取配置文件进行校正，校正完成后保存本底模板文件
        /// @param [in] pCallback		本底校正完成回调函数
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /// @note						启动新线程后台工作，该函数立刻返回。线程结束时回调通知本底校正是否成功
        ///								调用该函数之前需要调用 @c NV_ResetCorrection(System.IntPtr hDet)重置校正使能
        /// @sa @c NV_CancelOffsetCal(System.IntPtr hDet) @c NV_ResetCorrection(System.IntPtr hDet)
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_RunOffsetCalThread(System.IntPtr hDet);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						取消本底校正
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /// @note						本底校正线程会被终止
        /// @sa @c NV_RunOffsetCalThread(System.IntPtr hDet)
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_CancelOffsetCal(System.IntPtr hDet);
        
	    /// @brief						加载用户保存的本底模板文件
	    /// @param [in] HDET				探测器句柄,由NV_CreateDetectorInstance函数创建
	    /// @param [in] pTemplateData		增益模板数据
	    /// @param [in] iTempSize			增益模板大小
	    /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
	    /// @note						加载模板之后，将会以加载的模板数据进行校正，之前加载的模板或者加载的本地保存的模板将会失效
	    /// @note						加载模板之后，依然需要调用NV_SetOffsetCal启用校正功能
	    /// @note						加载的模板数据必须是对应BINNING模式和增益档位，否则会加载失败
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
	    public static extern NV_StatusCodes NV_LoadOffsetTemplateData(System.IntPtr hDet, string pTemplateData, int iTempSize) ;

	    /// @brief						加载本地保存的本底模板文件
	    /// @param [in] HDET				探测器句柄,由NV_CreateDetectorInstance函数创建
	    /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
	    /// @note						加载模板之后，将会以加载的模板数据进行校正，之前加载的模板将会失效
	    /// @note						加载模板之后，依然需要调用NV_SetOffsetCal启用校正功能
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
	    public static extern NV_StatusCodes NV_LoadLocalOffsetTemplate(System.IntPtr hDet);
        /////////////////////////////////////////////////////////////////////////
        /// @brief						启动增益校正线程，读取配置文件进行校正，校正完成后保存增益模板文件
        /// @param [in] pCallback		增益校正完成回调函数
        /// @param [in] pOpenXRay		打开X光提示回调
        /// @param [in] pCloseXRay		关闭X光提示回调
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /// @note						启动新线程后台工作，该函数立刻返回。线程结束时回调通知增益校正是否成功
        ///								调用该函数之前需要调用 @c NV_ResetCorrection(System.IntPtr hDet)重置校正使能
        /// @sa @c NV_CancelGainCal(System.IntPtr hDet) @c NV_ResetCorrection(System.IntPtr hDet)
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_RunGainCalThread(System.IntPtr hDet);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						取消增益校正
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /// @note						增益校正线程会被终止
        /// @sa @c NV_RunGainCalThread(System.IntPtr hDet)
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_CancelGainCal(System.IntPtr hDet);

        /// @brief						加载用户保存的增益模板文件
        /// @param [in] HDET				探测器句柄,由NV_CreateDetectorInstance函数创建
        /// @param [in] pTemplateData		增益模板数据
        /// @param [in] iTempSize			增益模板大小
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /// @note						加载模板之后，将会以加载的模板数据进行校正，之前加载的模板或者加载的本地保存的模板将会失效
        /// @note						加载模板之后，依然需要调用NV_SetGainCal启用校正功能
        /// @note						加载的模板数据必须是对应BINNING模式和增益档位，否则会加载失败
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_LoadGainTemplateData(System.IntPtr hDet, string pTemplateData, int iTempSize);

        /// @brief						加载本地保存的增益模板文件
        /// @param [in] HDET				探测器句柄,由NV_CreateDetectorInstance函数创建
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /// @note						加载模板之后，将会以加载的模板数据进行校正，之前加载的模板将会失效
        /// @note						加载模板之后，依然需要调用NV_SetGainCal启用校正功能
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_LoadLocalGainTemplate(System.IntPtr hDet);
        /////////////////////////////////////////////////////////////////////////
        /// @brief						启动自动坏点校正线程，读取配置文件进行校正，校正完成后保存自动坏点模板文件
        /// @param [in] pCallback		自动坏点校正完成回调函数
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /// @note						启动新线程后台工作，该函数立刻返回。线程结束时回调通知自动坏点校正是否成功
        ///								调用该函数之前需要调用 @c NV_ResetCorrection(System.IntPtr hDet)重置校正使能
        /// @sa @c NV_ResetCorrection(System.IntPtr hDet)
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_RunAutoDefectCalThread(System.IntPtr hDet);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						保存手动坏点模板(System.IntPtr hDet, 坏点用非0数表示)
        /// @param [in] pixel			手动坏点模板的数据区域
        /// @param [in] width			图像宽
        /// @param [in] height			图像高
        /// @param [in] mode			Binning模式
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_SaveManDefectData(System.IntPtr hDet, ushort pixel, int width, int height, NV_BinningMode mode);

        /* ImageProcessing */

        /////////////////////////////////////////////////////////////////////////
        /// @brief						设置本底校正使能
        /// @param [in] type			校正类型
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_SetOffsetCal(System.IntPtr hDet, NV_CorrType type);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						设置增益校正使能
        /// @param [in] type			校正类型
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_SetGainCal(System.IntPtr hDet, NV_CorrType type);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						设置坏点校正使能
        /// @param [in] type			校正类型
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_SetDefectCal(System.IntPtr hDet, NV_CorrType type);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						设置水平镜像使能
        /// @param [in] type			校正类型
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_SetMirrorX(System.IntPtr hDet, NV_CorrType type);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						设置垂直镜像使能
        /// @param [in] type			校正类型
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_SetMirrorY(System.IntPtr hDet, NV_CorrType type);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						设置图像反白使能
        /// @param [in] type			校正类型
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_SetInversion(System.IntPtr hDet, NV_CorrType type);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						设置Gamma校正使能
        /// @param [in] type			校正类型
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_SetDigitalGamma(System.IntPtr hDet, NV_CorrType type);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						设置LUT校正使能
        /// @param [in] type			校正类型
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_SetDigitalLUT(System.IntPtr hDet, NV_CorrType type);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						设置图像校正完成后整体的像素灰度偏移量
        /// @param [in] imageOffset		整体的像素灰度偏移量，默认为0
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_SetImageOffset(System.IntPtr hDet, int imageOffset);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						重置校正使能
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /// @note						校正使能全部设为不使能，偏移量设为0，采图范围设为默认值
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_ResetCorrection(System.IntPtr hDet);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取本底校正使能状态
        /// @param [out] type			校正类型
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_GetOffsetCal(System.IntPtr hDet, out NV_CorrType type);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取增益校正使能状态
        /// @param [out] type			校正类型
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_GetGainCal(System.IntPtr hDet, out NV_CorrType type);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取坏点校正使能状态
        /// @param [out] type			校正类型
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_GetDefectCal(System.IntPtr hDet, out NV_CorrType type);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取水平镜像使能状态
        /// @param [out] type			校正类型
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_GetMirrorX(System.IntPtr hDet, out NV_CorrType type);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取垂直镜像使能状态
        /// @param [out] type			校正类型
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_GetMirrorY(System.IntPtr hDet, out NV_CorrType type);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取图像反白使能状态
        /// @param [out] type			校正类型
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_GetInversion(System.IntPtr hDet, out NV_CorrType type);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取Gamma校正使能状态
        /// @param [out] type			校正类型
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_GetDigitalGamma(System.IntPtr hDet, out NV_CorrType type);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取LUT校正使能状态
        /// @param [out] type			校正类型
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_GetDigitalLUT(System.IntPtr hDet, out NV_CorrType type);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取图像校正完成后整体的像素灰度偏移量
        /// @param [out] imageOffset	整体的像素灰度偏移量
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_GetImageOffset(System.IntPtr hDet, out int imageOffset);

        /* SystemStatus  */

        /////////////////////////////////////////////////////////////////////////
        /// @brief						主动获取硬件温度
        /// @param [out] temperature1	温度1
        /// @param [out] temperature2	温度2
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_GetTemperature(System.IntPtr hDet, out float temperature1, out float temperature2);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						主动获取硬件系统状态
        /// @param [out] status1		系统状态1
        /// @param [out] status2		系统状态2
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_GetSystemStatus(System.IntPtr hDet, out int status1, out int status2);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						监视硬件温度，如果发生改变则回调
        /// @param [in] pTempCallback	硬件温度改变回调函数
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_MonitorTemperature(System.IntPtr hDet);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						监视硬件系统状态，如果发生改变则回调
        /// @param [in] pStatusCallback 硬件系统状态改变回调函数
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_MonitorSystemStatus(System.IntPtr hDet);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						设置连接断开消息通知超时时间
        /// @param [in] iTimeSec		连接断开后消息通知的超时时间，单位秒
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /// @note 超时时间单位秒,范围1sec~30sec,缺省为30sec，超时时间不能够被记录
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_SetConnbreakTime(System.IntPtr hDet, int iTimeSec);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取连接断开消息通知超时时间
        /// @param [in] iTimeSec		获取到的连接断开后消息通知的超时时间，单位秒
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_GetConnbreakTime(System.IntPtr hDet, out int iTimeSec);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						监视网络连接断开，如果连接断开则回调
        /// @param [in] pCallback		网络连接断开回调函数
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /// @attention					还未实现
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_MonitorConnbreak(System.IntPtr hDet);

        /* ErrorMsg	*/

        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取详细错误信息
        /// @param [out] errorMsg		错误信息缓存区
        /// @param [in] bufflen			缓存区长度
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /// @note						如果函数接口返回错误码，用该函数获取详细错误信息
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_LastErrorMsg(System.IntPtr hDet, [In, Out] Byte[] errorMsg, uint bufflen);

        /* ParamFile */

        /////////////////////////////////////////////////////////////////////////
        /// @brief						重置探测器所有参数信息
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_ResetAllParam(System.IntPtr hDet);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						加载参数到配置文件
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_LoadParamFile(System.IntPtr hDet);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						保存参数到配置文件
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_SaveParamFile(System.IntPtr hDet);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						启动本底校正线程，读取配置文件进行校正，校正完成后保存本底模板文件
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /// @note						启动新线程后台工作，该函数立刻返回。线程结束时回调通知本底校正是否成功
        /// @note 当有温度值发生改变时，通过EVENT_CALLBACK通知用户 
        ///                    EVENT类型:NV_EVENTTYPE_AUTOOFFSETCAL
        ///                    数据：无
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_PerformOffsetCal(System.IntPtr hDet);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						初始化SDK的语言设置
        /// @param [in] lang		语言类型
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_InitLanguage(System.IntPtr hDet, ref NV_LANGUAGE lang);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取当前SDK配置的语言类型
        /// @param [in out] lang		语言类型
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_GetLanguage(System.IntPtr hDet, ref NV_LANGUAGE lang);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						设置SDK配置的语言类型
        /// @param [in] lang		语言类型
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_SetLanguage(System.IntPtr hDet, NV_LANGUAGE lang);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						设置SDK与探测器传输数据块大小
        /// @param [in] frameType		帧类型
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_SetFrameType(System.IntPtr hDet, NV_FRAME_TYPE frameType);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取SDK与探测器传输数据块大小
        /// @param [in] HDET				探测器句柄,由NV_CreateDetectorInstance函数创建
        /// @param [out] frameType			帧类型
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        [DllImport("nvDentalDet.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_GetFrameType(System.IntPtr hDet, out NV_FRAME_TYPE frameType);
    }
}
