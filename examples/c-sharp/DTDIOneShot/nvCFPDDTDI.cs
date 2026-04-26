using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Detector.Types;
using nvDTDI.Types;

/////////////////////////////////////////////////////////////////////////
/// @file		nvCFPDDTDI.cs
/// @brief		此文件提供探测器SDK DTDI功能的接口函数，接口函数需要配合SDK的标准函数进行使用，不可独立使用
/// @version	 V1.0.0.0
/// @author		Liliudan
/// @date		2020-06-30
/// @par		Copyright (c): Sensview Technology 成都善思微科技有限公司
/////////////////////////////////////////////////////////////////////////

namespace nvDTDI
{
     public static class nvDTDISDK
     {
         /////////////////////////////////////////////////////////////////////////
         /// @brief						创建一个DTDI转换器
         /// @param [in] HDET				探测器操作句柄 
        /// @param [in out] HDTDICONV			创建成功后返回的转换器句柄 
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /// @note						该函数用户创建一个DTDI转换器，当转换器不再使用时必须调用 @c NV_DTDI_DestroyConventer()
        /// @sa @c NV_DTDI_DestroyConventer()
        /////////////////////////////////////////////////////////////////////////
        [DllImport("nvCFPD_DTDI.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
         public static extern NV_StatusCodes NV_DTDI_CreateConverter(System.IntPtr hDet, out System.IntPtr hConv);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						销毁一个DTDI转换器
        /// @param [in] hConv			转换器句柄
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /// @sa @c NV_DTDI_CreateConventer()
        /////////////////////////////////////////////////////////////////////////
        [DllImport("nvCFPD_DTDI.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_DTDI_DestroyConverter(System.IntPtr hConv);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						设置DTDI转换器物体运动方向
        /// @param [in] hConv			转换器句柄
        /// @param [in] eMotionDirection			待扫描物体运动方向
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /////////////////////////////////////////////////////////////////////////
         [DllImport("nvCFPD_DTDI.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_DTDI_SetMotionDirection(System.IntPtr hConv, NV_DTDIMotionDirection eMotionDirection);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取DTDI转换器物体运动方向
        /// @param [in] hConv			转换器句柄
        /// @param [in] eMotionDirection			待扫描物体运动方向存储空间指针
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /////////////////////////////////////////////////////////////////////////
         [DllImport("nvCFPD_DTDI.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
         public static extern NV_StatusCodes NV_DTDI_GetMotionDirection(System.IntPtr hConv, out NV_DTDIMotionDirection eMotionDirection);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						设置DTDI转换器工作模式
        /// @param [in] hConv			转换器句柄
        /// @param [in] eWorkMode			工作模式
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /////////////////////////////////////////////////////////////////////////
         [DllImport("nvCFPD_DTDI.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
         public static extern NV_StatusCodes NV_DTDI_SetWorkMode(System.IntPtr hConv, NV_DTDIWorkMode eWorkMode);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取DTDI转换器工作模式
        /// @param [in] hConv			转换器句柄
        /// @param [in] eWorkMode			工作模式指针
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /////////////////////////////////////////////////////////////////////////
         [DllImport("nvCFPD_DTDI.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
         public static extern NV_StatusCodes NV_DTDI_GetWorkMode(System.IntPtr hConv, out NV_DTDIWorkMode eWorkMode);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						设置DTDI转换器图像模式
        /// @param [in] hConv			转换器句柄
        /// @param [in] eWorkMode			图像模式
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /////////////////////////////////////////////////////////////////////////
         [DllImport("nvCFPD_DTDI.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
         public static extern NV_StatusCodes NV_DTDI_SetImageMode(System.IntPtr hConv, NV_DTDIImageMode eImageMode);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取DTDI转换器图像模式
        /// @param [in] hConv			转换器句柄
        /// @param [out] eWorkMode			图像模式
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /////////////////////////////////////////////////////////////////////////
         [DllImport("nvCFPD_DTDI.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
         public static extern NV_StatusCodes NV_DTDI_GetImageMode(System.IntPtr hConv, out NV_DTDIImageMode eImageMode);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						设置每次触发移动的步长，单位mm
        /// @param [in] hConv			转换器句柄
        /// @param [in] fStepmm			每次触发移动步长单位mm
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /////////////////////////////////////////////////////////////////////////
         [DllImport("nvCFPD_DTDI.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
         public static extern NV_StatusCodes NV_DTDI_SetMotionStep(System.IntPtr hConv, float fStepmm);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取每次触发移动的步长，单位mm
        /// @param [in] hConv			转换器句柄
        /// @param [in] fStepmm			每次触发移动步长缓冲区指针
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /////////////////////////////////////////////////////////////////////////
         [DllImport("nvCFPD_DTDI.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
         public static extern NV_StatusCodes NV_DTDI_GetMotionStep(System.IntPtr hConv, out float fStepmm);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						设置期待的拼接图像尺寸
        /// @param [in] hConv			转换器句柄
        /// @param [in] iSize			期待的拼接图像尺寸
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /// @note		该函数仅适用于连续模式，图像拼接大小描述的方向与探测器扫描方向一致
        /////////////////////////////////////////////////////////////////////////
         [DllImport("nvCFPD_DTDI.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
         public static extern NV_StatusCodes NV_DTDI_SetExpectCombineSize(System.IntPtr hConv, int iSize);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取期待的拼接图像尺寸
        /// @param [in] hConv			转换器句柄
        /// @param [in] iSize			期待的拼接图像尺寸缓冲区指针
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /// @note		该函数仅适用于连续模式，图像拼接大小描述的方向与探测器扫描方向一致
        /////////////////////////////////////////////////////////////////////////
         [DllImport("nvCFPD_DTDI.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
         public static extern NV_StatusCodes NV_DTDI_GetExpectCombineSize(System.IntPtr hConv, out int iSize);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						设置DTDI转换器回调函数及调用对象
        /// @param [in] hConv			转换器句柄
        /// @param [in] pCallback			回调函数指针
        /// @param [in] pCallbackData			回调函数调用对象
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /////////////////////////////////////////////////////////////////////////
         [DllImport("nvCFPD_DTDI.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
         public static extern NV_StatusCodes NV_DTDI_SetDTDIConvCallback(System.IntPtr hConv, nvDTDIEventCallbackHandler pCallback, System.IntPtr context);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						开始进行DTDI转换
        /// @param [in] hConv			转换器句柄
        /// @param [in] pMode			每次触发移动步长单位mm
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /////////////////////////////////////////////////////////////////////////
         [DllImport("nvCFPD_DTDI.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
         public static extern NV_StatusCodes NV_DTDI_ConvertStart(System.IntPtr hConv);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						停止进行DTDI转换
        /// @param [in] hConv			转换器句柄
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /////////////////////////////////////////////////////////////////////////
         [DllImport("nvCFPD_DTDI.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
         public static extern NV_StatusCodes NV_DTDI_ConvertStop(System.IntPtr hConv);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						输入原始图像数据
        /// @param [in] hConv			转换器句柄
        /// @param [in] pImg			图像数据指针
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /////////////////////////////////////////////////////////////////////////
         [DllImport("nvCFPD_DTDI.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
         public static extern NV_StatusCodes NV_DTDI_InputRawData(System.IntPtr hConv, [In] ref NV_ImageInfo pImg);

         /////////////////////////////////////////////////////////////////////////
        /// @brief						开始FPN校准
        /// @param [in] hConv			转换器句柄
        /// @param [in] pCallback			回调函数指针
        /// @param [in] pCallbackData			函数调用对象
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS

        /////////////////////////////////////////////////////////////////////////
         [DllImport("nvCFPD_DTDI.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
         public static extern NV_StatusCodes NV_DTDI_RunFPNCalThread(System.IntPtr hConv);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						取消FPN校准
        /// @param [in] hConv			转换器句柄
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /////////////////////////////////////////////////////////////////////////
         [DllImport("nvCFPD_DTDI.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
         public static extern NV_StatusCodes NV_DTDI_CancelFPNCal(System.IntPtr hConv);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						设置FPN校正使能
        /// @param [in] hConv			转换器句柄
        /// @param [in] type			校正类型
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /////////////////////////////////////////////////////////////////////////
         [DllImport("nvCFPD_DTDI.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
         public static extern NV_StatusCodes NV_DTDI_SetFPNCal(System.IntPtr hConv, NV_CorrType type);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						获取FPN校正使能
        /// @param [in] hConv			转换器句柄
        /// @param [in] type			校正类型
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /////////////////////////////////////////////////////////////////////////
         [DllImport("nvCFPD_DTDI.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
         public static extern NV_StatusCodes NV_DTDI_GetFPNCal(System.IntPtr hConv, ref NV_CorrType type);
     }
}

