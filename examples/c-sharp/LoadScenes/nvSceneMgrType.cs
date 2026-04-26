using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Detector.Types;

namespace nvSceneMgr
{
    namespace Types
    {
        /// @brief 场景对象ID
        using NV_SCENE_ID = System.UInt64;

        /// @brief 无效的条目参数值
        public static class CConstantValue
        {
            public const System.Int64 NV_SCENEITEM_ACQCELLPARAM_INVALID_VAL = 0x0cdaadcf;
        }
        

        /// @brief  场景分类
        public enum NV_SCENE_CLASSIFY
        {
	        NV_SCENE_CLASSIFY_MEDICAL = 0x0001,		// 医疗
	        NV_SCENE_CLASSIFY_INDUSTRAL = 0x0002,	// 工业
	        NV_SCENE_CLASSIFY_CUSTOM = 0x0004		// 开发者自定义
        }

        /// @brief 场景来源
        public enum NV_SCENE_CREATOR
        {
	        NV_SCENE_CREATOR_DEFAULT = 0,
	        NV_SCENE_CREATOR_CUSTOM
        }

        /// @brief 采集模式
        public enum NV_SceneItemAcqCellType {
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
        }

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
        public unsafe struct SCENEITEM_ACQPARAM_CELL
        {
	        public bool	_bValid;				///< 有效性，表示该条是否需要进行设置
	        public System.Int64 _uParam;		///< 场景管理对象采集参数控制条目参数值
        }

        /// @brief  采集控制参数
        public unsafe struct SCENEITEM_ACQPARAM
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = (int)NV_SceneItemAcqCellType.NV_SCENEITEM_TOTAL)]
            public  SCENEITEM_ACQPARAM_CELL[] _stCells;
   
        }

        /// @brief  图像处理参数
        /// 将在下一版更新时增加此项功能
        public unsafe struct SCENEITEM_IMGPROCPARAM
        {
	        ///< 处理算法
	        ///< 算法参数保留
        }

        /// @brief  场景对象
        public unsafe struct SCENE_ITEM
        {
	        public NV_SCENE_ID _iSceneID;					///< 场景ID
                                                                ///
	        public NV_SCENE_CREATOR _cSceneCreator;			///< 场景来源

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]///
	        public Byte[] _arrName;						///< 场景名称
                                                                ///
	        public NV_SCENE_CLASSIFY _cClassify;				///< 场景分类
                                                                ///
	        public SCENEITEM_ACQPARAM _stAcqParam;				///< 采集参数
        }
    }
}
