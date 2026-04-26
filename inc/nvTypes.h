/////////////////////////////////////////////////////////////////////////
/// @file		nvTypes.h
/// @brief		此文件提供探测器SDK用到的数据结构
/// @version	V1.5.0.0
/// @author		Liliudan
/// @date		2021-11-23
/// @par		Copyright (c): Sensview Technology 成都善思微科技有限公司
/////////////////////////////////////////////////////////////////////////

#ifndef NVTYPES_H
#define NVTYPES_H
#include <vector>

/// @brief 探测器设备ID
typedef unsigned __int64 NV_DETID;
/// @brief 探测器设备句柄
typedef void * HDET;


/// @brief 探测器缺省设备ID 用于快速实现连接和采图
#undef DEFAULT_DETID
#define DEFAULT_DETID		(NV_DETID)(0xcfffffffffffffff)

/// @brief 探测器缺省设备句柄 用于快速实现连接和采图
#undef DEFAULT_HDET	
#define DEFAULT_HDET		(HDET)(0xffccccff)

/// @brief 像素坐标信息
typedef struct _PixelPos {
	int iPosX;
	int iPosY;
}SV_PixelPos;

/// @brief 采集到的图像信息
typedef struct _NV_ImageInfo {
   unsigned long			iPixelType;			///< 像素格式
   unsigned long			iSizeX;             ///< 图像宽
   unsigned long			iSizeY;             ///< 图像高
   unsigned long			iImageSize;         ///< 图像所占的字节数
   unsigned char			*pImageBuffer;		///< 图像数据指针
   unsigned long			iTimeStamp;			///< 时间戳
   unsigned long			iMissingPackets;    ///< 丢失的包数量
   unsigned long			iAnnouncedBuffers;  ///< 声明缓存区大小[暂为0]
   unsigned long			iQueuedBuffers;     ///< 队列缓存区大小[暂为0]
   unsigned long			iOffsetX;           ///< x方向偏移量[暂未设置]
   unsigned long			iOffsetY;           ///< y方向偏移量[暂未设置]
   unsigned long			iAwaitDelivery;     ///< 等待传送的帧数[暂为0]
   unsigned long			iBlockId;			///< GVSP协议的block-id
} NV_ImageInfo;

typedef struct _NV_DetectorInfo {
	char	ManufactureName[32];
	char	ModelName[32];
	char	DeviceVersion[32];
	char	ManufacturerSpecificInformation[48];
	char	SerialNumber[16];
	char	UserDefinedName[16];
}NV_DetectorInfo;

/// @brief 图像像素格式(位数)
typedef enum _NV_PixelFormat {
	NV_PF_Mono16	= 0x01100007,	///< 16位图像数据(默认值)
	NV_PF_Mono14	= 0x01100025,	///< 14位图像数据
	NV_PF_Mono12	= 0x01100005,	///< 12位图像数据
	NV_PF_Mono8		= 0x01080001	///< 8位图像数据
} NV_PixelFormat;

/// @brief 探测器版本号
typedef struct _NV_Version {
	int FirmwareVersion;	///< 探测器的应用软件版本
	int KernelVersion;		///< 探测器的系统内核版本
	int HardwareVersion;	///< 探测器的处理板版本
} NV_Version;

/// @brief 采集模式
typedef enum _NV_AcquisitionMode {
	NV_CONTINUE = 0,				///< 连续工作模式(默认值)
	NV_FALLING_EDGE_TRIGGER,	///< 下降沿触发模式
	NV_RISING_EDGE_TRIGGER,		///< 上升沿触发模式
	NV_LOW_LEVEL_TRIGGER,		///< 高电平触发模式
	NV_HIGH_LEVEL_TRIGGER,		///< 低电平触发模式
	NV_SNAP_SHOT_TRIGGER				///<快照模式
} NV_AcquisitionMode;

/// @brief 快门模式
typedef enum _NV_ShutterMode {
	NV_ROLLING_SHUTTER = 0,			///< 滚动快门(默认值)
	NV_GLOBAL_SHUTTER			///< 全局快门
} NV_ShutterMode;

/// @brief Binning模式
typedef enum _NV_BinningMode {
	NV_BINNING_1X1 = 0,				///< 1x1binning(默认值)
	NV_BINNING_2X2,					///< 2x2binning
	NV_BINNING_3X3,					///< 3x3binning
	NV_BINNING_4X4,					///< 4x4binning
	NV_BINNING_2X1,					///< 2x1binning
} NV_BinningMode;

/// @brief Sensor的增益档位
typedef enum _NV_Gain {
	NV_GAIN_01 = 0,					///< Sensor的增益档位：0.1PF
	NV_GAIN_04,					///< Sensor的增益档位：0.4PF
	NV_GAIN_07,					///< Sensor的增益档位：0.7PF(默认值)
	NV_GAIN_10					///< Sensor的增益档位：1.0PF
} NV_Gain;

typedef enum _SV_DataTransMode
{
	SV_DTMODE_CT = 0,						///< CT传输模式：在有限缓存下，尽可能保证图像完整。（在传输链路信号质量差时，帧率波动以及图像传输延迟较大，推荐单次有限张数图像采集场景）
	SV_DTMODE_XR,								///< 二维X光摄影传输模式：丢弃丢包严重的图像，保证图像采集的实时性。（在传输链路信号质量差时，帧率波动以及图像传输延迟较小，推荐实时性有要求的连续采集场景）
}SV_DATATRANS_MODE;
/*
v1.0.0.50之后的SDK不推荐使用int的类型，因为它可能会造成编码不便，在探测器更换为其他型号时可能还需要对代码进行更改。
推荐使用NV_EnumGains函数来获取探测器支持档位个数，使用NV_GetGainDesctription获取档位名称描述。
推荐使用NV_SetGainEx函数设置增益档位，使用NV_GetGainEx函数获取增益档位。
*/


/// v1.3.0.0之后的SDK不再推荐使用该类型
/*
typedef enum _NV_CorrType {
	NV_CORR_NO = 0,				///< 不应用校正使能
	NV_CORR_HARD,			///< 应用硬件校正使能
	NV_CORR_SOFT			///< 应用软件校正使能
} NV_CorrType;
*/

/// @brief 应用校正使能类型
typedef enum _NV_CorrType {
	NV_CORR_OFF = 0,		/// < 关闭校正
	NV_CORR_ON			/// < 开启校正
}NV_CorrType;

/// @brief 图像输出旋转类型
typedef enum _NV_RotateType {
	NV_ROTATE_NORMAL = 0, /// < 不旋转
	NV_ROTATE_LEFT_90DEGREE,	/// < 向左旋转90度
	NV_ROTATE_RIGHT_90DEGREE	/// < 向右旋转90度
}NV_RotateType;


/// @brief 采集速度控制模式
typedef enum _NV_AcqSpeedCtrlType{
	NV_ACQSPEED_CTRL_EXPTIME = 0,		/// < 使用积分时间控制帧率
	NV_ACQSPEED_CTRL_FPS				/// < 使用FPS控制帧率
}NV_AcqSpeedCtrlType;

// 日志存储的信息类型
typedef enum _LogMessageType
{
	LOG_MSG_INFO = 0x01,			// 普通信息
	LOG_MSG_WARNING = 0x02,			// 警告信息
	LOG_MSG_ERROR = 0x04,			// 错误信息
	LOG_MSG_DEBUG = 0x08,			// 调试信息
}LOG_MSG_TYPE;

/// @brief 硬件系统工作状态，位变量
typedef int NV_SYSTEMSTATUS;

/// @brief Api接口返回值类型定义
typedef int NV_StatusType;	
  
/// @brief Api接口返回的状态码
typedef enum _NV_StatusCodes{
	NV_SC_SUCCESS                = 0,      ///< OK      
	NV_SC_ERROR                  = -1001,  ///< Generic errorcode
	NV_SC_ERR_NOT_INITIALIZED    = -1002,
	NV_SC_ERR_NOT_IMPLEMENTED    = -1003,
	NV_SC_ERR_RESOURCE_IN_USE    = -1004,
	NV_SC_ACCESS_DENIED          = -1005,  ///< Access denied
	NV_SC_INVALID_HANDLE         = -1006,  ///< Invalid handle
	NV_SC_INVALID_ID             = -1007,  ///< Invalid ID
	NV_SC_NO_DATA                = -1008,  ///< No data
	NV_SC_INVALID_PARAMETER      = -1009,  ///< Invalid parameter
	NV_SC_FILE_IO                = -1010,  ///< File IO error
	NV_SC_TIMEOUT                = -1011,  ///< Timeout
	NV_SC_ERR_ABORT              = -1012,  /* GenTL v1.1 */
	NV_SC_INVALID_BUFFER_SIZE    = -1013,  ///< Invalid buffer size
	NV_SC_ERR_NOT_AVAILABLE      = -1014,  /* GenTL v1.2 */
	NV_SC_INVALID_ADDRESS        = -1015,  /* GenTL v1.3 */
	NV_SC_INVALID_INDEX          = -1016,  /*Invalid Index*/

	NV_SC_ERR_CUSTOM_ID          = -10000,
	NV_SC_INVALID_FILENAME       = -10001, ///< Invalid file name
	NV_SC_GC_ERROR               = -10002, ///< GenICam error. 
	NV_SC_VALIDATION_ERROR       = -10003, ///< Settings File Validation Error. 
	NV_SC_VALIDATION_WARNING     = -10004, ///< Settings File Validation Warning. 
	NV_SC_UNSUPPORTED			 = -10005,	///< unsupported function
} NV_StatusCodes;

typedef enum _NV_FRAME_TYPE
{
	MTU_1KB = 0,
	MTU_4KB,
	MTU_9KB,
	MTU_16KB,
}NV_FRAME_TYPE;

typedef enum _NV_LANGUAGE{
	NV_CHINESE = 0,
	NV_ENGLISH = 1,
}NV_LANGUAGE;

/// @brief 探测器对象
typedef struct _NV_DET
{
	NV_DETID _uDetID;	// 探测器ID
	char	ManufactureName[32];		//制造商
	char	ModelName[32];		// 模块名
	char	DeviceVersion[32];		// 设备版本
	char	SerialNumber[48];		// 设备序号
}NV_DET;

typedef enum _NV_CALLBACKTYPE
{
	NV_EVENTTYPE_ACQ = 0x00000001,  //采集图像类型回调
	NV_EVENTTYPE_MAXFRAME =0x00000002,      //采集到最大帧回调
	NV_EVENTTYPE_OFFSETCALFINISH =0x00000003,  //本地校正完成回调
	NV_EVENTTYPE_GAINCALFINISH = 0x00000004,  //增益校正完成回调
	NV_EVENTTYPE_DEFECTCALFINISH = 0x00000005,  //坏点校正完成回调
	NV_EVENTTYPE_OPENXRAY = 0x00000006,     //打开X光提示回调
	NV_EVENTTYPE_CLOSEXRAY = 0x00000007,     //关闭X光提示回调
	NV_EVENTTYPE_TEMPERATURE=0x00000008,   //硬件温度变化回调
	NV_EVENTTYPE_SYSTEMSTATUS =0x00000009,   //系统状态变化回调
	NV_EVENTTYPE_CONNBREAK = 0x0000000a,    //连接断开回调
	NV_EVENTTYPE_AUTOOFFSETCAL = 0x0000000b,  //自动本底校正回调
}NV_EVENTTYPE;

/// @note NV_EVENTTYPE_TEMPERATURE 返回的数据
typedef struct  _NV_EVENTDATA_TEMPERATURE
{
	float temperature1;	// 温度1
	float temperature2;	// 温度2
}NV_EVENTDATA_TEMPERATURE;

/// @note NV_EVENTTYPE_SYSTEMSTATUS 返回的数据
typedef struct _NV_EVENTDATA_STATUS
{
	int status1;
	int status2;
}NV_EVENTDATA_STATUS;

/// @note NV_EVENTTYPE_AUTOOFFSETCAL 返回的数据
typedef struct _NV_EVENTDATA_AUTOOFFSET_PROGRESS
{
	int total;		// 总进度
	int progress;		// 当前进度
}NV_EVENTDATA_AUTOOFFSET_PROGRESS;

/// @note NV_EVENTTYPE_OFFSETCALFINISH 
/// @note NV_EVENTTYPE_GAINCALFINISH 
/// @note NV_EVENTTYPE_DEFECTCALFINISH 
/// 返回的数据
/// @note 仅NV_EVENTTYPE_OFFSETCALFINISH， NV_EVENTTYPE_GAINCALFINISH校正成功后才会返回模板数据，请注意判断模板数据指针和模板数据大小的有效性
typedef struct _NV_EVENTDATA_CORR_RESULT
{
	bool success;		// 校准结果
	 char * pTemplateData;	//模板数据指针
	int iTempSize;	// 模板数据大小
}NV_EVENTDATA_CORR_RESULT;

/// @note NV_EVENTTYPE_OPENXRAY 返回的数据
typedef struct _NV_EVENTDATA_OPENXRAY_DATA
{
	int targetPixelValue;		// 目标灰度值
}NV_EVENTDATA_OPENXRAY_DATA;

//所有回调归纳成统一的回调函数 
/// @param lpCallbackData 回调上下文环境
/// @param eventID 回调类型 参考NV_EVENTTYPE列表
/// @param lpEventData 回调携带的数据缓冲区指针
typedef void (*NV_EVENT_CALLBACK)(void * lpCallbackData, NV_EVENTTYPE eventID, void * lpEventData); 

#endif	//NVTYPES_H