
// AcqParamSettingDlg.cpp : 实现文件
//

#include "stdafx.h"
#include "AcqParamSetting.h"
#include "AcqParamSettingDlg.h"
#include "afxdialogex.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#endif


// CAcqParamSettingDlg 对话框
#define WM_UPDATEFRAME_AND_FPS			(WM_USER + 101)


CAcqParamSettingDlg::CAcqParamSettingDlg(CWnd* pParent /*=NULL*/)
	: CDialogEx(CAcqParamSettingDlg::IDD, pParent)
{
	m_hIcon = AfxGetApp()->LoadIcon(IDR_MAINFRAME);
	m_pBmpInfo = nullptr;
	m_hCurDet = nullptr;
	m_hWndDC = nullptr;
	m_stCurImage.pImageBuffer = nullptr;

	m_iImgOffsetX = 0;
	m_iImgOffsetY = 0;
	m_iImgWidth = 0;
	m_iImgHeight = 0;
}

void CAcqParamSettingDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialogEx::DoDataExchange(pDX);
	DDX_Control(pDX, IDC_IMGDISP, m_imgDisp);
	DDX_Control(pDX, IDC_COMBO_ACQMODE, m_cmbAcqMode);
	DDX_Control(pDX, IDC_COMBO_BINNING, m_cmbBinningMode);
	DDX_Control(pDX, IDC_COMBO_GAIN, m_cmbGainMode);
	DDX_Control(pDX, IDC_EDIT_EXPTIME, m_editExpTime);
	DDX_Control(pDX, IDC_EDIT_MAXFRAME, m_editMaxFrameCnt);
	DDX_Control(pDX, IDC_EDIT_TOTALFRAME, m_editFrameCnt);
	DDX_Control(pDX, IDC_EDIT_FPS, m_editFPS);
	DDX_Control(pDX, IDC_EDIT_OFFSETX, m_editOffsetX);
	DDX_Control(pDX, IDC_EDIT_OFFSETY, m_editOffsetY);
	DDX_Control(pDX, IDC_EDIT_WIDTH, m_editWidth);
	DDX_Control(pDX, IDC_EDIT_HEIGHT, m_editHeight);
	DDX_Control(pDX, IDC_BTN_AUTOWL, m_BtnAutoWL);
	DDX_Control(pDX, IDC_SLIDER_WIDTH, m_SliderWindowWidth);
	DDX_Control(pDX, IDC_SLIDER_LEVEL, m_SliderWindowLevel);
}

BEGIN_MESSAGE_MAP(CAcqParamSettingDlg, CDialogEx)
	ON_WM_PAINT()
	ON_WM_QUERYDRAGICON()
	ON_BN_CLICKED(IDC_BTNSTART, &CAcqParamSettingDlg::OnBnClickedBtnstart)
	ON_BN_CLICKED(IDC_BTNSTOP, &CAcqParamSettingDlg::OnBnClickedBtnstop)
	ON_BN_CLICKED(IDC_BTNEXIT, &CAcqParamSettingDlg::OnBnClickedBtnexit)
	ON_MESSAGE(WM_UPDATEFRAME_AND_FPS, &CAcqParamSettingDlg::OnUpdateFrameCntAndFPS)
	ON_BN_CLICKED(IDC_BTN_AUTOWL, &CAcqParamSettingDlg::OnBnClickedBtnAutowl)
	ON_NOTIFY(NM_CUSTOMDRAW, IDC_SLIDER_WIDTH, &CAcqParamSettingDlg::OnNMCustomdrawSliderWidth)
	ON_NOTIFY(NM_CUSTOMDRAW, IDC_SLIDER_LEVEL, &CAcqParamSettingDlg::OnNMCustomdrawSliderLevel)
END_MESSAGE_MAP()


// CAcqParamSettingDlg 消息处理程序

BOOL CAcqParamSettingDlg::OnInitDialog()
{
	CDialogEx::OnInitDialog();

	// 设置此对话框的图标。当应用程序主窗口不是对话框时，框架将自动
	//  执行此操作
	SetIcon(m_hIcon, TRUE);			// 设置大图标
	SetIcon(m_hIcon, FALSE);		// 设置小图标

	// TODO: 在此添加额外的初始化代码
	this->InitAcq();
	this->InitAcqParamList();

	///////////////////////////////////////////////////////////
	// 初始化显示控件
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

 BOOL CAcqParamSettingDlg::OnDestroy()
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

void CAcqParamSettingDlg::OnPaint()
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
HCURSOR CAcqParamSettingDlg::OnQueryDragIcon()
{
	return static_cast<HCURSOR>(m_hIcon);
}

LRESULT CAcqParamSettingDlg::OnUpdateFrameCntAndFPS(WPARAM wParam, LPARAM lParam)
{
	CString strTmp = "";

	strTmp.Format("%d", (int)wParam);
	m_editFrameCnt.SetWindowTextA(strTmp);

	strTmp.Format("%0.1f", (float)lParam);
	m_editFPS.SetWindowTextA(strTmp);

	return 0;
}


void CAcqParamSettingDlg::OnBnClickedBtnstart()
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


void CAcqParamSettingDlg::OnBnClickedBtnstop()
{
	// TODO: 在此添加控件通知处理程序代码
	// 停止采集
	this->StopAcq();
}


void CAcqParamSettingDlg::OnBnClickedBtnexit()
{
	// TODO: 在此添加控件通知处理程序代码
	this->CloseAcq();
}

///////////////////////////////////////////////////////////////////////
///////////////////////////////////////////////////////////////////////
///////////////////////////////////////////////////////////////////////
// 定义图像采集回调函数
 void  CAcqParamSettingDlg::EventCallback(void * lpCallbackData, NV_EVENTTYPE eventID, void * lpEventData)
 {
	 if (nullptr == lpCallbackData)
	 {
		 return;
	 }

	 CAcqParamSettingDlg * pDlg = (CAcqParamSettingDlg *)lpCallbackData;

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
	 }
 }

 void CAcqParamSettingDlg::DisplayImage(const NV_ImageInfo * pImageInfo)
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

 void CAcqParamSettingDlg::UpdateImage(const NV_ImageInfo * pImageInfo)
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
 bool CAcqParamSettingDlg::InitAcq(void)
 {
	 ///////////////////////////////////////////////
	 char arrCmd[512] = "";
	 char arrPath[MAX_PATH] = "";

	 GetModuleFileName(NULL, arrPath, MAX_PATH);
	 // 	// 清除之前配置的防火墙路径
	 sprintf_s(arrCmd, 512, "netsh advfirewall firewall delete rule name=\"acqparamsetting\"");
	 system(arrCmd);
	 //	WinExec(arrCmd, SW_HIDE);
	 // 
	 // 	// 将新的路径加入防火墙过滤列表中
	 sprintf_s(arrCmd, 512, "netsh advfirewall firewall add rule name=\"acqparamsetting\" dir=in action=allow program=\"%s\"",arrPath);
	 //	WinExec(arrCmd, SW_HIDE);
	 system(arrCmd);

	 sprintf_s(arrCmd, 512, "netsh advfirewall firewall add rule name=\"acqparamsetting\" dir=out action=allow program=\"%s\"",arrPath);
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
	 NV_SetEventCallback(m_hCurDet, CAcqParamSettingDlg::EventCallback, this);

	 // 打开第一个探测器，并完成探测器的初始化操作
	 if (NV_SC_SUCCESS != NV_OpenDet(m_hCurDet))
	 {
		 return false;
	 }

	 return true;
 }

// 初始化可配置参数
bool CAcqParamSettingDlg::InitAcqParamList(void)
{
	if (nullptr == m_hCurDet)
	{
		return false;
	}

	// 获取探测器ROI设置
	char arrTmp[32] = "";
	int iOffsetX = 0;
	int iOffsetY = 0;
	int iWidth = 0;
	int iHeight = 0;
	if (NV_GetImageRange(m_hCurDet, &iOffsetX, &iOffsetY, &iWidth, &iHeight) == NV_SC_SUCCESS)
	{
		_snprintf(arrTmp, 32, "%d", iOffsetX);
		m_editOffsetX.SetWindowTextA(arrTmp);

		_snprintf(arrTmp, 32, "%d", iOffsetY);
		m_editOffsetY.SetWindowTextA(arrTmp);

		_snprintf(arrTmp, 32, "%d", iWidth);
		m_editWidth.SetWindowTextA(arrTmp);

		_snprintf(arrTmp, 32, "%d", iHeight);
		m_editHeight.SetWindowTextA(arrTmp);
	}

	int iModeCnt = 0;
	// 获取探测器支持的采集模式并初始化列表
	CString vAcquisitionMode[6] = {
		_T("Continue"), 
		_T("Falling Edge Trigger"), 
		_T("Rising Edge Trigger"),
		_T("Low Level Trigger"),
		_T("High Level Trigger"),
		_T("Snap Shot Trigger")};
	NV_AcquisitionMode sAcqModeList[NV_SNAP_SHOT_TRIGGER + 1];
	if (NV_SC_SUCCESS == NV_EnumAcquisitionMode(m_hCurDet, sAcqModeList, NV_SNAP_SHOT_TRIGGER + 1, &iModeCnt))
	{
		for (int i = 0;i < iModeCnt;i++)
		{
			m_cmbAcqMode.InsertString(sAcqModeList[i], vAcquisitionMode[sAcqModeList[i]]);
		}

		m_cmbAcqMode.SetCurSel(0);
	}

	// 获取探测器支持的BINNING模式，并初始化列表
	CString vBinningMode[4] = {
		_T("1x1"), 
		_T("2x2"), 
		_T("3x3"), 
		_T("4x4")  };
	NV_BinningMode sBinningModeList[NV_BINNING_4X4 + 1];
	if (NV_SC_SUCCESS == NV_EnumBinningMode(m_hCurDet, sBinningModeList, NV_BINNING_4X4 + 1, &iModeCnt))
	{
		for (int i = 0;i < iModeCnt;i++)
		{
			m_cmbBinningMode.InsertString(sBinningModeList[i], vBinningMode[sBinningModeList[i]]);
		}

		m_cmbBinningMode.SetCurSel(0);
	}

	// 获取探测器支持的增益档位，并初始化列表
	char arrDesc[32] = "";
	int iGains = 0;
	if (NV_SC_SUCCESS == NV_EnumGains(m_hCurDet, &iGains))
	{
		for (int i = 0;i < iGains;i++)
		{
			NV_GetGainDescription(m_hCurDet, i, arrDesc, 32);
			m_cmbGainMode.InsertString(i, arrDesc);
		}

		m_cmbGainMode.SetCurSel(0);
	}

	// 获取探测器曝光时间
	float fExpTime = 0;
	if (NV_SC_SUCCESS == NV_GetExpTime(m_hCurDet, &fExpTime))
	{
		CString strTmp = "";
		strTmp.Format("%lf", fExpTime);
		m_editExpTime.SetWindowTextA(strTmp);
	}

	// 获取探测器最大帧数
	int iMaxFrame = 0;
	if (NV_SC_SUCCESS == NV_GetMaxFrames(m_hCurDet, &iMaxFrame))
	{
		CString strTmp = "";
		strTmp.Format("%d", iMaxFrame);
		m_editMaxFrameCnt.SetWindowTextA(strTmp);
	}

	return true;
}

// 开始采集
bool CAcqParamSettingDlg::StartAcq(void)
{
	if (nullptr == m_hCurDet)
	{
		return false;
	}

	CString strError;
	CString strTitle = "错误";
	char arrError[256];
	unsigned int iLen = 256;
	int iCurSel = 0;
	////////////////////////////////////////////////////////
	// 配置采集参数
	////////////////////////////////////////////////////////
	// 配置采集模式
	iCurSel = m_cmbAcqMode.GetCurSel();
	if (NV_SetAcquisitionMode(m_hCurDet, (NV_AcquisitionMode)iCurSel) != NV_SC_SUCCESS)
	{
		NV_LastErrorMsg(m_hCurDet, arrError, iLen);
		strError.Format("配置采集模式失败：%s", arrError);
		MessageBoxEx(this->GetSafeHwnd(), strError, strTitle, MB_OK|MB_SYSTEMMODAL, MAKELANGID(LANG_ENGLISH, SUBLANG_ENGLISH_US));
		return false;
	}
	
	// 配置BINNING模式
	iCurSel = m_cmbBinningMode.GetCurSel();
	if (NV_SetBinningMode(m_hCurDet, (NV_BinningMode)iCurSel) != NV_SC_SUCCESS)
	{
		NV_LastErrorMsg(m_hCurDet, arrError, iLen);
		strError.Format("配置BINNING模式失败：%s", arrError);
		MessageBoxEx(this->GetSafeHwnd(), strError, strTitle, MB_OK|MB_SYSTEMMODAL, MAKELANGID(LANG_ENGLISH, SUBLANG_ENGLISH_US));
		return false;
	}

	// 配置增益档位
	iCurSel = m_cmbGainMode.GetCurSel();
	if (NV_SetGainEx(m_hCurDet, iCurSel) != NV_SC_SUCCESS)
	{
		NV_LastErrorMsg(m_hCurDet, arrError, iLen);
		strError.Format("配置增益档位失败：%s", arrError);
		MessageBoxEx(this->GetSafeHwnd(), strError, strTitle, MB_OK|MB_SYSTEMMODAL, MAKELANGID(LANG_ENGLISH, SUBLANG_ENGLISH_US));
		return false;
	}

	// 获取ROI设置
	char arrTmp[32] = "";
	int iOffsetX = 0;
	int iOffsetY = 0;
	int iWidth = 0;
	int iHeight = 0;
	if (NV_GetImageRange(m_hCurDet, &iOffsetX, &iOffsetY, &iWidth, &iHeight) != NV_SC_SUCCESS)
	{
		NV_LastErrorMsg(m_hCurDet, arrError, iLen);
		strError.Format("获取ROI设置失败：%s", arrError);
		MessageBoxEx(this->GetSafeHwnd(), strError, strTitle, MB_OK|MB_SYSTEMMODAL, MAKELANGID(LANG_ENGLISH, SUBLANG_ENGLISH_US));
		return false;
	}
	_snprintf(arrTmp, 32, "%d", iOffsetX);
	m_editOffsetX.SetWindowTextA(arrTmp);

	_snprintf(arrTmp, 32, "%d", iOffsetY);
	m_editOffsetY.SetWindowTextA(arrTmp);

	_snprintf(arrTmp, 32, "%d", iWidth);
	m_editWidth.SetWindowTextA(arrTmp);

	_snprintf(arrTmp, 32, "%d", iHeight);
	m_editHeight.SetWindowTextA(arrTmp);

	// 配置曝光时间
	char  strExpTime[32] = "";
	int iExpTime = 0;
	m_editExpTime.GetWindowTextA(strExpTime, 32);
	iExpTime = atoi(strExpTime);
	if (iExpTime < 0)
	{
		strError.Format("曝光时间:不合法的参数");
		MessageBoxEx(this->GetSafeHwnd(), strError, strTitle, MB_OK|MB_SYSTEMMODAL, MAKELANGID(LANG_ENGLISH, SUBLANG_ENGLISH_US));
		return false;
	}
	if (NV_SetExpTime(m_hCurDet, iExpTime) != NV_SC_SUCCESS)
	{
		NV_LastErrorMsg(m_hCurDet, arrError, iLen);
		strError.Format("配置曝光时间失败：%s", arrError);
		MessageBoxEx(this->GetSafeHwnd(), strError, strTitle, MB_OK|MB_SYSTEMMODAL, MAKELANGID(LANG_ENGLISH, SUBLANG_ENGLISH_US));
		return false;
	}

	// 配置采集帧数
	char  strMaxFrame[32] = "";
	int iMaxFrame = 0;
	m_editMaxFrameCnt.GetWindowTextA(strMaxFrame, 32);
	iMaxFrame = atoi(strMaxFrame);
	if (iMaxFrame < 0)
	{
		strError.Format("采集帧数:不合法的参数");
		MessageBoxEx(this->GetSafeHwnd(), strError, strTitle, MB_OK|MB_SYSTEMMODAL, MAKELANGID(LANG_ENGLISH, SUBLANG_ENGLISH_US));
		return false;
	}
	if (NV_SetMaxFrames(m_hCurDet, iMaxFrame) != NV_SC_SUCCESS)
	{
		NV_LastErrorMsg(m_hCurDet, arrError, iLen);
		strError.Format("配置采集帧数失败：%s", arrError);
		MessageBoxEx(this->GetSafeHwnd(), strError, strTitle, MB_OK|MB_SYSTEMMODAL, MAKELANGID(LANG_ENGLISH, SUBLANG_ENGLISH_US));
		return false;
	}

	////////////////////////////////////////////////////////
	// 开始采集
	FillRect(m_hWndDC, &m_rectDV, (HBRUSH)GetStockObject(BLACK_BRUSH));
	////////////////////////////////////////////////////////
	if (NV_SC_SUCCESS != NV_StartAcq(m_hCurDet))
	{
		NV_LastErrorMsg(m_hCurDet, arrError, iLen);
		strError.Format("启动采集失败：%s", arrError);
		MessageBoxEx(this->GetSafeHwnd(), strError, strTitle, MB_OK|MB_SYSTEMMODAL, MAKELANGID(LANG_ENGLISH, SUBLANG_ENGLISH_US));
		return false;
	}

	return true;
}
// 停止采集
bool CAcqParamSettingDlg::StopAcq(void)
{
	if (nullptr == m_hCurDet)
	{
		return false;
	}

	NV_StopAcq(m_hCurDet);
	return true;
}
// 关闭系统
bool CAcqParamSettingDlg::CloseAcq(void)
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


void CAcqParamSettingDlg::OnBnClickedBtnAutowl()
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


void CAcqParamSettingDlg::OnNMCustomdrawSliderWidth(NMHDR *pNMHDR, LRESULT *pResult)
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


void CAcqParamSettingDlg::OnNMCustomdrawSliderLevel(NMHDR *pNMHDR, LRESULT *pResult)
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
