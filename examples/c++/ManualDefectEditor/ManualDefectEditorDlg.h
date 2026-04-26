
// ManualDefectEditorDlg.h : 头文件
//

#pragma once
#include "afxwin.h"
#include "afxcmn.h"
#include <vector>

#include "../../../inc/nvTypes.h"
#include "../../../inc/nvDentalDet.h"

// 导入动态库
#ifdef _WIN64
#pragma comment(lib, "../../../lib/win64/nvDentalDet.lib")
#else
#pragma comment(lib, "../../../lib/win32/nvDentalDet.lib")
#endif

using namespace std;

// CManualDefectEditorDlg 对话框
class CManualDefectEditorDlg : public CDialogEx
{
	// 构造
public:
	CManualDefectEditorDlg(CWnd* pParent = NULL);	// 标准构造函数
	~CManualDefectEditorDlg();	// 析构函数

	// 对话框数据
	enum { IDD = IDD_MANUALDEFECTEDITOR_DIALOG };

protected:
	virtual void DoDataExchange(CDataExchange* pDX);	// DDX/DDV 支持


	// 实现
protected:
	HICON m_hIcon;

	// 生成的消息映射函数
	virtual BOOL OnInitDialog();
	afx_msg void OnSysCommand(UINT nID, LPARAM lParam);
	afx_msg void OnPaint();
	afx_msg HCURSOR OnQueryDragIcon();
	DECLARE_MESSAGE_MAP()
public:
	afx_msg void OnBnClickedAddPixelToList();		//将坏点加入列表
	afx_msg void OnBnClickedRemovePixelFromList();	//将坏点从列表移除
	afx_msg void OnBnClickedClearPixelFromList();	//将坏点列表清空
	afx_msg void OnBnClickedAddDefectPixel();		//添加坏点
	afx_msg void OnBnClickedDelDefectPixel();		//删除坏点
	afx_msg void OnBnClickedAddDefectLine();		//添加坏线
	afx_msg void OnBnClickedDelDefectLine();		//删除坏线
	afx_msg void OnBnClickedHorizontalLine();		//选中水平坏线
	afx_msg void OnBnClickedVerticalLine();			//选中垂直坏线
public:
	//设置坏点坏线回调函数,此函数未实现
	static void EventCallBack(void * lpCallbackData, NV_EVENTTYPE eventID, void * lpEventData);
	//初始化探测器
	bool InitDet();
	//显示图片
	void DisplayImage(NV_ImageInfo& imgInfo);
	//更新信息
	void UpdateInfo();
protected:	//内部控件
	CButton m_BtnAddPixel;
	CButton m_BtnRemovePixel;
	CButton m_BtnClearPixel;
	CButton m_BtnAdd;
	CButton m_BtnDelete;
	CButton m_BtnAddHorzLine;
	CButton m_BtnDelVertLine;
	CEdit m_EditX;
	CEdit m_EditY;
	CEdit m_EditLineIndex;
	CStatic m_imgDisp;
	CListCtrl m_List;

	HDET m_hCurDet;
public:
	vector<SV_PixelPos> m_vDefectPoint; //储存坏点坐标
	vector<unsigned short> m_vMapData;	//获取缺省坏点模板映射图
	BITMAPINFO* m_pBmpInfo;	//用于DC显示的图像格式控制
	CDC* m_pItemDC;	//指向绘制的控件m_hDC
	int m_iRadioSelect;	//Radio选中状态 默认值为1第一个，2第二个
};
