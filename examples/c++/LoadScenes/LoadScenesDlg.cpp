
// AcqParamSettingDlg.cpp : 实现文件
//

#include "stdafx.h"
#include "LoadScenes.h"
#include "LoadScenesDlg.h"
#include "afxdialogex.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#endif


// CLoadScenesDlg 对话框
#define WM_UPDATEFRAME_AND_FPS			(WM_USER + 101)

CLoadScenesDlg::CLoadScenesDlg(CWnd* pParent /*=NULL*/)
	: CDialogEx(CLoadScenesDlg::IDD, pParent)
{
	m_hIcon = AfxGetApp()->LoadIcon(IDR_MAINFRAME);
	m_pBmpInfo = nullptr;
	m_hCurDet = nullptr;
	m_hWndDC = nullptr;
	m_stCurImage.pImageBuffer = nullptr;
	m_pSceneItems = nullptr;
	m_iItemCnt = 0;
}

void CLoadScenesDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialogEx::DoDataExchange(pDX);
	DDX_Control(pDX, IDC_IMGDISP, m_imgDisp);
	DDX_Control(pDX, IDC_COMBO_ACQMODE, m_cmbAcqMode);
	DDX_Control(pDX, IDC_COMBO_BINNING, m_cmbBinningMode);
	DDX_Control(pDX, IDC_COMBO_GAIN, m_cmbGainMode);
	DDX_Control(pDX, IDC_COMBO_SCENESLIST, m_cmbSceneList);
	DDX_Control(pDX, IDC_EDIT_EXPTIME, m_editExpTime);
	DDX_Control(pDX, IDC_EDIT_TOTALFRAME, m_editFrameCnt);
	DDX_Control(pDX, IDC_EDIT_FPS, m_editFPS);

	DDX_Control(pDX, IDC_EDIT_OFFSETX, m_editOffsetX);
	DDX_Control(pDX, IDC_EDIT_OFFSETY, m_editOffsetY);
	DDX_Control(pDX, IDC_EDIT_WIDTH, m_editWidth);
	DDX_Control(pDX, IDC_EDIT_HEIGHT, m_editHeight);

	DDX_Control(pDX, IDC_EDIT_SERIESNO, m_editSeriesNo);
	DDX_Control(pDX, IDC_EDIT_TEMP1, m_editTemp1);
	DDX_Control(pDX, IDC_EDIT_TEMP2, m_editTemp2);
	DDX_Control(pDX, IDC_SENSORWIDTH, m_editSensorWidth);
	DDX_Control(pDX, IDC_SENSORHEIGHT, m_editSensorHeight);

	DDX_Control(pDX, IDC_BTN_AUTOWL, m_BtnAutoWL);
	DDX_Control(pDX, IDC_SLIDER_WIDTH, m_SliderWindowWidth);
	DDX_Control(pDX, IDC_SLIDER_LEVEL, m_SliderWindowLevel);
}

BEGIN_MESSAGE_MAP(CLoadScenesDlg, CDialogEx)
	ON_WM_PAINT()
	ON_WM_QUERYDRAGICON()
	ON_BN_CLICKED(IDC_BTNSTART, &CLoadScenesDlg::OnBnClickedBtnstart)
	ON_BN_CLICKED(IDC_BTNSTOP, &CLoadScenesDlg::OnBnClickedBtnstop)
	ON_BN_CLICKED(IDC_BTNEXIT, &CLoadScenesDlg::OnBnClickedBtnexit)
	ON_MESSAGE(WM_UPDATEFRAME_AND_FPS, &CLoadScenesDlg::OnUpdateFrameCntAndFPS)
	ON_CBN_SELCHANGE(IDC_COMBO_BINNING, &CLoadScenesDlg::OnCmbBinningSelChange)
	ON_BN_CLICKED(IDC_BTN_APPSCENE, &CLoadScenesDlg::OnBnClickedBtnAppscene)
	ON_BN_CLICKED(IDC_BTN_AUTOWL, &CLoadScenesDlg::OnBnClickedBtnAutowl)
	ON_NOTIFY(NM_CUSTOMDRAW, IDC_SLIDER_WIDTH, &CLoadScenesDlg::OnNMCustomdrawSliderWidth)
	ON_NOTIFY(NM_CUSTOMDRAW, IDC_SLIDER_LEVEL, &CLoadScenesDlg::OnNMCustomdrawSliderLevel)
END_MESSAGE_MAP()


// CLoadScenesDlg 消息处理程序

BOOL CLoadScenesDlg::OnInitDialog()
{
	CDialogEx::OnInitDialog();

	// 设置此对话框的图标。当应用程序主窗口不是对话框时，框架将自动
	//  执行此操作
	SetIcon(m_hIcon, TRUE);			// 设置大图标
	SetIcon(m_hIcon, FALSE);		// 设置小图标


	m_editSensorWidth.SetWindowTextA("--");
	m_editSensorHeight.SetWindowTextA("--");
	m_editSeriesNo.SetWindowTextA("--");

	// TODO: 在此添加额外的初始化代码
	this->InitAcq();
	this->InitAcqParamList();
	this->InitDisplayArea();
	this->ResetDisplay();
	

	m_iFrameCnt = 0;
	m_dFps = 0.0;
	m_editFrameCnt.SetWindowTextA("0");
	m_editFPS.SetWindowTextA("0.0");

	m_SliderWindowWidth.SetRange(0, 65535);
	m_SliderWindowLevel.SetRange(0, 65535);

	return TRUE;  // 除非将焦点设置到控件，否则返回 TRUE
}

 BOOL CLoadScenesDlg::OnDestroy()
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

void CLoadScenesDlg::OnPaint()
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
HCURSOR CLoadScenesDlg::OnQueryDragIcon()
{
	return static_cast<HCURSOR>(m_hIcon);
}

LRESULT CLoadScenesDlg::OnUpdateFrameCntAndFPS(WPARAM wParam, LPARAM lParam)
{
	CString strTmp = "";

	strTmp.Format("%d", (int)wParam);
	m_editFrameCnt.SetWindowTextA(strTmp);

	strTmp.Format("%0.1f", (float)lParam);
	m_editFPS.SetWindowTextA(strTmp);

	return 0;
}


void CLoadScenesDlg::OnBnClickedBtnstart()
{
	// TODO: 在此添加控件通知处理程序代码
	// 复位显示数据
	this->ResetDisplay();
	// 开始采集
	this->StartAcq();
}


void CLoadScenesDlg::OnBnClickedBtnstop()
{
	// TODO: 在此添加控件通知处理程序代码
	// 停止采集
	this->StopAcq();
}


void CLoadScenesDlg::OnBnClickedBtnexit()
{
	this->CloseDetector();
	this->OnDestroy();
	CDialogEx::OnCancel();
}

void CLoadScenesDlg::OnCmbBinningSelChange()
{
	if (nullptr == m_hCurDet)
	{
		return ;
	}

	 int Index = m_cmbBinningMode.GetCurSel();
	 if (NV_SC_SUCCESS != NV_SetBinningMode(m_hCurDet, (NV_BinningMode)Index))
	 {
		 this->MessageTips();
		 return;
	 }

	 this->UpdateROIParam();
}

///////////////////////////////////////////////////////////////////////
///////////////////////////////////////////////////////////////////////
///////////////////////////////////////////////////////////////////////

void  CLoadScenesDlg::EventCallback(void * lpCallbackData, NV_EVENTTYPE eventID, void * lpEventData)
{
	if (nullptr == lpCallbackData)
	{
		return;
	}

	CLoadScenesDlg * pDlg = (CLoadScenesDlg *)lpCallbackData;

	switch (eventID)
	{
	case NV_EVENTTYPE_TEMPERATURE:
		{
			if (lpEventData != nullptr)
			{
				NV_EVENTDATA_TEMPERATURE *pTemp = (NV_EVENTDATA_TEMPERATURE *)lpEventData;
				pDlg->TemperatureCallback(pTemp->temperature1, pTemp->temperature2);
			}
			
		}
		break;
	}
}

// 定义温度监控回调函数
void CLoadScenesDlg::TemperatureCallback(float temperature1, float temperature2)
{
	char arrTmp[32] = "";
	_snprintf(arrTmp, 32, "%0.2f ℃", temperature1);
	m_editTemp1.SetWindowTextA(arrTmp);

	_snprintf(arrTmp, 32, "%0.2f ℃", temperature2);
	m_editTemp2.SetWindowTextA(arrTmp);
}

// 图像处理线程
DWORD CLoadScenesDlg::OnImageProcessThread(LPVOID param)
{
	CLoadScenesDlg *pDlg = (CLoadScenesDlg*)param;
	if (pDlg->m_hCurDet == nullptr)
	{
		NV_AcqBufferDestroy(pDlg->m_hCurDet);
		return 0;
	}

	// 同样可以使用
	//NV_AcqBufferGetNumFrames(); 获取帧总数
	// 使用NV_AcqBufferGetImage(int index, unsigned short *frame);获取指定索引的数据，返回的缓冲区指针，只有图像数据部分，并且需要由外部传入缓冲区地址
	// 使用线程驱动，当需要读取时再读取一张图像
	NV_ImageInfo stImageInfo;
	while (NV_AcqBufferReadImage(pDlg->m_hCurDet, &stImageInfo, INFINITE) == NV_SC_SUCCESS)
	{
		pDlg->DisplayImage(&stImageInfo);
		{
			// 拷贝用于窗宽窗位计算
			std::unique_lock<std::mutex> locker(pDlg->m_mutex, std::try_to_lock);
			if (locker.owns_lock())
			{
				int iSize = stImageInfo.iSizeX * stImageInfo.iSizeY;
				if (pDlg->m_vImageBuffer.capacity() < iSize)
				{
					pDlg->m_vImageBuffer.resize(iSize, 0);
				}
				memcpy(&pDlg->m_vImageBuffer[0], stImageInfo.pImageBuffer, iSize * sizeof(unsigned short));
				memcpy(&pDlg->m_stCurImage, &stImageInfo, sizeof(NV_ImageInfo));
				pDlg->m_stCurImage.pImageBuffer = (unsigned char *)&pDlg->m_vImageBuffer[0];
			}
		}
	}

	////////////////////////////////////////////
	// 当关闭设备后 将退出循环
	NV_AcqBufferDestroy(pDlg->m_hCurDet);
	return 0;
}

 // 定义达到最大采集帧数回调处理函数
 void  CLoadScenesDlg::AcqMaxFrame()
 {

 }

 void CLoadScenesDlg::DisplayImage(const NV_ImageInfo * pImageInfo)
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

 void CLoadScenesDlg::UpdateImage(const NV_ImageInfo * pImageInfo)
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
bool CLoadScenesDlg::InitAcq(void)
{
	// 打开探测器
	this->OpenDetector();
	return true;
}

// 初始化可配置参数
bool CLoadScenesDlg::InitAcqParamList(void)
{
	if (nullptr == m_hCurDet)
	{
		return false;
	}

	if (NV_SC_SUCCESS == NV_SCENEMGR_EnumAllScenes((NV_SCENE_CLASSIFY)(NV_SCENE_CLASSIFY_MEDICAL|NV_SCENE_CLASSIFY_INDUSTRAL|NV_SCENE_CLASSIFY_CUSTOM),(const SCENE_ITEM **)&m_pSceneItems, &m_iItemCnt))
	{
		m_cmbSceneList.ResetContent();

		if (m_pSceneItems != nullptr && m_iItemCnt > 0)
		{
			int i = 0;
			for (i = 0;i < m_iItemCnt;i++)
			{
				m_cmbSceneList.AddString(m_pSceneItems[i]._arrName);
			}

			m_cmbSceneList.SetCurSel(0);
		}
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

	if (NV_SC_SUCCESS == NV_EnumAcquisitionMode(m_hCurDet, sAcqModeList, NV_SNAP_SHOT_TRIGGER +1, &iModeCnt))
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
		_T("4x4") };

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

	///////////////////////////////////////////////////////////
	// 更新曝光时间
	float fExpTime = 0;
	if (NV_SC_SUCCESS == NV_GetExpTime(m_hCurDet, &fExpTime))
	{
		CString strTmp = "";
		strTmp.Format("%lf", fExpTime);
		m_editExpTime.SetWindowTextA(strTmp);
	}

	///////////////////////////////////////////////////////////
	// 更新采集区域设置值
	this->UpdateROIParam();

	return true;
}

// 初始化显示区域
bool CLoadScenesDlg::InitDisplayArea(void)
{
	///////////////////////////////////////////////////////////
	// 初始化显示控件
	HWND hWnd = m_imgDisp.GetSafeHwnd();
	m_hWndDC =  ::GetDC(hWnd);
	::SetStretchBltMode(m_hWndDC, COLORONCOLOR);
	::SetBkMode(m_hWndDC, TRANSPARENT);

	::GetClientRect(hWnd, &m_rectDV);

	m_pBmpInfo = reinterpret_cast<BITMAPINFO *>(new BYTE[sizeof(BITMAPINFO) + 255 * sizeof(RGBQUAD)]);

	if (nullptr == m_pBmpInfo)
	{
		return false;
	}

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

	return true;
}

// 复位显示数据
void CLoadScenesDlg::ResetDisplay(void)
{
	// 清除显示
	CSingleLock fl(&m_dataProtect, TRUE);

	m_iFrameCnt = 0;
	m_dFps = 0.0;
	m_editFrameCnt.SetWindowTextA("0");
	m_editFPS.SetWindowTextA("0.0");
	m_editTemp1.SetWindowTextA("--");
	m_editTemp2.SetWindowTextA("--");
}

// 开始采集
bool CLoadScenesDlg::StartAcq(void)
{
	if (nullptr == m_hCurDet)
	{
		return false;
	}
	int iCurSel = 0;
	////////////////////////////////////////////////////////
	// 配置采集参数
	////////////////////////////////////////////////////////
	// 配置采集模式
	iCurSel = m_cmbAcqMode.GetCurSel();
	if (NV_SC_SUCCESS != NV_SetAcquisitionMode(m_hCurDet, (NV_AcquisitionMode)iCurSel))
	{
		this->MessageTips();
		return false;
	}

	// 配置BINNING模式
	iCurSel = m_cmbBinningMode.GetCurSel();
	if (NV_SC_SUCCESS != NV_SetBinningMode(m_hCurDet, (NV_BinningMode)iCurSel))
	{
		this->MessageTips();
		return false;
	}
	// 配置增益档位
	iCurSel = m_cmbGainMode.GetCurSel();
	if (NV_SC_SUCCESS != NV_SetGainEx(m_hCurDet, iCurSel))
	{
		this->MessageTips();
		return false;
	}

	// 配置曝光时间
	char  strExpTime[32] = "";
	int iExpTime = 0;
	m_editExpTime.GetWindowTextA(strExpTime, 32);
	iExpTime = atoi(strExpTime);
	if (iExpTime < 0)
	{
		this->MessageTips("曝光时间为非数字或负数");
		return false;
	}

	if (NV_SC_SUCCESS != NV_SetExpTime(m_hCurDet, iExpTime))
	{
		this->MessageTips();
		return false;
	}
	//配置ROI
	char arrTmp[32] = "";
	int iOffsetX = 0;
	int iOffsetY = 0;
	int iWidth = 0;
	int iHeight = 0;

	m_editOffsetX.GetWindowTextA(arrTmp, 32);
	iOffsetX = atoi(arrTmp);
	if (iOffsetX < 0)
	{
		this->MessageTips("OffsetX为非数字或负数");
		return false;
	}

	m_editOffsetY.GetWindowTextA(arrTmp, 32);
	iOffsetY = atoi(arrTmp);
	if (iOffsetY < 0)
	{
		this->MessageTips("OffsetY为非数字或负数");
		return false;
	}

	m_editWidth.GetWindowTextA(arrTmp, 32);
	iWidth = atoi(arrTmp);
	if (iWidth < 0)
	{
		this->MessageTips("ROI宽度为非数字或负数");
		return false;
	}

	m_editHeight.GetWindowTextA(arrTmp, 32);
	iHeight = atoi(arrTmp);
	if (iHeight < 0)
	{
		this->MessageTips("ROI高度为非数字或负数");
		return false;
	}
	// 设置ROI区域
	if(NV_SC_SUCCESS != NV_SetImageRange(m_hCurDet, iOffsetX, iOffsetY, iWidth, iHeight))
	{
		this->MessageTips("ROI尺寸不正确");
		return false;
	}

	// 配置最大帧率 设置为0表示不限制采集的帧数
	NV_SetMaxFrames(m_hCurDet, 0);
	////////////////////////////////////////////////////////
	FillRect(m_hWndDC, &m_rectDV, (HBRUSH)GetStockObject(BLACK_BRUSH));
	// 开始采集
	////////////////////////////////////////////////////////
	if (NV_SC_SUCCESS != NV_StartAcq(m_hCurDet))
	{
		this->MessageTips();
		return false;
	}

	return true;
}
// 停止采集
bool CLoadScenesDlg::StopAcq(void)
{
	if (nullptr == m_hCurDet)
	{
		return false;
	}

	NV_StopAcq(m_hCurDet);
	return true;
}

// 打开系统
bool CLoadScenesDlg::OpenDetector(void)
{
	///////////////////////////////////////////////
	char arrCmd[512] = "";
	char arrPath[MAX_PATH] = "";

	GetModuleFileName(NULL, arrPath, MAX_PATH);
	// 	// 清除之前配置的防火墙路径
	sprintf_s(arrCmd, 512, "netsh advfirewall firewall delete rule name=\"loadscenes\"");
	system(arrCmd);
	//	WinExec(arrCmd, SW_HIDE);
	// 
	// 	// 将新的路径加入防火墙过滤列表中
	sprintf_s(arrCmd, 512, "netsh advfirewall firewall add rule name=\"loadscenes\" dir=in action=allow program=\"%s\"",arrPath);
	//	WinExec(arrCmd, SW_HIDE);
	system(arrCmd);

	sprintf_s(arrCmd, 512, "netsh advfirewall firewall add rule name=\"loadscenes\" dir=out action=allow program=\"%s\"",arrPath);
	//	WinExec(arrCmd, SW_HIDE);
	system(arrCmd);
	//////////////////////////////////////////////

	NV_DET arrDet[8];
	int iCnt = 0;
	// 枚举网络上发现的设备
	if (NV_SC_SUCCESS != NV_EnumDets(arrDet, 8, &iCnt))
	{
		this->MessageTips();
		return false;
	}

	if (iCnt <= 0)
	{
		this->MessageTips("网络上未发现探测器设备");
		return false;
	}

	m_hCurDet = NV_CreateDetectorInstance(arrDet[0]._uDetID, nullptr);
	if (nullptr == m_hCurDet)
	{
		return false;
	}

	// 设置采集回调函数，用于接收采集到的图像数据
	NV_SetEventCallback(m_hCurDet, CLoadScenesDlg::EventCallback, this);

	// 打开第一个探测器，并完成探测器的初始化操作
	if (NV_SC_SUCCESS != NV_OpenDet(m_hCurDet))
	{
		this->MessageTips();
		return false;
	}

	// 查询探测器的序列号
	char arrSeries[32] = "";
	unsigned long iLen = 32;
	if (NV_SC_SUCCESS == NV_GetSerialNum(m_hCurDet, arrSeries, &iLen))
	{
		m_editSeriesNo.SetWindowText(arrSeries);
	}
	//查询探测器尺寸
	int iSensorWidth = 0;
	int iSensorHeight = 0;
	int ibits = 0;
	if (NV_SC_SUCCESS == NV_GetSensorSize(m_hCurDet, &iSensorWidth, &iSensorHeight, &ibits))
	{
		char arrTmp[32] = "";
		_snprintf(arrTmp, 32, "%d", iSensorWidth);
		m_editSensorWidth.SetWindowText(arrTmp);

		_snprintf(arrTmp, 32, "%d", iSensorHeight);
		m_editSensorHeight.SetWindowText(arrTmp);
	}

	// 创建采集缓存,缓存30张图像
	if (NV_SC_SUCCESS !=NV_AcqBufferCreate(m_hCurDet, 30))
	{
		NV_CloseDet(m_hCurDet);
		this->MessageTips();
		return false;
	}

	// 启动温度监控
	NV_MonitorTemperature(m_hCurDet);

	// 启动采集线程
	CreateThread(NULL, NULL, (LPTHREAD_START_ROUTINE)CLoadScenesDlg::OnImageProcessThread, this, NULL, NULL);

	return true;
}

// 关闭系统
bool CLoadScenesDlg::CloseDetector(void)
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
	return true;
}

// 消息提示
void CLoadScenesDlg::MessageTips(const char * pStrCustomTips/* = nullptr*/)
{
	if (nullptr == m_hCurDet)
	{
		return;
	}

	char arrMsg[256] = "";

	if (nullptr == pStrCustomTips)
	{
		if (NV_SC_SUCCESS != NV_LastErrorMsg(m_hCurDet, arrMsg, 256))
		{
			return;
		}
	}
	else
	{
		_snprintf(arrMsg, 256, "%s", pStrCustomTips);
	}

	CString strTips = "";
	strTips.Format("%s", arrMsg);

	this->MessageBox(arrMsg, "提示", MB_OK);
}

void CLoadScenesDlg::UpdateROIParam()
{
	if (nullptr == m_hCurDet)
	{
		return;
	}

	///////////////////////////////////////////////////////////
	// 更新采集区域设置值
	int iOffsetX = 0;
	int iOffsetY = 0;
	int iWidth = 0;
	int iHeight = 0;
	if (NV_SC_SUCCESS == NV_GetImageRange(m_hCurDet, &iOffsetX, &iOffsetY, &iWidth, &iHeight))
	{
		char arrTmp[32] = "";
		_snprintf(arrTmp, 32, "%d", iOffsetX);
		m_editOffsetX.SetWindowTextA(arrTmp);

		_snprintf(arrTmp, 32, "%d", iOffsetY);
		m_editOffsetY.SetWindowTextA(arrTmp);

		_snprintf(arrTmp, 32, "%d", iWidth);
		m_editWidth.SetWindowTextA(arrTmp);

		_snprintf(arrTmp, 32, "%d", iHeight);
		m_editHeight.SetWindowTextA(arrTmp);
	}
}


void CLoadScenesDlg::OnBnClickedBtnAppscene()
{
	if (nullptr == m_hCurDet)
	{
		return;
	}

	// TODO: 在此添加控件通知处理程序代码
	int iIndex = m_cmbSceneList.GetCurSel();
	if (iIndex < 0 || iIndex >= m_iItemCnt)
	{
		return;
	}

	if (nullptr == m_pSceneItems)
	{
		return;
	}

	NV_SCENEMGR_LoadScene(m_hCurDet, m_pSceneItems[iIndex]._iSceneID);

	char arrTmp[32] = "";

	// 刷新显示
	NV_AcquisitionMode eAcqMode = NV_CONTINUE;
	NV_GetAcquisitionMode(m_hCurDet, &eAcqMode);

	m_cmbAcqMode.SetCurSel((int)eAcqMode);

	float fExpTime = 0;
	NV_GetExpTime(m_hCurDet, &fExpTime);
	_snprintf(arrTmp, 32, "%lf", fExpTime);
	m_editExpTime.SetWindowTextA(arrTmp);

	NV_BinningMode eBinningMode = NV_BINNING_1X1;
	NV_GetBinningMode(m_hCurDet, &eBinningMode);
	m_cmbBinningMode.SetCurSel((int)eBinningMode);

	int iGainIndex = 0;
	NV_GetGainEx(m_hCurDet, &iGainIndex);
	m_cmbGainMode.SetCurSel(iGainIndex);

	this->UpdateROIParam();
}

void CLoadScenesDlg::OnBnClickedBtnAutowl()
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

void CLoadScenesDlg::OnNMCustomdrawSliderWidth(NMHDR *pNMHDR, LRESULT *pResult)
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

void CLoadScenesDlg::OnNMCustomdrawSliderLevel(NMHDR *pNMHDR, LRESULT *pResult)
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
