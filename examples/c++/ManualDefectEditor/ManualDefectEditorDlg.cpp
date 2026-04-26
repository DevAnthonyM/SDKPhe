
// DefectPointAndLineDlg.cpp : 实现文件
//

#include "stdafx.h"
#include "ManualDefectEditor.h"
#include "ManualDefectEditorDlg.h"
#include "afxdialogex.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#endif


// 用于应用程序“关于”菜单项的 CAboutDlg 对话框

class CAboutDlg : public CDialogEx
{
public:
	CAboutDlg();

	// 对话框数据
	enum { IDD = IDD_ABOUTBOX };

protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV 支持

	// 实现
protected:
	DECLARE_MESSAGE_MAP()
};

CAboutDlg::CAboutDlg() : CDialogEx(CAboutDlg::IDD)
{
}

void CAboutDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialogEx::DoDataExchange(pDX);
}

BEGIN_MESSAGE_MAP(CAboutDlg, CDialogEx)
END_MESSAGE_MAP()


// CManualDefectEditorDlg 对话框



CManualDefectEditorDlg::CManualDefectEditorDlg(CWnd* pParent /*=NULL*/)
	: CDialogEx(CManualDefectEditorDlg::IDD, pParent)
{
	m_hIcon = AfxGetApp()->LoadIcon(IDR_MAINFRAME);
	m_pBmpInfo = nullptr;
	m_pItemDC = nullptr;
	m_hCurDet = nullptr;
}

CManualDefectEditorDlg::~CManualDefectEditorDlg()
{
	if(m_pBmpInfo != nullptr)
	{
		delete m_pBmpInfo;
		m_pBmpInfo = nullptr;
	}

	if(m_pItemDC != nullptr)
	{
		m_pItemDC = nullptr;
	}

	if(m_hCurDet != nullptr)
	{
		NV_StopAcq(m_hCurDet);
		NV_CloseDet(m_hCurDet);
		NV_DestoryDetectorInstance(m_hCurDet);
		m_hCurDet = nullptr;
	}
}

void CManualDefectEditorDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialogEx::DoDataExchange(pDX);
	DDX_Control(pDX, IDC_BUTTON1, m_BtnAddPixel);
	DDX_Control(pDX, IDC_BUTTON2, m_BtnRemovePixel);
	DDX_Control(pDX, IDC_BUTTON3, m_BtnClearPixel);
	DDX_Control(pDX, IDC_BUTTON4, m_BtnAdd);
	DDX_Control(pDX, IDC_BUTTON5, m_BtnDelete);
	DDX_Control(pDX, IDC_BUTTON6, m_BtnAddHorzLine);
	DDX_Control(pDX, IDC_BUTTON7, m_BtnDelVertLine);
	DDX_Control(pDX, IDC_EDIT1, m_EditX);
	DDX_Control(pDX, IDC_EDIT2, m_EditY);
	DDX_Control(pDX, IDC_EDIT3, m_EditLineIndex);
	DDX_Control(pDX, IDC_STATIC1, m_imgDisp);
	DDX_Control(pDX, IDC_LIST2, m_List);
}

BEGIN_MESSAGE_MAP(CManualDefectEditorDlg, CDialogEx)
	ON_WM_SYSCOMMAND()
	ON_WM_PAINT()
	ON_WM_QUERYDRAGICON()
	ON_BN_CLICKED(IDC_BUTTON1, &CManualDefectEditorDlg::OnBnClickedAddPixelToList)
	ON_BN_CLICKED(IDC_BUTTON2, &CManualDefectEditorDlg::OnBnClickedRemovePixelFromList)
	ON_BN_CLICKED(IDC_BUTTON3, &CManualDefectEditorDlg::OnBnClickedClearPixelFromList)
	ON_BN_CLICKED(IDC_BUTTON4, &CManualDefectEditorDlg::OnBnClickedAddDefectPixel)
	ON_BN_CLICKED(IDC_BUTTON5, &CManualDefectEditorDlg::OnBnClickedDelDefectPixel)
	ON_BN_CLICKED(IDC_BUTTON6, &CManualDefectEditorDlg::OnBnClickedAddDefectLine)
	ON_BN_CLICKED(IDC_BUTTON7, &CManualDefectEditorDlg::OnBnClickedDelDefectLine)
	ON_BN_CLICKED(IDC_RADIO1, &CManualDefectEditorDlg::OnBnClickedHorizontalLine)
	ON_BN_CLICKED(IDC_RADIO2, &CManualDefectEditorDlg::OnBnClickedVerticalLine)
END_MESSAGE_MAP()


// CDefectPointAndLineDlg 消息处理程序

BOOL CManualDefectEditorDlg::OnInitDialog()
{
	CDialogEx::OnInitDialog();

	// 将“关于...”菜单项添加到系统菜单中。

	// IDM_ABOUTBOX 必须在系统命令范围内。
	ASSERT((IDM_ABOUTBOX & 0xFFF0) == IDM_ABOUTBOX);
	ASSERT(IDM_ABOUTBOX < 0xF000);

	CMenu* pSysMenu = GetSystemMenu(FALSE);
	if (pSysMenu != NULL)
	{
		BOOL bNameValid;
		CString strAboutMenu;
		bNameValid = strAboutMenu.LoadString(IDS_ABOUTBOX);
		ASSERT(bNameValid);
		if (!strAboutMenu.IsEmpty())
		{
			pSysMenu->AppendMenu(MF_SEPARATOR);
			pSysMenu->AppendMenu(MF_STRING, IDM_ABOUTBOX, strAboutMenu);
		}
	}

	// 设置此对话框的图标。当应用程序主窗口不是对话框时，框架将自动
	//  执行此操作
	SetIcon(m_hIcon, TRUE);			// 设置大图标
	SetIcon(m_hIcon, FALSE);		// 设置小图标

	// TODO: 在此添加额外的初始化代码

	m_pItemDC = m_imgDisp.GetWindowDC();

	m_pBmpInfo = reinterpret_cast<BITMAPINFO *>(new BYTE[sizeof(BITMAPINFO) + 255 * sizeof(RGBQUAD)]);
	m_pBmpInfo->bmiHeader.biWidth = 0;	//图像宽度
	m_pBmpInfo->bmiHeader.biHeight = 0;	//图像高度
	m_pBmpInfo->bmiHeader.biSize = sizeof(BITMAPINFOHEADER);	//图像大小
	m_pBmpInfo->bmiHeader.biBitCount = 8;	//表示颜色的位数，8位256色
	m_pBmpInfo->bmiHeader.biPlanes = 1;
	m_pBmpInfo->bmiHeader.biCompression = BI_RGB;	//图片是否压缩，BI_RGB为不压缩
	m_pBmpInfo->bmiHeader.biSizeImage = 0;	 // 指定实际的位图数据占用的字节数
	m_pBmpInfo->bmiHeader.biXPelsPerMeter = 0;	// 指定目标设备的水平分辨率
	m_pBmpInfo->bmiHeader.biYPelsPerMeter = 0;	// 指定目标设备的垂直分辨率
	m_pBmpInfo->bmiHeader.biClrUsed = 0;	//指定本图象实际用到的颜色数，如果该值为零，则用到的颜色数为2bibitcount
	m_pBmpInfo->bmiHeader.biClrImportant = 0;	//指定本图象中重要的颜色数，如果该值为零，则认为所有的颜色都是重要的
	for(int i = 0; i < 256; i++)	//初始化调色板
	{
		m_pBmpInfo->bmiColors[i].rgbBlue = static_cast<BYTE>(i);
		m_pBmpInfo->bmiColors[i].rgbGreen = static_cast<BYTE>(i);
		m_pBmpInfo->bmiColors[i].rgbRed = static_cast<BYTE>(i);
		m_pBmpInfo->bmiColors[i].rgbReserved = static_cast<BYTE>(i);
	}

	//初始化列表 m_List 行列数，名称
	//获取列表大小，用于设置行列宽度
	CRect rect;
	m_List.GetClientRect(rect);
	//设置列表风格	REPORT列表风格	FULLROWSELECT选中时高亮行	GRIDLINES列表带网格线
	m_List.SetExtendedStyle(LVS_REPORT | LVS_EX_FULLROWSELECT | LVS_EX_GRIDLINES);
	//向表m_List申请列，但未存放数据
	m_List.InsertColumn(0, _T("坐标 X"), LVCFMT_CENTER, rect.Width() * 2 / 5, 0);
	m_List.InsertColumn(1, _T("坐标 Y"), LVCFMT_CENTER, rect.Width() * 2 / 5, 0);

	//设置m_Edit1 m_Edit1编辑框默认值
	m_EditX.SetWindowTextA(_T("0"));
	m_EditY.SetWindowTextA(_T("0"));

	//初始化Radio
	((CButton*)GetDlgItem(IDC_RADIO1))->SetCheck(1);	//水平坏线默认勾选
	m_iRadioSelect = 1;

	//初始化探测器
	this->InitDet();
	//更新初始显示信息
	this->UpdateInfo();

	return TRUE;  // 除非将焦点设置到控件，否则返回 TRUE
}

void CManualDefectEditorDlg::OnSysCommand(UINT nID, LPARAM lParam)
{
	if ((nID & 0xFFF0) == IDM_ABOUTBOX)
	{
		CAboutDlg dlgAbout;
		dlgAbout.DoModal();
	}
	else
	{
		CDialogEx::OnSysCommand(nID, lParam);
	}
}

// 如果向对话框添加最小化按钮，则需要下面的代码
//  来绘制该图标。对于使用文档/视图模型的 MFC 应用程序，
//  这将由框架自动完成。

void CManualDefectEditorDlg::OnPaint()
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
		this->UpdateInfo();
	}
}

//当用户拖动最小化窗口时系统调用此函数取得光标
//显示。
HCURSOR CManualDefectEditorDlg::OnQueryDragIcon()
{
	return static_cast<HCURSOR>(m_hIcon);
}



//设置坏点坏线回调函数
void CManualDefectEditorDlg::EventCallBack(void * lpCallbackData, NV_EVENTTYPE eventID, void * lpEventData)
{

}

//初始化探测器
bool CManualDefectEditorDlg::InitDet()
{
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
	NV_SetEventCallback(m_hCurDet, CManualDefectEditorDlg::EventCallBack, this);

	// 打开第一个探测器，并完成探测器的初始化操作
	if (NV_SC_SUCCESS != NV_OpenDet(m_hCurDet))
	{
		return false;
	}

	return true;
}

//显示图片
void CManualDefectEditorDlg::DisplayImage(NV_ImageInfo& imgInfo)
{
	vector<BYTE> vPixel;
	//图像4字节对齐
	int iWidth = imgInfo.iSizeX;
	int iHeight = imgInfo.iSizeY;
	if(iWidth % 4 != 0)
	{
		iWidth = iWidth + (4 - (iWidth % 4));
	}
	vPixel.resize(iWidth * iHeight);

	unsigned short * pImg = reinterpret_cast<unsigned short *>(imgInfo.pImageBuffer);

	for(int i = 0; i < iHeight; ++i)
	{
		for(int j = 0; j < iWidth; ++j)
		{
			int iIndex = (i * imgInfo.iSizeX + j) < (imgInfo.iSizeX * imgInfo.iSizeY) ? (i * imgInfo.iSizeX + j) : (imgInfo.iSizeX * imgInfo.iSizeY);
			vPixel[(iHeight - 1 - i) * iWidth + j] = (pImg[iIndex] >> 8);
			//vPixel[(iHeight - 1 - i) * iWidth + j] = (pImg[i * imgInfo.iSizeX + j] >> 8);
		}
	}

	m_pBmpInfo->bmiHeader.biHeight = iHeight;
	m_pBmpInfo->bmiHeader.biWidth = iWidth;

	HDC hdc = m_pItemDC->GetSafeHdc();

	SetStretchBltMode(hdc, HALFTONE);
	CRect rect;
	m_imgDisp.GetClientRect(&rect);
	StretchDIBits(hdc, 0, 0, rect.Width(), rect.Height(), 0, 0, 
		iWidth, iHeight,
		&vPixel[0], m_pBmpInfo, DIB_RGB_COLORS, SRCCOPY);
}

//更新信息
void CManualDefectEditorDlg::UpdateInfo()
{
	if (nullptr == m_hCurDet)
	{
		return ;
	}
	int iOffsetX = 0, iOffsetY = 0, iWidth = 0, iHeight = 0, iBit = 0;
	NV_GetImageRange(m_hCurDet, &iOffsetX, &iOffsetY, &iWidth, &iHeight);
	int iSize = iWidth * iHeight;

	if(m_vMapData.capacity() < iSize)
	{
		m_vMapData.resize(iSize);
	}

	//获取缺省坏点模板映射图
	int iRetSize = 0;
	SV_GetManualDefectTemplateMap(m_hCurDet, &m_vMapData[0], iSize, &iRetSize);
	//显示
	NV_ImageInfo imgInfo;
	imgInfo.iSizeX = iWidth;
	imgInfo.iSizeY = iHeight;
	imgInfo.pImageBuffer = reinterpret_cast<unsigned char*>(&m_vMapData[0]);

	DisplayImage(imgInfo);
}

void CManualDefectEditorDlg::OnBnClickedAddPixelToList()
{
	// TODO: 在此添加控件通知处理程序代码
	CString strX, strY;	//接收m_Edit1, m_Edit2 内容
	int iRow = m_List.GetItemCount();	//列表现有行数
	m_EditX.GetWindowTextA(strX);
	m_EditY.GetWindowTextA(strY);

	m_List.InsertItem(iRow, strX);
	m_List.SetItemText(iRow, 1, strY);
}


void CManualDefectEditorDlg::OnBnClickedRemovePixelFromList()
{
	// TODO: 在此添加控件通知处理程序代码
	int iCount = m_List.GetItemCount();
	for(int i = 0; i < iCount; ++i)
	{
		if(m_List.GetItemState(i, LVIS_SELECTED) == LVIS_SELECTED)
		{
			m_List.DeleteItem(i);
		}
	}
}


void CManualDefectEditorDlg::OnBnClickedClearPixelFromList()
{
	// TODO: 在此添加控件通知处理程序代码
	m_List.DeleteAllItems();
}


void CManualDefectEditorDlg::OnBnClickedAddDefectPixel()
{
	if (nullptr == m_hCurDet)
	{
		return ;
	}
	// TODO: 在此添加控件通知处理程序代码
	m_vDefectPoint.clear();
	int iCount = m_List.GetItemCount();
	if(iCount <= 0)
	{
		AfxMessageBox(_T("没有坏点信息"));
		return;
	}
	char c[32] = " ";
	SV_PixelPos pixel;
	for(int i = 0; i < iCount; ++i)
	{
		m_List.GetItemText(i, 0, c, sizeof(c));
		pixel.iPosY = atoi(c);
		m_List.GetItemText(i, 1, c, sizeof(c));
		pixel.iPosX = atoi(c);

		m_vDefectPoint.push_back(pixel);
	}
	//添加坏点并判断是否成功
	if(NV_SC_SUCCESS == SV_AppendManualDefectPixel(m_hCurDet, &m_vDefectPoint[0], iCount))
	{
		UpdateInfo();
		AfxMessageBox("添加成功");
	}
	else
	{
		AfxMessageBox("添加失败");
	}
}


void CManualDefectEditorDlg::OnBnClickedDelDefectPixel()
{
	if (nullptr == m_hCurDet)
	{
		return ;
	}
	// TODO: 在此添加控件通知处理程序代码
	m_vDefectPoint.clear();
	int iCount = m_List.GetItemCount();
	if(iCount <= 0)
	{
		AfxMessageBox(_T("没有坏点信息"));
		return;
	}
	char c[32] = " ";
	SV_PixelPos pixel;
	for(int i = 0; i < iCount; ++i)
	{
		m_List.GetItemText(i, 0, c, sizeof(c));
		pixel.iPosY = atoi(c);
		m_List.GetItemText(i, 1, c, sizeof(c));
		pixel.iPosX = atoi(c);

		m_vDefectPoint.push_back(pixel);
	}
	//添加坏点并判断是否成功
	if(NV_SC_SUCCESS == SV_RemoveManualDefectPixel(m_hCurDet, &m_vDefectPoint[0], iCount))
	{
		UpdateInfo();
		AfxMessageBox("删除成功");
	}
	else
	{
		AfxMessageBox("删除失败");
	}
}

void CManualDefectEditorDlg::OnBnClickedAddDefectLine()
{
	if (nullptr == m_hCurDet)
	{
		return ;
	}
	// TODO: 在此添加控件通知处理程序代码
	char arrTmp[32] = "";
	m_EditLineIndex.GetWindowTextA(arrTmp, sizeof(arrTmp));
	int iIndex = atoi(arrTmp);
	bool bHorzLine = (m_iRadioSelect == 1? true : false);
	if(NV_SC_SUCCESS == SV_AppendManualDefectLine(m_hCurDet, bHorzLine, iIndex))
	{
		UpdateInfo();
		AfxMessageBox("添加成功");
	}
	else
	{
		AfxMessageBox("添加失败");
	}
}


void CManualDefectEditorDlg::OnBnClickedDelDefectLine()
{
	if (nullptr == m_hCurDet)
	{
		return ;
	}
	// TODO: 在此添加控件通知处理程序代码
	char arrTmp[32] = "";
	m_EditLineIndex.GetWindowTextA(arrTmp, sizeof(arrTmp));
	int iIndex = atoi(arrTmp);
	bool bHorzLine = (m_iRadioSelect == 1? true : false);
	if(NV_SC_SUCCESS == SV_RemoveManualDefectLine(m_hCurDet, bHorzLine, iIndex))
	{
		UpdateInfo();
		AfxMessageBox("删除成功");
	}
	else
	{
		AfxMessageBox("删除失败");
	}
}


void CManualDefectEditorDlg::OnBnClickedHorizontalLine()
{
	// TODO: 在此添加控件通知处理程序代码
	m_iRadioSelect = 1;
}


void CManualDefectEditorDlg::OnBnClickedVerticalLine()
{
	// TODO: 在此添加控件通知处理程序代码
	m_iRadioSelect = 2;
}


