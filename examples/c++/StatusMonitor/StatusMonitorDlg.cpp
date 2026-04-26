
// QuickAcqDlg.cpp : 实现文件
//

#include "stdafx.h"
#include "StatusMonitor.h"
#include "StatusMonitorDlg.h"
#include "afxdialogex.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#endif


// CStatusMonitorDlg 对话框

#define WM_UPDATEFRAME_AND_FPS			(WM_USER + 101)
static CStatusMonitorDlg * g_pDlg = nullptr;


CStatusMonitorDlg::CStatusMonitorDlg(CWnd* pParent /*=NULL*/)
	: CDialogEx(CStatusMonitorDlg::IDD, pParent)
{
	m_hIcon = AfxGetApp()->LoadIcon(IDR_MAINFRAME);
	m_pBmpInfo = nullptr;
	m_hCurDet = nullptr;
	m_hWndDC = nullptr;
	m_stCurImage.pImageBuffer = nullptr;
}

void CStatusMonitorDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialogEx::DoDataExchange(pDX);
	DDX_Control(pDX, IDC_IMGDISP, m_imgDisp);
	DDX_Control(pDX, IDC_EDIT_TOTALFRAME, m_editFrameCnt);
	DDX_Control(pDX, IDC_EDIT_FPS, m_editFPS);
	DDX_Control(pDX, IDC_EDIT_LINKSTATUS, m_editLinkStatus);
	DDX_Control(pDX, IDC_EDIT_RUNSTATUS, m_editRunStatus);
	DDX_Control(pDX, IDC_EDIT_TEMP, m_editTemp);
	DDX_Control(pDX, IDC_BTN_AUTOWL, m_BtnAutoWL);
	DDX_Control(pDX, IDC_SLIDER_WIDTH, m_SliderWindowWidth);
	DDX_Control(pDX, IDC_SLIDER_LEVEL, m_SliderWindowLevel);
}

BEGIN_MESSAGE_MAP(CStatusMonitorDlg, CDialogEx)
	ON_WM_PAINT()
	ON_WM_QUERYDRAGICON()
	ON_BN_CLICKED(IDC_BTNSTART, &CStatusMonitorDlg::OnBnClickedBtnstart)
	ON_BN_CLICKED(IDC_BTNSTOP, &CStatusMonitorDlg::OnBnClickedBtnstop)
	ON_BN_CLICKED(IDC_BTNEXIT, &CStatusMonitorDlg::OnBnClickedBtnexit)
	ON_MESSAGE(WM_UPDATEFRAME_AND_FPS, &CStatusMonitorDlg::OnUpdateFrameCntAndFPS)
	ON_BN_CLICKED(IDC_BTN_AUTOWL, &CStatusMonitorDlg::OnBnClickedBtnAutowl)
	ON_NOTIFY(NM_CUSTOMDRAW, IDC_SLIDER_WIDTH, &CStatusMonitorDlg::OnNMCustomdrawSliderWidth)
	ON_NOTIFY(NM_CUSTOMDRAW, IDC_SLIDER_LEVEL, &CStatusMonitorDlg::OnNMCustomdrawSliderLevel)
END_MESSAGE_MAP()


// CAcqParamSettingDlg 消息处理程序

BOOL CStatusMonitorDlg::OnInitDialog()
{
	CDialogEx::OnInitDialog();

	// 设置此对话框的图标。当应用程序主窗口不是对话框时，框架将自动
	//  执行此操作
	SetIcon(m_hIcon, TRUE);			// 设置大图标
	SetIcon(m_hIcon, FALSE);		// 设置小图标

	// TODO: 在此添加额外的初始化代码
	this->InitAcq();
	this->InitStatusMonitor();

	HWND hWnd = m_imgDisp.GetSafeHwnd();
	m_hWndDC =  ::GetDC(hWnd);
	::SetStretchBltMode(m_hWndDC, COLORONCOLOR);
	::SetBkMode(m_hWndDC, TRANSPARENT);

	::GetClientRect(hWnd, &m_rectDV);

	m_pBmpInfo = reinterpret_cast<BITMAPINFO *>(new BYTE[sizeof(BITMAPINFO) + 255 * sizeof(RGBQUAD)]);
	m_pBmpInfo->bmiHeader.biSize = sizeof(BITMAPINFOHEADER);
	m_pBmpInfo->bmiHeader.biWidth = 0;
	m_pBmpInfo->bmiHeader.biHeight = 0;
	m_pBmpInfo->bmiHeader.biPlanes = 1;
	m_pBmpInfo->bmiHeader.biBitCount = 8;
	m_pBmpInfo->bmiHeader.biCompression = BI_RGB;
	m_pBmpInfo->bmiHeader.biSizeImage = 0;
	m_pBmpInfo->bmiHeader.biXPelsPerMeter = 0;
	m_pBmpInfo->bmiHeader.biYPelsPerMeter = 0;
	m_pBmpInfo->bmiHeader.biClrUsed = 0;
	m_pBmpInfo->bmiHeader.biClrImportant = 0;

	for(int i=0; i<256; i++)
	{
		m_pBmpInfo->bmiColors[i].rgbBlue = static_cast<BYTE>(i);
		m_pBmpInfo->bmiColors[i].rgbGreen = static_cast<BYTE>(i);
		m_pBmpInfo->bmiColors[i].rgbRed = static_cast<BYTE>(i);
		m_pBmpInfo->bmiColors[i].rgbReserved = static_cast<BYTE>(i);
	}

	m_iFrameCnt = 0;
	m_dFps = 0.0;
	m_editFrameCnt.SetWindowTextA("0");
	m_editFPS.SetWindowTextA("0.0");

	g_pDlg = this;

	m_SliderWindowWidth.SetRange(0, 65535);
	m_SliderWindowLevel.SetRange(0, 65535);

	return TRUE;  // 除非将焦点设置到控件，否则返回 TRUE
}

 BOOL CStatusMonitorDlg::OnDestroy()
 {
	 if (m_pBmpInfo != nullptr)
	 {
		 BYTE * pTmp = (BYTE *)m_pBmpInfo;
		 delete[] pTmp;
		 m_pBmpInfo = nullptr;
	 }

	 if (m_hWndDC != NULL)
	 {
		 HWND hWnd = m_imgDisp.GetSafeHwnd();
		 ::ReleaseDC(hWnd, m_hWndDC);
		 m_hWndDC = NULL;
	 }

	 return TRUE;
 }

// 如果向对话框添加最小化按钮，则需要下面的代码
//  来绘制该图标。对于使用文档/视图模型的 MFC 应用程序，
//  这将由框架自动完成。

void CStatusMonitorDlg::OnPaint()
{
	if (IsIconic())
	{
		CPaintDC dc(this); // 用于绘制的设备上下文

		SendMessage(WM_ICONERASEBKGND, reinterpret_cast<WPARAM>(dc.GetSafeHdc()), 0);

		// 使图标在工作区矩形中居中
		int cxIcon = GetSystemMetrics(SM_CXICON);
		int cyIcon = GetSystemMetrics(SM_CYICON);
		CRect rect;
		GetClientRect(&rect);
		int x = (rect.Width() - cxIcon + 1) / 2;
		int y = (rect.Height() - cyIcon + 1) / 2;

		// 绘制图标
		dc.DrawIcon(x, y, m_hIcon);
	}
	else
	{
		CDialogEx::OnPaint();
	}
}

//当用户拖动最小化窗口时系统调用此函数取得光标
//显示。
HCURSOR CStatusMonitorDlg::OnQueryDragIcon()
{
	return static_cast<HCURSOR>(m_hIcon);
}

LRESULT CStatusMonitorDlg::OnUpdateFrameCntAndFPS(WPARAM wParam, LPARAM lParam)
{
	CString strTmp = "";

	strTmp.Format("%d", (int)wParam);
	m_editFrameCnt.SetWindowTextA(strTmp);

	strTmp.Format("%0.1f", (float)lParam);
	m_editFPS.SetWindowTextA(strTmp);

	return 0;
}

////////////////////////////////////////////////////////////////////////////////////////////////////
void CStatusMonitorDlg::OnBnClickedBtnstart()
{
	// TODO: 在此添加控件通知处理程序代码
	// 清除显示
	m_iFrameCnt = 0;
	m_dFps = 0.0;
	m_editFrameCnt.SetWindowTextA("0");
	m_editFPS.SetWindowTextA("0.0");
	// 开始采集
	this->StartAcq();
}


void CStatusMonitorDlg::OnBnClickedBtnstop()
{
	// TODO: 在此添加控件通知处理程序代码
	// 停止采集
	this->StopAcq();
}


void CStatusMonitorDlg::OnBnClickedBtnexit()
{
	// TODO: 在此添加控件通知处理程序代码
	this->CloseAcq();
}

///////////////////////////////////////////////////////////////////////
///////////////////////////////////////////////////////////////////////
///////////////////////////////////////////////////////////////////////
// 定义图像采集回调函数
 void  CStatusMonitorDlg::EventCallback(void * lpCallbackData, NV_EVENTTYPE eventID, void * lpEventData)
 {
	 if (nullptr == lpCallbackData)
	 {
		 return;
	 }

	 CStatusMonitorDlg * pDlg = (CStatusMonitorDlg *)lpCallbackData;

	 switch(eventID)
	 {
	 case NV_EVENTTYPE_ACQ:
		 { 
			 if (lpEventData != nullptr)
			 {
				 NV_ImageInfo * pImageInfo = (NV_ImageInfo *)lpEventData;
				 pDlg->DisplayImage(pImageInfo);

				 {
					 // 拷贝用于窗宽窗位计算
					 std::unique_lock<std::mutex> locker(pDlg->m_mutex, std::try_to_lock);
					 if (locker.owns_lock())
					 {
						 int iSize = pImageInfo->iSizeX * pImageInfo->iSizeY;
						 if (pDlg->m_vImageBuffer.capacity() < iSize)
						 {
							 pDlg->m_vImageBuffer.resize(iSize, 0);
						 }
						 memcpy(&pDlg->m_vImageBuffer[0], pImageInfo->pImageBuffer, iSize * sizeof(unsigned short));
						 memcpy(&pDlg->m_stCurImage, pImageInfo, sizeof(NV_ImageInfo));
						 pDlg->m_stCurImage.pImageBuffer = (unsigned char *)&pDlg->m_vImageBuffer[0];
					 }
				 }
			 }
		 }
		 break;
	 case NV_EVENTTYPE_TEMPERATURE:
		 {
			 if (lpEventData != nullptr)
			 {
				 NV_EVENTDATA_TEMPERATURE * pRlt = (NV_EVENTDATA_TEMPERATURE *)lpEventData;
				 pDlg->TemperatureStatus(pRlt->temperature1, pRlt->temperature2);
			 }
		 }
		 break;
	 case NV_EVENTTYPE_SYSTEMSTATUS:
		 {
			 if (lpEventData != nullptr)
			 {
				 NV_EVENTDATA_STATUS * pRlt = (NV_EVENTDATA_STATUS *)lpEventData;

				 pDlg->SystemStatus(*pRlt);
			 }
		 }
		 break;
	 case NV_EVENTTYPE_CONNBREAK:
		 {
			 pDlg->ConnStatus();
		 }
		 break;
	 }
 }

 void CStatusMonitorDlg::DisplayImage(const NV_ImageInfo * pImageInfo)
 {
	 if (nullptr == pImageInfo)
	 {
		 return;
	 }

	 // 更新帧数显示
	 m_iFrameCnt++;
	 // 更新帧率显示
	 static int iLastFrameCnt = 0;
	 static ULONGLONG lastTime = GetTickCount64();
	 ULONGLONG curTime = GetTickCount64();
	 if ((curTime - lastTime) >= 1000)
	 {
		 int iCnt = m_iFrameCnt - iLastFrameCnt;
		 if (iCnt > 0)
		 {
			 unsigned long long sub = curTime - lastTime;
			 if (sub > 0 && sub < 100000)
			 {
				 m_dFps = (iCnt  * 1.0 / sub) * 1000;
			 }

		 }
		 lastTime = curTime;
		 iLastFrameCnt = m_iFrameCnt;
	 }

	 this->PostMessageA(WM_UPDATEFRAME_AND_FPS, (WPARAM)m_iFrameCnt, (LPARAM)m_dFps);

	 UpdateImage(pImageInfo);
 }

 void CStatusMonitorDlg::UpdateImage(const NV_ImageInfo * pImageInfo)
 {
	 if (nullptr == m_hWndDC)
	 {
		 return;
	 }

	 // 图像数据4字节对齐
	 int iResizeWidth = pImageInfo->iSizeX;
	 if (pImageInfo->iSizeX % 4 != 0)
	 {
		 iResizeWidth = pImageInfo->iSizeX + (4 - pImageInfo->iSizeX % 4);
	 }

	 if (m_vPixel.size() < iResizeWidth * pImageInfo->iSizeY)
		 m_vPixel.resize(iResizeWidth * pImageInfo->iSizeY);

	 // 由于
	 unsigned short * pImgData = (unsigned short * )pImageInfo->pImageBuffer;

	 int ww = iResizeWidth;
	 int w = pImageInfo->iSizeX;
	 int h = pImageInfo->iSizeY;

	 const unsigned short * pSrcIndex= nullptr;
	 unsigned char * pDestIndex = nullptr;
	 const unsigned short * pSrcStart = nullptr;
	 unsigned char * pDestStart = nullptr;

	 pSrcStart = &pImgData[0];
	 pDestStart = (unsigned char *)&m_vPixel[0];
	 for(int i=0; i < h; i++)
	 {
		 pSrcIndex = pSrcStart;
		 pDestIndex = pDestStart;
		 for(int j=0; j < ww; j++)
		 {
			 *pDestIndex = m_stWWLCal.m_byLut[*pSrcIndex];
			 pSrcIndex++;
			 pDestIndex++;
		 }

		 pSrcStart = pSrcStart + w;
		 pDestStart = pDestStart + ww;
	 }

	 m_pBmpInfo->bmiHeader.biWidth = ww;
	 m_pBmpInfo->bmiHeader.biHeight = -h;

	 int rectW = m_rectDV.right - m_rectDV.left;
	 int rectH = m_rectDV.bottom - m_rectDV.top;
	 if (rectW < w || rectH < h)
	 {
		 float wScale = rectW / (float)w;
		 float hScale = rectH / (float)h;
		 float scale = hScale < wScale ? hScale : wScale;

		 int left = (m_rectDV.right - w * scale) / 2;
		 int top = (m_rectDV.bottom - h * scale) / 2;

		 StretchDIBits(m_hWndDC, left, top, w * scale, h * scale, 0, 0, w, h,
			 &m_vPixel[0], m_pBmpInfo, DIB_RGB_COLORS, SRCCOPY);
	 }
	 else
	 {
		 int left = (m_rectDV.right - w) / 2;
		 int top = (m_rectDV.bottom - h) / 2;

		 SetDIBitsToDevice(m_hWndDC, left, top, w, h , 0, 0, 0, h,
			 &m_vPixel[0], m_pBmpInfo, DIB_RGB_COLORS);
	 }
 }
// 初始化图像采集
bool CStatusMonitorDlg::InitAcq(void)
{
	///////////////////////////////////////////////
	char arrCmd[512] = "";
	char arrPath[MAX_PATH] = "";

	GetModuleFileName(NULL, arrPath, MAX_PATH);
	// 	// 清除之前配置的防火墙路径
	sprintf_s(arrCmd, 512, "netsh advfirewall firewall delete rule name=\"statusmonitor\"");
	system(arrCmd);
	//	WinExec(arrCmd, SW_HIDE);
	// 
	// 	// 将新的路径加入防火墙过滤列表中
	sprintf_s(arrCmd, 512, "netsh advfirewall firewall add rule name=\"statusmonitor\" dir=in action=allow program=\"%s\"",arrPath);
	//	WinExec(arrCmd, SW_HIDE);
	system(arrCmd);

	sprintf_s(arrCmd, 512, "netsh advfirewall firewall add rule name=\"statusmonitor\" dir=out action=allow program=\"%s\"",arrPath);
	//	WinExec(arrCmd, SW_HIDE);
	system(arrCmd);
	//////////////////////////////////////////////

	NV_DET arrDet[8];
	int iCnt = 0;
	// 枚举网络上发现的设备
	if (NV_SC_SUCCESS != NV_EnumDets(arrDet, 8, &iCnt))
	{
		return false;
	}

	if (iCnt <= 0)
	{
		return false;
	}

	m_hCurDet = NV_CreateDetectorInstance(arrDet[0]._uDetID, nullptr);
	if (nullptr == m_hCurDet)
	{
		return false;
	}

	// 设置采集回调函数，用于接收采集到的图像数据
	NV_SetEventCallback(m_hCurDet, CStatusMonitorDlg::EventCallback, this);

	// 打开第一个探测器，并完成探测器的初始化操作
	if (NV_SC_SUCCESS != NV_OpenDet(m_hCurDet))
	{
		return false;
	}

	return true;
}

//温度改变回调函数
void CStatusMonitorDlg::TemperatureStatus(float temperature1, float temperature2)
{
	CString tempeStr;
	tempeStr.Format("温度: [%.1f℃, %.1f℃]", temperature1, temperature2);
	g_pDlg->m_editTemp.SetWindowText(tempeStr);
}

//系统状态改变回调函数
void CStatusMonitorDlg::SystemStatus(NV_EVENTDATA_STATUS status)
{
	CString statusStr1;
	CString statusStr2;
	statusStr1.Format("系统状态: [%d]", status.status1);
	statusStr2.Format("系统状态: [%d]", status.status2);

	g_pDlg->m_editRunStatus.SetWindowText(statusStr1);
	g_pDlg->m_editRunStatus.SetWindowText(statusStr2);
}

//网络连接断开回调函数
void CStatusMonitorDlg::ConnStatus()
{
	// 当连接断开时会进入此函数，由用户判断处理
	// 可调用NV_OpenDet函数恢复连接
	g_pDlg->m_editLinkStatus.SetWindowText("未连接");
}

// 初始化状态监控
bool CStatusMonitorDlg::InitStatusMonitor(void)
{
	if (nullptr == m_hCurDet)
	{
		return false;
	}
	// 设定温度监控函数并启动监控
	NV_MonitorTemperature(m_hCurDet);
	// 设定系统状态监控函数并启动监控
	NV_MonitorSystemStatus(m_hCurDet);
	// 设定连接状态监控函数并启动监控
	NV_MonitorConnbreak(m_hCurDet);

	return true;
}

// 开始采集
bool CStatusMonitorDlg::StartAcq(void)
{
	if (nullptr == m_hCurDet)
	{
		return false;
	}

	FillRect(m_hWndDC, &m_rectDV, (HBRUSH)GetStockObject(BLACK_BRUSH));
	// 使用默认参数进行采集
	if (NV_SC_SUCCESS != NV_StartAcq(m_hCurDet))
	{
		return false;
	}

	return true;
}
// 停止采集
bool CStatusMonitorDlg::StopAcq(void)
{
	if (nullptr == m_hCurDet)
	{
		return false;
	}

	NV_StopAcq(m_hCurDet);
	return true;
}
// 关闭系统
bool CStatusMonitorDlg::CloseAcq(void)
{
	if (nullptr != m_hCurDet)
	{
		// 停止采集
		NV_StopAcq(m_hCurDet);
		// 关闭探测器设备
		NV_CloseDet(m_hCurDet);
		// 销毁探测器实例
		NV_DestoryDetectorInstance(m_hCurDet);
	}
	//
	this->OnDestroy();
	CDialogEx::OnOK();
	return true;
}

void CStatusMonitorDlg::OnBnClickedBtnAutowl()
{
	if (m_stCurImage.pImageBuffer == nullptr)
	{
		return;
	}

	{
		std::unique_lock<std::mutex> locker(m_mutex, std::try_to_lock);
		if (locker.owns_lock())
		{
			m_stWWLCal.CalculateWidthAndLevel(m_vImageBuffer);
			m_stWWLCal.CalculateByLut();

			m_SliderWindowWidth.SetPos(max(1, min(65535, m_stWWLCal.m_iWindowWidth)));
			m_SliderWindowLevel.SetPos(max(1, min(65535, m_stWWLCal.m_iWindowLevel)));
		}
	}

	if (!NV_IsAcqing(m_hCurDet))
	{
		UpdateImage(&m_stCurImage);
	}
}

void CStatusMonitorDlg::OnNMCustomdrawSliderWidth(NMHDR *pNMHDR, LRESULT *pResult)
{
	if (m_stCurImage.pImageBuffer == nullptr)
	{
		return;
	}

	int iWidthPos = m_SliderWindowWidth.GetPos();
	m_stWWLCal.m_iWindowWidth = iWidthPos;
	m_stWWLCal.CalculateByLut();

	if (!NV_IsAcqing(m_hCurDet))
	{
		UpdateImage(&m_stCurImage);
	}
}

void CStatusMonitorDlg::OnNMCustomdrawSliderLevel(NMHDR *pNMHDR, LRESULT *pResult)
{
	if (m_stCurImage.pImageBuffer == nullptr)
	{
		return;
	}

	int iWindowLevel = m_SliderWindowLevel.GetPos();
	m_stWWLCal.m_iWindowLevel = iWindowLevel;
	m_stWWLCal.CalculateByLut();

	if (!NV_IsAcqing(m_hCurDet))
	{
		UpdateImage(&m_stCurImage);
	}
}

