
// QuickAcqDlg.h : 头文件
//

#pragma once
#include "afxwin.h"
#include "../../../inc/nvTypes.h"
#include "../../../inc/nvDentalDet.h"
#include "WindowWidthAndLevel.h"
#include <vector>
#include <mutex>
using namespace std;

// 导入动态库
#ifdef _WIN64
	#pragma comment(lib, "../../../lib/win64/nvDentalDet.lib")
#else
	#pragma comment(lib, "../../../lib/win32/nvDentalDet.lib")
#endif

using namespace std;

// CAcqParamSettingDlg 对话框
class CEnableImagePreProcessDlg : public CDialogEx
{
// 构造
public:
	CEnableImagePreProcessDlg(CWnd* pParent = NULL);	// 标准构造函数

// 对话框数据
	enum { IDD = IDD_ENABLEIMAGEPREPROCESS_DIALOG };

	protected:
	virtual void DoDataExchange(CDataExchange* pDX);	// DDX/DDV 支持
public:
	// 定义图像采集回调函数
	static  void  EventCallback(void * lpCallbackData, NV_EVENTTYPE eventID, void * lpEventData);
	// 显示图像数据
	void DisplayImage(const NV_ImageInfo * pImageInfo);
	// 显示图像数据
	void UpdateImage(const NV_ImageInfo * pImageInfo);
	// 初始化图像采集
	bool InitAcq(void);
	// 初始图像校准参数列表
	bool InitCorrList(void);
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

	CComboBox m_cmbXMirror;
	CComboBox m_cmbYMirror;
	CComboBox m_cmbInvert;
	CComboBox m_cmbGammaCorr;
	CComboBox m_cmbLUTCorr;
	CEdit m_editImageOffset;

	afx_msg void OnBnClickedBtnstart();
	afx_msg void OnBnClickedBtnstop();
	afx_msg void OnBnClickedBtnexit();
	afx_msg void OnBnClickedBtnResetcorr();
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
