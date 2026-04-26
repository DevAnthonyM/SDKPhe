
// ScenesEditorDlg.cpp : 实现文件
//

#include "stdafx.h"
#include "ScenesEditor.h"
#include "ScenesEditorDlg.h"
#include "afxdialogex.h"
#include "DlgSceneItemEdit.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#endif


// CScenesEditorDlg 对话框



CScenesEditorDlg::CScenesEditorDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CScenesEditorDlg::IDD, pParent)
{
	m_hIcon = AfxGetApp()->LoadIcon(IDR_MAINFRAME);
	m_eLang = NV_CHINESE;
	m_hCurDet = nullptr;
}

CScenesEditorDlg::~CScenesEditorDlg()
{
	if(m_hCurDet != nullptr)
	{
		NV_StopAcq(m_hCurDet);
		NV_CloseDet(m_hCurDet);
		NV_DestoryDetectorInstance(m_hCurDet);
		m_hCurDet = nullptr;
	}
}

void CScenesEditorDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	DDX_Control(pDX, IDC_SCENESET_ALLSCENELIST, m_listScenes);
}

BEGIN_MESSAGE_MAP(CScenesEditorDlg, CDialog)
	ON_WM_PAINT()
	ON_WM_QUERYDRAGICON()
	ON_BN_CLICKED(IDC_SCENESET_BTNCLOSE, &CScenesEditorDlg::OnBnClickedScenesetBtnclose)
	ON_BN_CLICKED(IDC_SCENESET_BTNEDIT, &CScenesEditorDlg::OnBnClickedScenesetBtnedit)
	ON_BN_CLICKED(IDC_SCENESET_BTNDEL, &CScenesEditorDlg::OnBnClickedScenesetBtndel)
	ON_BN_CLICKED(IDC_SCENESET_BTNNEW, &CScenesEditorDlg::OnBnClickedScenesetBtnnew)
	ON_BN_CLICKED(IDC_SCENESET_BTNCOPY, &CScenesEditorDlg::OnBnClickedScenesetBtncopy)
END_MESSAGE_MAP()


// CScenesEditorDlg 消息处理程序

BOOL CScenesEditorDlg::OnInitDialog()
{
	CDialog::OnInitDialog();

	// 设置此对话框的图标。当应用程序主窗口不是对话框时，框架将自动
	//  执行此操作
	SetIcon(m_hIcon, TRUE);			// 设置大图标
	SetIcon(m_hIcon, FALSE);		// 设置小图标

	InitAcq();

	this->TranslateDisplayContent();

	const char * pstr = nullptr;

	m_listScenes.SetExtendedStyle(LVS_EX_FULLROWSELECT | LVS_EX_GRIDLINES); // 整行选择、网格线

	pstr = GetLangText("No", "序号");
	m_listScenes.InsertColumn(0, pstr, LVCFMT_LEFT, 50);

	pstr = GetLangText("Type", "类型");
	m_listScenes.InsertColumn(1, pstr, LVCFMT_LEFT, 60); // 插入第2列的列名

	pstr = GetLangText("Scene Name", "场景名称");
	m_listScenes.InsertColumn(2, pstr, LVCFMT_LEFT, 300); // 插入第3列的列名

	pstr = GetLangText("Classify ", "分类");
	m_listScenes.InsertColumn(3, pstr, LVCFMT_LEFT, 100); // 插入第4列的列名
	//
	this->UpdateSceneList();

	return TRUE;  // 除非将焦点设置到控件，否则返回 TRUE
}

// 如果向对话框添加最小化按钮，则需要下面的代码
//  来绘制该图标。对于使用文档/视图模型的 MFC 应用程序，
//  这将由框架自动完成。

void CScenesEditorDlg::OnPaint()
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
		CDialog::OnPaint();
	}
}

//当用户拖动最小化窗口时系统调用此函数取得光标
//显示。
HCURSOR CScenesEditorDlg::OnQueryDragIcon()
{
	return static_cast<HCURSOR>(m_hIcon);
}

const char * CScenesEditorDlg::GetLangText(const char * en,const char * cn)
{
	return (NV_ENGLISH == m_eLang ? en : cn);
}

void CScenesEditorDlg::TranslateDisplayContent(void)
{
	CWnd * pWnd = nullptr;

	this->SetWindowTextA(GetLangText("Scene Setting","场景设置"));

	pWnd = GetDlgItem(IDC_SCENESET_LISTNAME);
	if (pWnd != nullptr)
	{
		pWnd->SetWindowTextA(GetLangText("Scene List","场景列表"));
	}

	pWnd = GetDlgItem(IDC_SCENESET_BTNDEL);
	if (pWnd != nullptr)
	{
		pWnd->SetWindowTextA(GetLangText("Delete","删除"));
	}

	pWnd = GetDlgItem(IDC_SCENESET_BTNEDIT);
	if (pWnd != nullptr)
	{
		pWnd->SetWindowTextA(GetLangText("Edit","编辑"));
	}

	pWnd = GetDlgItem(IDC_SCENESET_BTNNEW);
	if (pWnd != nullptr)
	{
		pWnd->SetWindowTextA(GetLangText("New","新建"));
	}

	pWnd = GetDlgItem(IDC_SCENESET_BTNCOPY);
	if (pWnd != nullptr)
	{
		pWnd->SetWindowTextA(GetLangText("Copy & Edit","复制并编辑"));
	}

	pWnd = GetDlgItem(IDC_SCENESET_BTNCLOSE);
	if (pWnd != nullptr)
	{
		pWnd->SetWindowTextA(GetLangText("Close","关闭"));
	}
}

// 定义图像采集回调函数
void  CScenesEditorDlg::EventCallback(void * lpCallbackData, NV_EVENTTYPE eventID, void * lpEventData)
{

}
bool CScenesEditorDlg::InitAcq(void)
{
	///////////////////////////////////////////////
	char arrCmd[512] = "";
	char arrPath[MAX_PATH] = "";

	GetModuleFileName(NULL, arrPath, MAX_PATH);
	// 	// 清除之前配置的防火墙路径
	sprintf_s(arrCmd, 512, "netsh advfirewall firewall delete rule name=\"sceneseditor\"");
	system(arrCmd);
	//	WinExec(arrCmd, SW_HIDE);
	// 
	// 	// 将新的路径加入防火墙过滤列表中
	sprintf_s(arrCmd, 512, "netsh advfirewall firewall add rule name=\"sceneseditor\" dir=in action=allow program=\"%s\"",arrPath);
	//	WinExec(arrCmd, SW_HIDE);
	system(arrCmd);

	sprintf_s(arrCmd, 512, "netsh advfirewall firewall add rule name=\"sceneseditor\" dir=out action=allow program=\"%s\"",arrPath);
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
	NV_SetEventCallback(m_hCurDet, CScenesEditorDlg::EventCallback, this);

	// 打开第一个探测器，并完成探测器的初始化操作
	if (NV_SC_SUCCESS != NV_OpenDet(m_hCurDet))
	{
		return false;
	}

	NV_GetLanguage(m_hCurDet, m_eLang);
	return true;
}

void CScenesEditorDlg::UpdateSceneList()
{
	NV_SCENEMGR_EnumAllScenes(NV_SCENE_CLASSIFY_MEDICAL|NV_SCENE_CLASSIFY_INDUSTRAL|NV_SCENE_CLASSIFY_CUSTOM, &m_pSceneItems, &m_iItemCnt);

	m_listScenes.DeleteAllItems();

	if (m_pSceneItems != nullptr && m_iItemCnt > 0)
	{
		int i = 0;
		char arrTmp[32] = "";
		for (i = 0;i < m_iItemCnt;i++)
		{
			_snprintf(arrTmp, 32, "%d", i + 1);
			m_listScenes.InsertItem(i, _T("")); // 插入行
			m_listScenes.SetItemText(i, 0, arrTmp);

			// 来源
			if (NV_SCENE_CREATOR_DEFAULT == m_pSceneItems[i]._cSceneCreator)
			{
				_snprintf(arrTmp, 32, "%s", GetLangText("Default","预置"));
			}
			else
			{
				_snprintf(arrTmp, 32, "%s", GetLangText("Custom","自定义"));
			}
			m_listScenes.SetItemText(i, 1, arrTmp);
			// 名称
			m_listScenes.SetItemText(i, 2, m_pSceneItems[i]._arrName);
			// 分类
			if (NV_SCENE_CLASSIFY_MEDICAL == m_pSceneItems[i]._cClassify)
			{
				_snprintf(arrTmp, 32, "%s", GetLangText("Medical","医疗"));
			}
			else if(NV_SCENE_CLASSIFY_INDUSTRAL == m_pSceneItems[i]._cClassify)
			{
				_snprintf(arrTmp, 32, "%s", GetLangText("Industry","工业"));
			}
			else
			{
				_snprintf(arrTmp, 32, "%s", GetLangText("Custom Type","自定义类型"));
			}
			m_listScenes.SetItemText(i, 3, arrTmp);
		}
	}
}

void CScenesEditorDlg::OnBnClickedScenesetBtnclose()
{
	if(m_hCurDet != nullptr)
	{
		NV_StopAcq(m_hCurDet);
		NV_CloseDet(m_hCurDet);
		NV_DestoryDetectorInstance(m_hCurDet);
		m_hCurDet = nullptr;
	}
	// TODO: 在此添加控件通知处理程序代码
	CDialog::OnOK();
}


void CScenesEditorDlg::OnBnClickedScenesetBtnedit()
{
	if (m_hCurDet == nullptr)
	{
		return;
	}

	// TODO: 在此添加控件通知处理程序代码
	int iSel = m_listScenes.GetSelectionMark();

	if (iSel >= 0 && iSel < m_iItemCnt)
	{
		// 如果是缺省的不允许编辑
		if (m_pSceneItems[iSel]._cSceneCreator == NV_SCENE_CREATOR_DEFAULT)
		{
			AfxMessageBox(GetLangText("Default scene cannot be edit","缺省场景不允许编辑"));
			return;
		}

		SCENE_ITEM stItem;
		CDlgSceneItemEdit dlgEdit;
		dlgEdit.m_eLang = m_eLang;
		memcpy(&stItem, &m_pSceneItems[iSel], sizeof(SCENE_ITEM));
		dlgEdit.SetSceneItem(&stItem);
		if (IDOK == dlgEdit.DoModal())
		{
			dlgEdit.GetSceneItem(&stItem);
			NV_SCENEMGR_ModifyScene(m_hCurDet, m_pSceneItems[iSel]._iSceneID, &stItem);
			//刷新列表显示
			this->UpdateSceneList();
			//
		}
	}
}


void CScenesEditorDlg::OnBnClickedScenesetBtndel()
{
	if (m_hCurDet == nullptr)
	{
		return;
	}
	// TODO: 在此添加控件通知处理程序代码
	int iSel = m_listScenes.GetSelectionMark();

	if (iSel >= 0 && iSel < m_iItemCnt)
	{
		// 如果是缺省的不允许编辑
		if (m_pSceneItems[iSel]._cSceneCreator == NV_SCENE_CREATOR_DEFAULT)
		{
			AfxMessageBox(GetLangText("Default scene cannot be delete","缺省场景不允许删除"));
			return;
		}

		NV_SCENEMGR_DeleteScene(m_hCurDet, m_pSceneItems[iSel]._iSceneID);

		this->UpdateSceneList();
	}
}


void CScenesEditorDlg::OnBnClickedScenesetBtnnew()
{
	if (m_hCurDet == nullptr)
	{
		return;
	}
	// TODO: 在此添加控件通知处理程序代码
	SCENE_ITEM stItem;
	memset(&stItem, 0, sizeof(SCENE_ITEM));

	strcpy(stItem._arrName, "DefaultName");
	stItem._cClassify = NV_SCENE_CLASSIFY_MEDICAL;
	stItem._cSceneCreator = NV_SCENE_CREATOR_CUSTOM;

	CDlgSceneItemEdit dlgEdit;

	dlgEdit.SetSceneItem(&stItem);
	if (IDOK == dlgEdit.DoModal())
	{
		NV_SCENE_ID uId = 0;
		dlgEdit.GetSceneItem(&stItem);
		NV_SCENEMGR_SaveScene(m_hCurDet, &stItem, &uId);
		//刷新列表显示
		this->UpdateSceneList();
		//
	}
}


void CScenesEditorDlg::OnBnClickedScenesetBtncopy()
{
	if (m_hCurDet == nullptr)
	{
		return;
	}
	// TODO: 在此添加控件通知处理程序代码
	int iSel = m_listScenes.GetSelectionMark();

	if (iSel >= 0 && iSel < m_iItemCnt)
	{
		SCENE_ITEM stItem;
		CDlgSceneItemEdit dlgEdit;
		memcpy(&stItem, &m_pSceneItems[iSel], sizeof(SCENE_ITEM));
		strncat(stItem._arrName, "_copy", 63);
		stItem._cSceneCreator = NV_SCENE_CREATOR_CUSTOM;
		dlgEdit.SetSceneItem(&stItem);
		if (IDOK == dlgEdit.DoModal())
		{
			NV_SCENE_ID uId = 0;
			dlgEdit.GetSceneItem(&stItem);
			NV_SCENEMGR_SaveScene(m_hCurDet, &stItem, &uId);
			//刷新列表显示
			this->UpdateSceneList();
			//
		}
	}
}

