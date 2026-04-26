#ifndef NV_IMGPROCESS_TYPE_H
#define NV_IMGPROCESS_TYPE_H

#include "nvTypes.h"

/// @brief  图像处理队列句柄
typedef void * HIMGPQUEUE;
/// @brief  处理算法句柄
typedef void * HIMGPALGO;

/// @brief  返回值状态，见基础库中的nvTypes.h
typedef int NV_StatusType;

/// @brief  图像数据
struct _NV_ImageInfo;

#define MAX_GREY				(65535)
#define MAX_GREY_VALCNT		(65536)
#define MAX_GREY_SEG			(65536)
//(32768)

// 直方图
typedef struct tagSVHistogram
{
	unsigned long		_iBlockId;			///< block-id
	int 				_iMinGray;           ///< 直方图最小灰度
	int				_iMaxGray;			///< 直方图最大灰度
	double *			_pBuffer;			///< 归一化直方图数据0.0~1.0
	double *			_pCtrlCurve;			///< 控制曲线	0.0~1.0
	unsigned long		_iDataLen;			///< 数据长度
	float			_pCtrlPt4_1;			///<直方图1/4位置控制点
	float			_pCtrlPt4_2;			///<直方图2/4位置控制点
	float			_pCtrlPt4_3;			///<直方图3/4位置控制点
}_SV_HISTOGRAM;

/// @brief  处理算法类型
typedef enum enumProcessAlgoType
{
	E_PROCESSALGO_NULL = 0,
	E_PROCESSALGO_GAUSSAVG,				// 高斯平均
	E_PROCESSALGO_EDGE_ENHANCEMENT,			// 边缘增强
	E_PROCESSALGO_HISTOGRAM_EQUALIZATION,	// 直方图均衡
	E_PROCESSALGO_WWANDWL					// 窗宽窗位调节
}PROCESS_ALGO_TYPE;

//////////////////////////////////////////////////////////////////////////////////
/// @brief  高斯平均算法相关参数
//////////////////////////////////////////////////////////////////////////////////

// 高斯平均算法支持的参数类型
typedef enum enumGAAlgoParamType
{
	E_GA_PARAMTYPE_IMGCNT = 0,			// 平均张数
	E_GA_PARAMTYPE_CALTYPE				// 叠加方式
}GA_ALGO_PARAMTYPE;

typedef enum enumGACalType
{
	E_GA_CALTYPE_AVG = 0,		// 灰度平均
	E_GA_CALTYPE_SUM			// 灰度累积求和
}GA_CALTYPE;

// 平均张数参数结构（默认10张）
typedef struct tagGAImgCntParam
{
	int _iImgCnt;
}GA_IMGCNT_PARAM;

// 计算方法参数结构（默认为灰度平均）
typedef struct tagGACalTypeParam
{
	GA_CALTYPE _eType;
}GA_CALTYPE_PARAM;

//////////////////////////////////////////////////////////////////////////////////
/// @brief 边缘增强算法相关参数
//////////////////////////////////////////////////////////////////////////////////

// 边缘增强算法支持的参数类型
typedef enum enumEEAlgoParamType
{
	E_EE_PARAMTYPE_COEF = 0,			// 系数
	E_EE_PARAMTYPE_FILTEROPERATOR,		// 滤波算子
};

// 边缘增强算法系数参数
typedef struct tagEECoefParam
{
	float _fSharpen;		// 定点化增强系数0.5~1.5 （默认1.5）
	float _fThreshold;	// 高频分量阈值1~64.0（默认15）
}EE_COEF_PARAM;

typedef enum enumEEFilterOprType
{
	E_FILTEROPRTYPE_GAUSS_1,		// 高斯算子[{1, 2, 1}, {2, 4, 2}, {1, 2, 1}]
	E_FILTEROPRTYPE_GAUSS_2,		// 高斯算子[{6, 43, 6}, {43, 317, 43}, {6, 43, 6}]
}EE_FILTEROPR_TYPE;

typedef struct tagEEFilterOperParam
{
	EE_FILTEROPR_TYPE _eFilterType;
}EE_FILTEROPR_PARAM;

//////////////////////////////////////////////////////////////////////////////////
/// @brief  直方图均衡算法相关参数
//////////////////////////////////////////////////////////////////////////////////

// 直方图均衡算法支持的参数类型
typedef enum enumHEAlgoParamType
{
	E_HE_PARAMTYPE_GRAYCTRLPT = 0,		// 灰度映射曲线控制点
	E_HE_PARAMTYPE_ROI,				// 直方图取值ROI区域
	E_HE_PARAMTYPE_FUNC_EN				// 功能使能
}HE_ALGO_PARAMTYPE;

// 频率曲线控制点 分别为1/4 2/4 3/4 位置共三个点，范围0.0~1.0（默认1/4点：0.25, 2/4点:0.5, 3/4点:0.75）
typedef struct tagHERateCtrlPtParam
{
	float _fRateCtrlPt4_1;
	float _fRateCtrlPt4_2;
	float _fRateCtrlPt4_3;
}HE_RATECTRLPT_PARAM;

// 直方图图像区域（默认全图）
typedef struct tagHEROIParam
{
	short _iLeft;
	short _iTop;
	short _iRight;
	short _iBottom;
}HE_ROI_PARAM;

// 直方图均衡功能控制（默认均使能）0：关闭 1：开启
typedef struct tagHEFuncEnable
{
	unsigned char _cHEEn;					// 直方图均衡使能
	unsigned char _cHistogramOutputEn;		// 直方图输出使能
}HE_OUTPUT_EN_PARAM;

//////////////////////////////////////////////////////////////////////////////////
/// @brief  窗宽窗位调节算法相关参数
//////////////////////////////////////////////////////////////////////////////////

// 窗宽窗位调节支持的参数类型
typedef enum enumWWWLAlgoParamType
{
	E_WWWL_PARAMTYPE_WWWL = 0,			// 窗宽窗位
}WWWL_ALGO_PARAMTYPE;



#endif //NV_IMGPROCESS_TYPE_H