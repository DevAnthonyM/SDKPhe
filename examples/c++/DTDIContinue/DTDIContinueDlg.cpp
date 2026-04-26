
// QuickAcqDlg.cpp : 实现文件
//

#include "stdafx.h"
#include "DTDIContinue.h"
#include "DTDIContinueDlg.h"
#include "afxdialogex.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#endif


// CDTDIContinueDlg 对话框

#define WM_UPDATEFRAME_AND_FPS			(WM_USER + 101)


CDTDIContinueDlg::CDTDIContinueDlg(CWnd* pParent /*=NULL*/)
	: CDialogEx(CDTDIContinueDlg::IDD, pParent)
{
	m_hIcon = AfxGetApp()->LoadIcon(IDR_MAINFRAME);
	m_pBmpInfo = nullptr;
	m_hCurDet = nullptr;
	m_hWndDC = nullptr;
	m_stCurImage.pImageBuffer = nullptr;
}

void CDTDIContinueDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialogEx::DoDataExchange(pDX);
	DDX_Control(pDX, IDC_IMGDISP, m_imgDisp);
	DDX_Control(pDX, IDC_EDIT_TOTALFRAME, m_editFrameCnt);
	DDX_Control(pDX, IDC_EDIT_FPS, m_editFPS);
	DDX_Control(pDX, IDC_COMBO_MOTIONDIRECT, m_cmbMotionDirect);
	DDX_Control(pDX, IDC_EDIT_MOTIONSTEP, m_editMotionStep);
	DDX_Control(pDX, IDC_COMBO_IMAGEMODE, m_cmbImageMode);
	DDX_Control(pDX, IDC_EDIT_EXPECTIMGSIZE, m_editExpectSize);
	DDX_Control(pDX, IDC_BTN_AUTOWL, m_BtnAutoWL);
	DDX_Control(pDX, IDC_SLIDER_WIDTH, m_SliderWindowWidth);
	DDX_Control(pDX, IDC_SLIDER_LEVEL, m_SliderWindowLevel);
}

BEGIN_MESSAGE_MAP(CDTDIContinueDlg, CDialogEx)
	ON_WM_PAINT()
	ON_WM_QUERYDRAGICON()
	ON_BN_CLICKED(IDC_BTNSTART, &CDTDIContinueDlg::OnBnClickedBtnstart)
	ON_BN_CLICKED(IDC_BTNSTOP, &CDTDIContinueDlg::OnBnClickedBtnstop)
	ON_BN_CLICKED(IDC_BTNEXIT, &CDTDIContinueDlg::OnBnClickedBtnexit)
	ON_MESSAGE(WM_UPDATEFRAME_AND_FPS, &CDTDIContinueDlg::OnUpdateFrameCntAndFPS)
	ON_BN_CLICKED(IDC_BTN_AUTOWL, &CDTDIContinueDlg::OnBnClickedBtnAutowl)
	ON_NOTIFY(NM_CUSTOMDRAW, IDC_SLIDER_WIDTH, &CDTDIContinueDlg::OnNMCustomdrawSliderWidth)
	ON_NOTIFY(NM_CUSTOMDRAW, IDC_SLIDER_LEVEL, &CDTDIContinueDlg::OnNMCustomdrawSliderLevel)
END_MESSAGE_MAP()


// CAcqParamSettingDlg 消息处理程序

BOOL CDTDIContinueDlg::OnInitDialog()
{
	CDialogEx::OnInitDialog();

	// 设置此对话框的图标。当应用程序主窗口不是对话框时，框架将自动
	//  执行此操作
	SetIcon(m_hIcon, TRUE);			// 设置大图标
	SetIcon(m_hIcon, FALSE);		// 设置小图标

	// TODO: 在此添加额外的初始化代码
	this->InitAcq();
	// 初始化参数列表
	this->InitParamList();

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

	m_SliderWindowWidth.SetRange(0, 65535);
	m_SliderWindowLevel.SetRange(0, 65535);

	return TRUE;  // 除非将焦点设置到控件，否则返回 TRUE
}

 BOOL CDTDIContinueDlg::OnDestroy()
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

void CDTDIContinueDlg::OnPaint()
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
HCURSOR CDTDIContinueDlg::OnQueryDragIcon()
{
	return static_cast<HCURSOR>(m_hIcon);
}

LRESULT CDTDIContinueDlg::OnUpdateFrameCntAndFPS(WPARAM wParam, LPARAM lParam)
{
	CString strTmp = "";

	strTmp.Format("%d", (int)wParam);
	m_editFrameCnt.SetWindowTextA(strTmp);

	strTmp.Format("%0.1f", (float)lParam);
	m_editFPS.SetWindowTextA(strTmp);

	return 0;
}

////////////////////////////////////////////////////////////////////////////////////////////////////
void CDTDIContinueDlg::OnBnClickedBtnstart()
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


void CDTDIContinueDlg::OnBnClickedBtnstop()
{
	// TODO: 在此添加控件通知处理程序代码
	// 停止采集
	this->StopAcq();
}


void CDTDIContinueDlg::OnBnClickedBtnexit()
{
	// TODO: 在此添加控件通知处理程序代码
	this->CloseAcq();
}

///////////////////////////////////////////////////////////////////////
///////////////////////////////////////////////////////////////////////
///////////////////////////////////////////////////////////////////////
// 定义图像采集回调函数
 void  CDTDIContinueDlg::EventCallback(void * lpCallbackData, NV_EVENTTYPE eventID, void * lpEventData)
 {
	 if (nullptr == lpCallbackData)
	 {
		 return;
	 }

	 CDTDIContinueDlg * pDlg = (CDTDIContinueDlg *)lpCallbackData;

	 switch(eventID)
	 {
	 case NV_EVENTTYPE_ACQ:
		 { 
			 if (nullptr != lpEventData)
			 {
				 // 将从基础库中获取到的图像数据输入到DTDI转换器中
				 NV_ImageInfo * pImageInfo = (NV_ImageInfo *)lpEventData;
				 NV_DTDI_InputRawData(pDlg->m_hDTDIConv, pImageInfo);
			 }
		 }
		 break;
	 }
	
 }

 // 定义DTDI图像采集回调函数
void CDTDIContinueDlg::DTDIEventCallback(void * lpCallbackData, NV_DTDI_EVENTTYPE eventID, void * lpEventData)
{
	if (nullptr == lpCallbackData)
	{
		return;
	}

	CDTDIContinueDlg * pDlg = (CDTDIContinueDlg *)lpCallbackData;
	switch (eventID)
	{
	case NV_DTDI_EVENTTYPE_ACQ:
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
	}
}

void CDTDIContinueDlg::DisplayImage(const NV_ImageInfo * pImageInfo)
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

void CDTDIContinueDlg::UpdateImage(const NV_ImageInfo * pImageInfo)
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
bool CDTDIContinueDlg::InitAcq(void)
{
	///////////////////////////////////////////////
	char arrCmd[512] = "";
	char arrPath[MAX_PATH] = "";

	GetModuleFileName(NULL, arrPath, MAX_PATH);
	// 	// 清除之前配置的防火墙路径
	sprintf_s(arrCmd, 512, "netsh advfirewall firewall delete rule name=\"dtdicontinue\"");
	system(arrCmd);
	//	WinExec(arrCmd, SW_HIDE);
	// 
	// 	// 将新的路径加入防火墙过滤列表中
	sprintf_s(arrCmd, 512, "netsh advfirewall firewall add rule name=\"dtdicontinue\" dir=in action=allow program=\"%s\"",arrPath);
	//	WinExec(arrCmd, SW_HIDE);
	system(arrCmd);

	sprintf_s(arrCmd, 512, "netsh advfirewall firewall add rule name=\"dtdicontinue\" dir=out action=allow program=\"%s\"",arrPath);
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
	NV_SetEventCallback(m_hCurDet, CDTDIContinueDlg::EventCallback, this);

	// 打开第一个探测器，并完成探测器的初始化操作
	if (NV_SC_SUCCESS != NV_OpenDet(m_hCurDet))
	{
		return false;
	}

	// 创建一个DTDI转换器，需要在设备打开后再进行
	if (NV_SC_SUCCESS != NV_DTDI_CreateConverter(m_hCurDet, &m_hDTDIConv))
	{
		return false;
	}

	// 设置DTDI的图像接收函数
	if (NV_SC_SUCCESS != NV_DTDI_SetDTDIConvCallback(m_hDTDIConv, CDTDIContinueDlg::DTDIEventCallback, this))
	{
		return false;
	}


	// ********* 在使用DTDI时务必将最大帧率调整为0 **********//
	if (NV_SC_SUCCESS != NV_SetMaxFrames(m_hCurDet, 0))
	{
		return false;
	}

	return true;
}

// 初始化参数列表
bool CDTDIContinueDlg::InitParamList(void)
{
	CString vTDIDirectionType[2] = {
		_T("Positive"), 
		_T("Negative")};

	CString vTDIImageModeType[2] = {
		_T("Normal"), 
		_T("Mirror")};

	// 初始物体运动方向选择列表
	for (int i = 0;i < 2;i++)
	{
		m_cmbMotionDirect.InsertString(i, vTDIDirectionType[i]);
	}
	m_cmbMotionDirect.SetCurSel(0);

	// 初始化图像模式选择列表
	for (int i = 0;i < 2;i++)
	{
		m_cmbImageMode.InsertString(i, vTDIImageModeType[i]);
	}
	m_cmbImageMode.SetCurSel(0);
	m_editMotionStep.SetWindowText("0.1");
	m_editExpectSize.SetWindowText("500");

	return true;
}

// 开始采集
bool CDTDIContinueDlg::StartAcq(void)
{
	if (nullptr == m_hCurDet)
	{
		return false;
	}

	// 配置成ONESHOT模式
	NV_DTDI_SetWorkMode(m_hDTDIConv, (NV_DTDIWorkMode)NV_DTDI_CONTINUE);
	// 配置DTDI参数
	int iCurSel = 0;
	// 配置运动方向参数
	iCurSel = m_cmbMotionDirect.GetCurSel();
	NV_DTDI_SetMotionDirection(m_hDTDIConv, (NV_DTDIMotionDirection)iCurSel);
	// 配置
	iCurSel = m_cmbImageMode.GetCurSel();
	NV_DTDI_SetImageMode(m_hDTDIConv, (NV_DTDIImageMode)iCurSel);
	// 配置
	char arrSize[64];
	m_editExpectSize.GetWindowTextA(arrSize, 64);
	int iSize = atoi(arrSize);
	iSize = max(1, iSize);
	NV_DTDI_SetExpectCombineSize(m_hDTDIConv, iSize);
	//
	char arrTmp[32] = "";
	m_editMotionStep.GetWindowText(arrTmp, 32);
	float fStep = atof(arrTmp);
	NV_DTDI_SetMotionStep(m_hDTDIConv, fStep);

	// 启动DTDI转换
	if (NV_SC_SUCCESS != NV_DTDI_ConvertStart(m_hDTDIConv))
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
bool CDTDIContinueDlg::StopAcq(void)
{
	if (nullptr == m_hCurDet)
	{
		return false;
	}
	// 停止转换
	NV_DTDI_ConvertStop(m_hDTDIConv);

	NV_StopAcq(m_hCurDet);
	return true;
}
// 关闭系统
bool CDTDIContinueDlg::CloseAcq(void)
{
	if (m_hDTDIConv != nullptr)
	{
		// 停止转换
		NV_DTDI_ConvertStop(m_hDTDIConv);
	}

	if (nullptr != m_hCurDet)
	{
		// 停止采集
		NV_StopAcq(m_hCurDet);
	}

	if (m_hDTDIConv != nullptr)
	{
		// 销毁DTDI转换器
		NV_DTDI_DestroyConverter(m_hDTDIConv);
	}

	if (nullptr != m_hCurDet)
	{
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

void CDTDIContinueDlg::OnBnClickedBtnAutowl()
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

void CDTDIContinueDlg::OnNMCustomdrawSliderWidth(NMHDR *pNMHDR, LRESULT *pResult)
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

void CDTDIContinueDlg::OnNMCustomdrawSliderLevel(NMHDR *pNMHDR, LRESULT *pResult)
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
