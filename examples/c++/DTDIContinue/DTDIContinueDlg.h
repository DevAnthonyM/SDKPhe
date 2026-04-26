
// QuickAcqDlg.h : 头文件
//

#pragma once
#include "afxwin.h"
#include "../../../inc/nvTypes.h"
#include "../../../inc/nvDentalDet.h"
#include "../../../inc/nvDTDITypes.h"
#include "../../../inc/nvCFPDDTDI.h"
#include "WindowWidthAndLevel.h"
#include <vector>
#include <mutex>
using namespace std;

// 导入动态库
#ifdef _WIN64
	#pragma comment(lib, "../../../lib/win64/nvDentalDet.lib")
	#pragma comment(lib, "../../../lib/win64/nvCFPD_DTDI.lib")
#else
	#pragma comment(lib, "../../../lib/win32/nvDentalDet.lib")
	#pragma comment(lib, "../../../lib/win32/nvCFPD_DTDI.lib")
#endif

using namespace std;

// CAcqParamSettingDlg 对话框
class CDTDIContinueDlg : public CDialogEx
{
// 构造
public:
	CDTDIContinueDlg(CWnd* pParent = NULL);	// 标准构造函数

// 对话框数据
	enum { IDD = IDD_DTDICONTINUE_DIALOG };

	protected:
	virtual void DoDataExchange(CDataExchange* pDX);	// DDX/DDV 支持
public:
	// 定义DTDI图像采集回调函数
	static void DTDIEventCallback(void * lpCallbackData, NV_DTDI_EVENTTYPE eventID, void * lpEventData);
	// 定义图像采集回调函数
	static  void  EventCallback(void * lpCallbackData, NV_EVENTTYPE eventID, void * lpEventData);
	// 显示图像数据
	void DisplayImage(const NV_ImageInfo * pImageInfo);
	// 显示图像数据
	void UpdateImage(const NV_ImageInfo * pImageInfo);
	// 初始化图像采集
	bool InitAcq(void);
	// 初始化参数列表
	bool InitParamList(void);
	// 开始采集
	bool StartAcq(void);
	// 停止采集
	bool StopAcq(void);
	// 关闭系统
	bool CloseAcq(void);
// 实现
protected:
	HICON m_hIcon;
	HDC m_hWndDC;
	CRect m_rectDV;
	vector<BYTE> m_vPixel;
	BITMAPINFO * m_pBmpInfo;

	int m_iFrameCnt;
	float m_dFps;

	HDET m_hCurDet;

	HDTDICONV m_hDTDIConv;

	// 生成的消息映射函数
	virtual BOOL OnInitDialog();
	virtual BOOL OnDestroy();
	afx_msg void OnPaint();
	afx_msg HCURSOR OnQueryDragIcon();
	afx_msg LRESULT OnUpdateFrameCntAndFPS(WPARAM wParam, LPARAM lParam);
	DECLARE_MESSAGE_MAP()
public:
	CStatic m_imgDisp;
	CEdit m_editFrameCnt;
	CEdit m_editFPS;

	CEdit m_editExpectSize;
	CComboBox m_cmbMotionDirect;
	CEdit m_editMotionStep;
	CComboBox m_cmbImageMode;

	afx_msg void OnBnClickedBtnstart();
	afx_msg void OnBnClickedBtnstop();
	afx_msg void OnBnClickedBtnexit();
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
