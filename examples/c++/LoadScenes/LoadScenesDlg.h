
// QuickAcqDlg.h : 头文件
//

#pragma once
#include "afxwin.h"
#include "../../../inc/nvTypes.h"
#include "../../../inc/nvDentalDet.h"
#include "../../../inc/nvSceneMgrType.h"
#include "../../../inc/nvCFPDSceneMgr.h"
#include "WindowWidthAndLevel.h"
#include <vector>
#include <mutex>
using namespace std;


// 导入动态库
#ifdef _WIN64
	#pragma comment(lib, "../../../lib/win64/nvDentalDet.lib")
	#pragma comment(lib, "../../../lib/win64/nvCFPD_SceneMgr.lib")
#else
	#pragma comment(lib, "../../../lib/win32/nvDentalDet.lib")
	#pragma comment(lib, "../../../lib/win32/nvCFPD_SceneMgr.lib")
#endif

using namespace std;

// CAdvanceAcqDlg 对话框
class CLoadScenesDlg : public CDialogEx
{
// 构造
public:
	CLoadScenesDlg(CWnd* pParent = NULL);	// 标准构造函数

// 对话框数据
	enum { IDD = IDD_LOADSCENES_DIALOG };

	protected:
	virtual void DoDataExchange(CDataExchange* pDX);	// DDX/DDV 支持
public:
	static void  EventCallback(void * lpCallbackData, NV_EVENTTYPE eventID, void * lpEventData);
	// 图像处理线程
	static DWORD OnImageProcessThread(LPVOID param);
	// 定义达到最大采集帧数回调处理函数
	static void  AcqMaxFrame();
private:
	// 定义温度处理函数
	void TemperatureCallback(float temperature1, float temperature2);
	// 显示图像数据
	void DisplayImage(const NV_ImageInfo * pImageInfo);
	// 显示图像数据
	void UpdateImage(const NV_ImageInfo * pImageInfo);
	// 初始化图像采集
	bool InitAcq(void);
	// 初始化可配置参数
	bool InitAcqParamList(void);
	// 初始化显示区域
	bool InitDisplayArea(void);
	// 复位显示数据
	void ResetDisplay(void);
	// 开始采集
	bool StartAcq(void);
	// 停止采集
	bool StopAcq(void);
	// 打开系统
	bool OpenDetector(void);
	// 关闭系统
	bool CloseDetector(void);
	// 消息提示
	void MessageTips(const char * pStrCustomTips = nullptr);
	// 更新ROI区域显示
	void UpdateROIParam(void);
// 实现
protected:
	HICON m_hIcon;
	HDC m_hWndDC;
	CRect m_rectDV;
	vector<BYTE> m_vPixel;
	BITMAPINFO * m_pBmpInfo;
	/////////////////////////////////////////////
	CComboBox m_cmbAcqMode;
	CComboBox m_cmbBinningMode;
	CComboBox m_cmbGainMode;
	CComboBox m_cmbSceneList;
	CEdit m_editExpTime;
	CEdit m_editOffsetX;
	CEdit m_editOffsetY;
	CEdit m_editWidth;
	CEdit m_editHeight;

	CEdit m_editFrameCnt;
	CEdit m_editFPS;
	CEdit m_editSeriesNo;
	CEdit m_editSensorWidth;
	CEdit m_editSensorHeight;
	CEdit m_editTemp1;
	CEdit m_editTemp2;
	int m_iFrameCnt;
	double m_dFps;

	HDET m_hCurDet;

	SCENE_ITEM * m_pSceneItems;
	int m_iItemCnt;

	CCriticalSection m_dataProtect;
protected:
	// 生成的消息映射函数
	virtual BOOL OnInitDialog();
	virtual BOOL OnDestroy();
	afx_msg void OnPaint();
	afx_msg HCURSOR OnQueryDragIcon();
	afx_msg LRESULT OnUpdateFrameCntAndFPS(WPARAM wParam, LPARAM lParam);
	DECLARE_MESSAGE_MAP()
public:
	CStatic m_imgDisp;
	afx_msg void OnBnClickedBtnstart();
	afx_msg void OnBnClickedBtnstop();
	afx_msg void OnBnClickedBtnexit();
	afx_msg void OnCmbBinningSelChange();
	afx_msg void OnBnClickedBtnAppscene();
	afx_msg void OnBnClickedBtnAutowl();
	afx_msg void OnNMCustomdrawSliderWidth(NMHDR *pNMHDR, LRESULT *pResult);
	afx_msg void OnNMCustomdrawSliderLevel(NMHDR *pNMHDR, LRESULT *pResult);
protected:
	std::mutex m_mutex;
	NV_ImageInfo m_stCurImage;
	vector<unsigned short> m_vImageBuffer;
	CWindowWidthAndLevel m_stWWLCal;
	CButton m_BtnAutoWL;
	CSliderCtrl m_SliderWindowWidth;
	CSliderCtrl m_SliderWindowLevel;
};
