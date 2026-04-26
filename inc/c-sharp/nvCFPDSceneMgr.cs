using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Detector.Types;
using nvSceneMgr.Types;

namespace nvSceneMgr
{
    /// @brief 场景对象ID
    using NV_SCENE_ID = System.UInt64;

    public static class nvSceneMgrSDK
    {
        /////////////////////////////////////////////////////////////////////////
        /// @brief						根据过滤条件枚举场景(包括缺省和自定义存储）
        /// @param [in] iClassify			分类类型，根据类型过滤场景，支持或操作
        /// @param [in out] hItems			返回的所有场景的头指针
        /// @param [in out] iCnt			返回的场景的总数
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /// @note						该函数让用户获取所有的场景列表，当增加或删除后建议使用此函数更新场景列表
        /////////////////////////////////////////////////////////////////////////
        [DllImport("nvCFPD_SceneMgr.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_SCENEMGR_EnumAllScenes(int iClassify, out System.IntPtr hItems, out int iCnt);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						加载场景
        /// @param [in out] iSceneID		场景对象ID
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /// @note						该函数让用户加载一个指定的场景
        /////////////////////////////////////////////////////////////////////////
        [DllImport("nvCFPD_SceneMgr.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_SCENEMGR_LoadScene(System.IntPtr hDet, NV_SCENE_ID iSceneID);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						修改场景
        /// @param [in] iSceneID			场景对象ID
        /// @param [in] pItemsInfo			场景对象信息
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /// @note						该函数让用户修改一个指定的场景，只能够修改自定义场景
        /////////////////////////////////////////////////////////////////////////
        [DllImport("nvCFPD_SceneMgr.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_SCENEMGR_ModifyScene(System.IntPtr hDet, NV_SCENE_ID iSceneID, System.IntPtr pItemsInfo);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						删除场景
        /// @param [in out] iSceneID		场景对象ID
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /// @note						该函数让用户删除一个指定的场景，只能够删除自定义场景
        /////////////////////////////////////////////////////////////////////////
        [DllImport("nvCFPD_SceneMgr.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_SCENEMGR_DeleteScene(System.IntPtr hDet, NV_SCENE_ID iSceneID);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						从已有场景中拷贝一个场景，并返回拷贝后的场景id和信息
        /// @param [in] iSrcSceneID		指定的场景ID
        /// @param [in] iObjSceneID		返回的拷贝后的场景ID
        /// @param [in] pItemsInfo			返回的拷贝后的场景对象信息
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /// @note						该函数让用户加载一个指定的场景
        /////////////////////////////////////////////////////////////////////////
        [DllImport("nvCFPD_SceneMgr.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_SCENEMGR_CopyFromExistScene(System.IntPtr hDet, NV_SCENE_ID iSrcSceneID, out NV_SCENE_ID iObjSceneID);

        /////////////////////////////////////////////////////////////////////////
        /// @brief						自定义信息保存一个场景，并返回场景ID
        /// @param [in out] iSceneID		返回的所有场景的头指针
        /// @retval	NV_StatusCodes		返回状态码，若成功则返回NV_SC_SUCCESS
        /// @note						该函数让用户保存一个自定义的场景
        /////////////////////////////////////////////////////////////////////////
        [DllImport("nvCFPD_SceneMgr.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern NV_StatusCodes NV_SCENEMGR_SaveScene(System.IntPtr hDet, System.IntPtr pItemInfo, out NV_SCENE_ID iSceneID);
    }
}