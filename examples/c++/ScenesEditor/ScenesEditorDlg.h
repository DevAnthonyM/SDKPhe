
// ScenesEditorDlg.h : 头文件
//

#pragma once
#include "../../../inc/nvTypes.h"
#include "../../../inc/nvDentalDet.h"
#include "../../../inc/nvSceneMgrType.h"
#include "../../../inc/nvCFPDSceneMgr.h"


// 导入动态库
#ifdef _WIN64
#pragma comment(lib, "../../../lib/win64/nvDentalDet.lib")
#pragma comment(lib, "../../../lib/win64/nvCFPD_SceneMgr.lib")
#else
#pragma comment(lib, "../../../lib/win32/nvDentalDet.lib")
#pragma comment(lib, "../../../lib/win32/nvCFPD_SceneMgr.lib")
#endif

// CScenesEditorDlg 对话框
class CScenesEditorDlg : public CDialog
{
// 构造
public:
	CScenesEditorDlg(CWnd* pParent = NULL);	// 标准构造函数
	~CScenesEditorDlg();
// 对话框数据
	enum { IDD = IDD_SCENESEDITOR_DIALOG };
protected:
	// 定义图像采集回调函数
	static  void  EventCallback(void * lpCallbackData, NV_EVENTTYPE eventID, void * lpEventData);
	// 初始化图像采集
	bool InitAcq(void);
	void UpdateSceneList();
	const char * GetLangText(const char * en,const char * cn);
	void TranslateDisplayContent(void);
protected:
	CListCtrl m_listScenes;
	const SCENE_ITEM * m_pSceneItems;
	int m_iItemCnt;
	NV_LANGUAGE m_eLang;

	HDET m_hCurDet;
protected:
	virtual void DoDataExchange(CDataExchange* pDX);	// DDX/DDV 支持


// 实现
protected:
	HICON m_hIcon;

	// 生成的消息映射函数
	virtual BOOL OnInitDialog();
	afx_msg void OnPaint();
	afx_msg HCURSOR OnQueryDragIcon();
	DECLARE_MESSAGE_MAP()
public:
	afx_msg void OnBnClickedScenesetBtnclose();
	afx_msg void OnBnClickedScenesetBtnedit();
	afx_msg void OnBnClickedScenesetBtndel();
	afx_msg void OnBnClickedScenesetBtnnew();
	afx_msg void OnBnClickedScenesetBtncopy();
};
