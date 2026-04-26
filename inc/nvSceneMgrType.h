#ifndef NV_SCENEMGR_TYPE_H
#define NV_SCENEMGR_TYPE_H

/////////////////////////////////////////////////////////////////////////
/// @file		nvSceneMgrType.h
/// @brief		此文件提供探测器SDK 场景管理的数据结构
/// @version	 V1.0.1.0
/// @author		Liliudan
/// @date		2020-06-30
/// @par		Copyright (c): Sensview Technology 成都善思微科技有限公司
/////////////////////////////////////////////////////////////////////////

#include "nvTypes.h"

/// @brief 场景对象ID
typedef unsigned __int64 NV_SCENE_ID;

/// @brief 无效的条目参数值

#undef NV_SCENEITEM_ACQCELLPARAM_INVALID_VAL
#define NV_SCENEITEM_ACQCELLPARAM_INVALID_VAL		(0xfcdaadcf)

/// @brief  场景分类
typedef enum _NV_SCENE_CLASSIFY
{
	NV_SCENE_CLASSIFY_MEDICAL = 0x0001,		// 医疗
	NV_SCENE_CLASSIFY_INDUSTRAL = 0x0002,	// 工业
	NV_SCENE_CLASSIFY_CUSTOM = 0x0004		// 开发者自定义
}NV_SCENE_CLASSIFY;

/// @brief 场景来源
typedef enum _NV_SCENE_CREATOR
{
	NV_SCENE_CREATOR_DEFAULT = 0,
	NV_SCENE_CREATOR_CUSTOM
}NV_SCENE_CREATOR;

/// @brief 采集模式
typedef enum _NV_SceneItemAcqCellType {
	NV_SCENEITEM_ACQCELL_ACQMODE = 0,			///< 采集模式
	NV_SCENEITEM_ACQCELL_SHUTTMODE,				///< 快门模式
	NV_SCENEITEM_ACQCELL_BINNINGMODE,			///< binning模式
	NV_SCENEITEM_ACQCELL_GAIN,					///< 增益档位
	NV_SCENEITEM_ACQCELL_ROIOFFSETX,			///< ROI X偏置
	NV_SCENEITEM_ACQCELL_ROIOFFSETY,			///< ROI	Y偏置
	NV_SCENEITEM_ACQCELL_ROIWIDTH,				///< ROI 宽度
	NV_SCENEITEM_ACQCELL_ROIHEIGHT,				///< ROI 高度
	NV_SCENEITEM_ACQCELL_MAXFRAME,				///< 最大采集帧率
	NV_SCENEITEM_ACQCELL_ACQSPEED_CTRLMODE,		///< 采集速度控制模式，积分时间控制或帧率控制
	NV_SCENEITEM_ACQCELL_ACQSPEED_CTRLPARAM,		///< 采集速度控制参数，积分时间或帧率
	NV_SCENEITEM_ACQCELL_OFFSET_CORRECT,		///< 是否启用暗场模板
	NV_SCENEITEM_ACQCELL_GAIN_CORRECT,			///< 是否启用亮场模板
	NV_SCENEITEM_ACQCELL_DEFECT_CORRECT,		///< 是否启用坏点模板
	NV_SCENEITEM_ACQCELL_DIGITALGAIN,			///< 数字增益
	NV_SCENEITEM_TOTAL
} NV_SceneItemAcqCellType;

//   note 参数范围
//   采集模式 0:Continue 1:Falling Edge Trigger 2:Snapshot Trigger
// 	快门模式 0:Rolling Shutter 1:Global Shutter
// 	Binning模式 0:Binning 1x1 1:Binning 2x2
// 	增益档位 参数范围是 0~3. 0:Gain4(最大增益档位， 最小动态范围) 1:Gain3 2:Gain2 3:Gain1(最小增益档位， 最大动态范围）
// 	ROI X偏置 参数范围是0~最大图像宽度
// 	ROI Y偏置 参数范围是0~最大图像高度
// 	ROI 宽度 参数范围是0~最大图像宽度
// 	ROI 高度 参数范围是0~最大图像高度
// 	最大采集帧数 参数范围是0~10000.如果设置为0，表示不限制
// 	采集速度控制模式 0:通过曝光时间进行控制 1:通过FPS进行控制
// 	采集速度控制参数 如果控制模式设置为0，参数为曝光时间,它的单位是0.1ms 如果控制模式设置为1,参数为FPS
// 	暗场校正 0:关闭 1:开启"
// 	亮场校正 0:关闭 1:开启"
// 	坏点校正 0:关闭 1:开启"


/// @brief	采集控制参数成员
typedef struct tagSceneItemAcqParamCell
{
	bool		_bValid;				///< 有效性，表示该条是否需要进行设置
	__int64 _uParam;		///< 场景管理对象采集参数控制条目参数值
}SCENEITEM_ACQPARAM_CELL;

/// @brief  采集控制参数
typedef struct tagSceneItemAcqParam
{
	SCENEITEM_ACQPARAM_CELL  _stCells[NV_SCENEITEM_TOTAL];
}SCENEITEM_ACQPARAM;

/// @brief  图像处理参数
/// 将在下一版更新时增加此项功能
typedef struct tagSceneItemImgProcessParam
{
	///< 处理算法
	///< 算法参数保留
}SCENEITEM_IMGPROCPARAM;

/// @brief  场景对象
typedef struct tagSceneItem
{
	NV_SCENE_ID _iSceneID;						///< 场景ID
	NV_SCENE_CREATOR _cSceneCreator;			///< 场景来源
	char _arrName[64];							///< 场景名称
	NV_SCENE_CLASSIFY _cClassify;				///< 场景分类
	SCENEITEM_ACQPARAM _stAcqParam;				///< 采集参数
}SCENE_ITEM;


#endif //NV_SCENEMGR_TYPE_H