#ifndef NV_DTDI_TYPES_H
#define NV_DTDI_TYPES_H

/////////////////////////////////////////////////////////////////////////
/// @file		nvDTDITypes.h
/// @brief		此文件提供探测器SDK DTDI功能用到的数据结构
/// @version		V1.0.1.0
/// @author		Liliudan
/// @date		2020-06-30
/// @par		Copyright (c): Sensview Technology 成都善思微科技有限公司
/////////////////////////////////////////////////////////////////////////

typedef void * HDET;
typedef void * HDTDICONV;
typedef int NV_StatusType;
struct _NV_ImageInfo;
enum _NV_CorrType;

/// @brief DTDI工作模式
typedef enum _NV_DTDIWorkMode {
	NV_DTDI_ONESHOT = 0,				///< 单次TDI模式(默认值)
	NV_DTDI_CONTINUE,					///< 连续工作模式（输出拼接后的完整图像，以固定帧率30刷新，调用者直接用于显示）
	NV_DTDI_CUSTOMCOMBINE				///< 自定义连接模式（输出TDI原始图像，需由调用者自行拼接）
} NV_DTDIWorkMode;

/// @brief DTDI扫描方向
typedef enum _NV_DTDIMotionDirection{
	NV_DTDI_DIRECTION_POSITIVE = 0,				/// <正向，即待扫描物体从探测器第1行向第n行的运动的方向(默认值)
	NV_DTDI_DIRECTION_NEGATIVE						/// <负向，即待扫描物体从探测器第n行向第一行的运动的方向
}NV_DTDIMotionDirection;

/// @brief DTDI图像输出模式
typedef enum _NV_DTDIImageMode{
	NV_DTDI_IMAGEMODE_NORMAL = 0,				/// <正常(默认值)
	NV_DTDI_IMAGEMODE_MIRROR,					/// <镜像（预留）
	NV_DTDI_ROTATE_90_DEGREE_NORMAL,			/// <旋转90度
	NV_DTDI_ROTATE_90_DEGREE_MIRROR,			/// <旋转90度
}NV_DTDIImageMode;

typedef enum _NV_DTDI_CALLBACKTYPE
{
	NV_DTDI_EVENTTYPE_ACQ = 0x00000001,  //DTDI图像类型回调
	NV_DTDI_EVENTTYPE_FPNCALFINISH = 0x00000002,	// DTDI校正完成通知
}NV_DTDI_EVENTTYPE;

//所有回调归纳成统一的回调函数 
/// @param lpCallbackData 回调上下文环境
/// @param eventID 回调类型 参考NV_EVENTTYPE列表
/// @param lpEventData 回调携带的数据缓冲区指针
typedef void (*NV_DTDI_EVENT_CALLBACK)(void * lpCallbackData, NV_DTDI_EVENTTYPE eventID, void * lpEventData);	

#endif