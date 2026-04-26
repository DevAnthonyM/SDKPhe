// DlgSceneItemEdit.cpp : 实现文件
//

#include "stdafx.h"
#include "DlgSceneItemEdit.h"
#include "afxdialogex.h"


// CDlgSceneItemEdit 对话框

CString vItemNameEn[NV_SCENEITEM_TOTAL] = {
	_T("Acq Mode"), 
	_T("Shutter Mode"),
	_T("Binning Mode"),
	_T("Gain"),
	_T("ROI OffsetX"),
	_T("ROI OffsetY"),
	_T("ROI Width"),
	_T("ROI Height"),
	_T("Max Acq Frame"),
	_T("Acq Speed Ctrl Mode"),
	_T("Acq Speed Ctrl Param"),
	_T("Offset Correct"),
	_T("Gain Correct"),
	_T("Defect Correct")
};

CString vItemNameCn[NV_SCENEITEM_TOTAL] = {
	_T("采集模式"), 
	_T("快门模式"),
	_T("Binning模式"),
	_T("增益档位"),
	_T("ROI X偏置"),
	_T("ROI Y偏置"),
	_T("ROI 宽度"),
	_T("ROI 高度"),
	_T("最大采集帧数"),
	_T("采集速度控制模式"),
	_T("采集速度控制参数"),
	_T("暗场校正"),
	_T("亮场校正"),
	_T("坏点校正")
};

CString vItemDescEn[NV_SCENEITEM_TOTAL] = {
	_T("Acq Mode\n\n 0:Continue\n 1:Falling Edge Trigger\n 2:Snapshot Trigger"), 
	_T("Shutter Mode\n\n 0:Rolling Shutter\n 1:Global Shutter"),
	_T("Binning Mode\n\n 0:Binning 1x1\n 1:Binning 2x2\n 2:Binning 3x3\n 3:Binning 4x4"),
	_T("Gain\n\n The parameter range is 0~3.\n 0:Gain4(Max Gain, Min DR)\n 1:Gain3\n 2:Gain2\n 3:Gain1(Min Gain, Max DR）"),
	_T("ROI OffsetX\n\n Image X offset"),
	_T("ROI OffsetY\n\n Image Y offset"),
	_T("ROI Width\n\n Image width"),
	_T("ROI Height\n\n Image height"),
	_T("Max Acq Frame\n\n The parameter range is 0~10000.If set to 0,no limit."),
	_T("Acq Speed Ctrl Mode\n\n 0:Ctrl with exptime\n 1:Ctrl with FPS"),
	_T("Acq Speed Ctrl Param\n\n If set ctrl mode to 0，it is the exposure time,the unit of exposure time is 0.1ms\n If set ctrl mode to 1,It is the frame rate"),
	_T("Offset Correct\n\n 0:Disable\n 1:Enable"),
	_T("Gain Correct\n\n 0:Disable\n 1:Enable"),
	_T("Defect Correct\n\n 0:Disable\n 1:Enable")
};

CString vItemDescCn[NV_SCENEITEM_TOTAL] = {
	_T("采集模式\n\n 0:Continue\n 1:Falling Edge Trigger\n 2:Snapshot Trigger"), 
	_T("快门模式\n\n 0:Rolling Shutter\n 1:Global Shutter"),
	_T("Binning模式\n\n 0:Binning 1x1\n 1:Binning 2x2\n 2:Binning 3x3\n 3:Binning 4x4"),
	_T("增益档位\n\n 参数范围是 0~3.\n 0:Gain4(最大增益档位， 最小动态范围)\n 1:Gain3\n 2:Gain2\n 3:Gain1(最小增益档位， 最大动态范围）"),
	_T("ROI X偏置\n\n 图像X方向偏置"),
	_T("ROI Y偏置\n\n 图像Y方向偏置"),
	_T("ROI 宽度\n\n 图像宽度"),
	_T("ROI 高度\n\n 图像高度"),
	_T("最大采集帧数\n\n 参数范围是0~10000.如果设置为0，表示不限制"),
	_T("采集速度控制模式\n\n 0:通过曝光时间进行控制\n 1:通过FPS进行控制"),
	_T("采集速度控制参数\n\n 如果控制模式设置为0，参数为曝光时间,它的单位是0.1ms\n 如果控制模式设置为1,参数为FPS"),
	_T("暗场校正\n\n 0:关闭\n 1:开启"),
	_T("亮场校正\n\n 0:关闭\n 1:开启"),
	_T("坏点校正\n\n 0:关闭\n 1:开启")
};

IMPLEMENT_DYNAMIC(CDlgSceneItemEdit, CDialog)

CDlgSceneItemEdit::CDlgSceneItemEdit(CWnd* pParent /*=NULL*/)
	: CDialog(CDlgSceneItemEdit::IDD, pParent)
{
	m_iClickIndex = -1;
}

CDlgSceneItemEdit::~CDlgSceneItemEdit()
{
}

void CDlgSceneItemEdit::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);

	DDX_Control(pDX, IDC_SCENESET_EDIT_SCENENAME, m_editSceneName);
	DDX_Control(pDX, IDC_SCENESET_CMB_CLASSIFY, m_cmbSceneClassify);
	DDX_Control(pDX, IDC_SCENESET_APPLIST, m_listAppItem);
	DDX_Control(pDX, IDC_SCENESET_BAKLIST, m_listBakItem);
	DDX_Control(pDX, IDC_SCENESET_EDITITEMVAL, m_editItemVal);


}


BEGIN_MESSAGE_MAP(CDlgSceneItemEdit, CDialog)
	ON_NOTIFY(LVN_ITEMCHANGED, IDC_SCENESET_APPLIST, OnAppItemchangedList)
	ON_NOTIFY(LVN_ITEMCHANGED, IDC_SCENESET_BAKLIST, OnBakItemchangedList)
	ON_BN_CLICKED(IDC_SCENEEDIT_BTNCANCEL, &CDlgSceneItemEdit::OnBnClickedSceneeditBtncancel)
	ON_BN_CLICKED(IDC_SCENEEDIT_BTN_OK, &CDlgSceneItemEdit::OnBnClickedSceneeditBtnOk)
	ON_BN_CLICKED(IDC_SCENESET_ADDITEM, &CDlgSceneItemEdit::OnBnClickedScenesetAdditem)
	ON_BN_CLICKED(IDC_SCENESET_DELITEM, &CDlgSceneItemEdit::OnBnClickedScenesetDelitem)
	ON_EN_CHANGE(IDC_SCENESET_EDITITEMVAL, &CDlgSceneItemEdit::OnSceneItemParamChange)
END_MESSAGE_MAP()


// CDlgSceneItemEdit 消息处理程序

BOOL CDlgSceneItemEdit::OnInitDialog()
{
	CDialog::OnInitDialog();
	this->TranslateDisplayContent();

	//
	m_cmbSceneClassify.AddString(GetLangText("Medical","医疗"));
	m_cmbSceneClassify.AddString(GetLangText("Industry","工业"));
	m_cmbSceneClassify.AddString(GetLangText("Custom","自定义"));
	//
	this->UpdateDisplay();
	//
	return TRUE;
}

void CDlgSceneItemEdit::UpdateDisplay()
{
	//更新显示
	// 名称
	m_editSceneName.SetWindowTextA(m_stSceneItem._arrName);
	// 分类
	switch (m_stSceneItem._cClassify)
	{
	case NV_SCENE_CLASSIFY_MEDICAL:
		{
			m_cmbSceneClassify.SetCurSel(0);
		}
		break;
	case NV_SCENE_CLASSIFY_INDUSTRAL:
		{
			m_cmbSceneClassify.SetCurSel(1);
		}
		break;
	case NV_SCENE_CLASSIFY_CUSTOM:
		{
			m_cmbSceneClassify.SetCurSel(2);
		}
		break;
	default:
		{
			m_cmbSceneClassify.SetCurSel(0);
		}
		break;
	}
	//
	this->UpdateList();
}

void CDlgSceneItemEdit::UpdateList()
{
	m_listAppItem.DeleteAllItems();
	m_listBakItem.DeleteAllItems();
	m_iClickIndex = -1;
	//
	int i = 0;
	int iDataCnt = 0;
	for (i = 0; i < NV_SCENEITEM_TOTAL;i++)
	{
		if (m_stSceneItem._stAcqParam._stCells[i]._bValid != false)
		{
			// 加入选择列表中
			iDataCnt = m_listAppItem.GetItemCount();
			m_listAppItem.InsertItem(iDataCnt, GetLangText(vItemNameEn[i], vItemNameCn[i]));
			m_listAppItem.SetItemData(iDataCnt, i);
		}
		else
		{
			// 加入备选列表中
			iDataCnt = m_listBakItem.GetItemCount();
			m_listBakItem.InsertItem(iDataCnt, GetLangText(vItemNameEn[i], vItemNameCn[i]));
			m_listBakItem.SetItemData(iDataCnt, i);
		}
	}

	m_editItemVal.SetWindowTextA("");
	CWnd * pLableWnd = GetDlgItem(IDC_SCENESET_EDIT_LABELDESC);
	if (pLableWnd != nullptr)
	{
		pLableWnd->SetWindowTextA("");
	}
}

const char * CDlgSceneItemEdit::GetLangText(const char * en,const char * cn)
{
	return (NV_ENGLISH == m_eLang ? en : cn);
}

void CDlgSceneItemEdit::TranslateDisplayContent(void)
{
	CWnd * pWnd = nullptr;

	this->SetWindowTextA(GetLangText("Scene Item Editor","场景条目编辑"));

	pWnd = GetDlgItem(IDC_SCENESET_SCENENAME);
	if (pWnd != nullptr)
	{
		pWnd->SetWindowTextA(GetLangText("Scene Name","场景名称"));
	}

	pWnd = GetDlgItem(IDC_SCENESET_LIST_SCENECLASSIFY);
	if (pWnd != nullptr)
	{
		pWnd->SetWindowTextA(GetLangText("Scene Classify","场景分类"));
	}

	pWnd = GetDlgItem(IDC_SCENESET_ITEMAPP);
	if (pWnd != nullptr)
	{
		pWnd->SetWindowTextA(GetLangText("Application Configuration","启用的配置"));
	}

	pWnd = GetDlgItem(IDC_SCENESET_ITEMBAK);
	if (pWnd != nullptr)
	{
		pWnd->SetWindowTextA(GetLangText("Alternative Configuration","备选的配置"));
	}

	pWnd = GetDlgItem(IDC_SCENESET_LABELITEMVAL);
	if (pWnd != nullptr)
	{
		pWnd->SetWindowTextA(GetLangText("Item Value","选项值"));
	}

	pWnd = GetDlgItem(IDC_SCENESET_DELITEM);
	if (pWnd != nullptr)
	{
		pWnd->SetWindowTextA(GetLangText("Remove--->","删除--->"));
	}

	pWnd = GetDlgItem(IDC_SCENESET_ADDITEM);
	if (pWnd != nullptr)
	{
		pWnd->SetWindowTextA(GetLangText("<--- Add","<--- 添加"));
	}

	pWnd = GetDlgItem(IDC_SCENEEDIT_BTN_OK);
	if (pWnd != nullptr)
	{
		pWnd->SetWindowTextA(GetLangText("OK","确定"));
	}

	pWnd = GetDlgItem(IDC_SCENEEDIT_BTNCANCEL);
	if (pWnd != nullptr)
	{
		pWnd->SetWindowTextA(GetLangText("Cancel","取消"));
	}
}

void CDlgSceneItemEdit::SetSceneItem(SCENE_ITEM * pItem)
{
	if (nullptr == pItem)
	{
		return;
	}

	memcpy(&m_stSceneItem, pItem, sizeof(SCENE_ITEM));
}

void CDlgSceneItemEdit::GetSceneItem(SCENE_ITEM * pItem)
{
	if (nullptr == pItem)
	{
		return;
	}

	memcpy(pItem, &m_stSceneItem, sizeof(SCENE_ITEM));
}

void CDlgSceneItemEdit::OnAppItemchangedList(NMHDR* pNMHDR, LRESULT* pResult)
{
	if (nullptr == pNMHDR)
	{
		return;
	}
	NMLISTVIEW* pNMLV= (NMLISTVIEW*)pNMHDR; 

	// TODO: Add your control notification handler code here 

	if(LVIF_STATE == pNMLV->uChanged && (pNMLV->uNewState & LVIS_FOCUSED) && (pNMLV->uNewState & LVIS_SELECTED))
	{ 
		int iSel = pNMLV->iItem;
		if (iSel < 0)
		{
			return;
		}
		int iItemIndex = pNMLV->lParam;
		if (iItemIndex < 0 || iItemIndex >= NV_SCENEITEM_TOTAL)
		{
			return;
		}

		m_iClickIndex = iItemIndex;
		// 显示提示信息
		CWnd * pItemWnd = GetDlgItem(IDC_SCENESET_EDIT_LABELDESC);
		if (pItemWnd != nullptr)
		{
			pItemWnd->SetWindowTextA(GetLangText(vItemDescEn[iItemIndex], vItemDescCn[iItemIndex]));
		}

		char arrTmp[32] = "";
		_snprintf(arrTmp, 32, "%d", m_stSceneItem._stAcqParam._stCells[iItemIndex]._uParam);
		m_editItemVal.SetWindowTextA(arrTmp);
	} 
}

void CDlgSceneItemEdit::OnBakItemchangedList(NMHDR* pNMHDR, LRESULT* pResult)
{
	if (nullptr == pNMHDR)
	{
		return;
	}
	NMLISTVIEW* pNMLV= (NMLISTVIEW*)pNMHDR; 

	// TODO: Add your control notification handler code here 

	if(LVIF_STATE == pNMLV->uChanged && (pNMLV->uNewState & LVIS_FOCUSED) && (pNMLV->uNewState & LVIS_SELECTED))
	{ 
		int iSel = pNMLV->iItem;
		if (iSel < 0)
		{
			return;
		}

		int iItemIndex = pNMLV->lParam;
		if (iItemIndex < 0 || iItemIndex >= NV_SCENEITEM_TOTAL)
		{
			return;
		}

		m_iClickIndex = iItemIndex;
		//
		CWnd * pItemWnd = GetDlgItem(IDC_SCENESET_EDIT_LABELDESC);
		if (pItemWnd != nullptr)
		{
			pItemWnd->SetWindowTextA(GetLangText(vItemDescEn[iItemIndex], vItemDescCn[iItemIndex]));
		}

		char arrTmp[32] = "";
		_snprintf(arrTmp, 32, "%d", m_stSceneItem._stAcqParam._stCells[iItemIndex]._uParam);
		m_editItemVal.SetWindowTextA(arrTmp);
	}
}

void CDlgSceneItemEdit::OnBnClickedSceneeditBtncancel()
{
	// TODO: 在此添加控件通知处理程序代码
	CDialog::OnCancel();
}


void CDlgSceneItemEdit::OnBnClickedSceneeditBtnOk()
{
	// 检查名字是否为空
	char arrTmp[64] = "";
	m_editSceneName.GetWindowTextA(arrTmp, 64);
	if (strlen(arrTmp) <= 0)
	{
		AfxMessageBox(GetLangText("Scene name cannot be empty","场景名字不能为空"));
		return;
	}
	// 场景名称
	strncpy(m_stSceneItem._arrName, arrTmp, 63);
	// 场景分类
	int iClassify = m_cmbSceneClassify.GetCurSel();
	switch (iClassify)
	{
	case 0:
		{
			m_stSceneItem._cClassify = NV_SCENE_CLASSIFY_MEDICAL;
		}
		break;
	case 1:
		{
			m_stSceneItem._cClassify = NV_SCENE_CLASSIFY_INDUSTRAL;
		}
		break;
	case 2:
		{
			m_stSceneItem._cClassify = NV_SCENE_CLASSIFY_CUSTOM;
		}
		break;
	default:
		{
			m_stSceneItem._cClassify = NV_SCENE_CLASSIFY_MEDICAL;
		}
		break;
	}

	// TODO: 在此添加控件通知处理程序代码
	CDialog::OnOK();
}


void CDlgSceneItemEdit::OnBnClickedScenesetAdditem()
{
	// TODO: 在此添加控件通知处理程序代码
	int iSel = m_listBakItem.GetSelectionMark();
	if (iSel < 0)
	{
		return;
	}

	int iItemIndex = m_listBakItem.GetItemData(iSel);
	if(iItemIndex < 0 || iItemIndex >= NV_SCENEITEM_TOTAL)
	{
		return;
	}

	m_stSceneItem._stAcqParam._stCells[iItemIndex]._bValid = true;
	this->UpdateList();

}


void CDlgSceneItemEdit::OnBnClickedScenesetDelitem()
{
	// TODO: 在此添加控件通知处理程序代码
	int iSel = m_listAppItem.GetSelectionMark();
	if (iSel < 0)
	{
		return;
	}

	int iItemIndex = m_listAppItem.GetItemData(iSel);
	if(iItemIndex < 0 || iItemIndex >= NV_SCENEITEM_TOTAL)
	{
		return;
	}

	m_stSceneItem._stAcqParam._stCells[iItemIndex]._bValid = false;
	this->UpdateList();
}

void CDlgSceneItemEdit::OnSceneItemParamChange()
{
	if (m_iClickIndex < 0 || m_iClickIndex >= NV_SCENEITEM_TOTAL)
	{
		return;
	}

	char arrTmp[32] = "";
	m_editItemVal.GetWindowTextA(arrTmp, 32);
	long iParam = atol(arrTmp);
	if (iParam >= 0)
	{
		m_stSceneItem._stAcqParam._stCells[m_iClickIndex]._uParam = (long long)iParam;
	}

}
