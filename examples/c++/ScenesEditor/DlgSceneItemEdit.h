#pragma once
#include "resource.h"

#include "../../../inc/nvTypes.h"
#include "../../../inc/nvDentalDet.h"
#include "../../../inc/nvSceneMgrType.h"
#include "../../../inc/nvCFPDSceneMgr.h"


// CDlgSceneItemEdit 对话框

class CDlgSceneItemEdit : public CDialog
{
	DECLARE_DYNAMIC(CDlgSceneItemEdit)

public:
	CDlgSceneItemEdit(CWnd* pParent = NULL);   // 标准构造函数
	virtual ~CDlgSceneItemEdit();

// 对话框数据
	enum { IDD = IDD_DLG_SCENEITEMEDIT };
public:
	void SetSceneItem(SCENE_ITEM * pItem);
	void GetSceneItem(SCENE_ITEM * pItem);
protected:
	virtual BOOL OnInitDialog();
	void UpdateDisplay();
	void UpdateList();
	const char * GetLangText(const char * en,const char * cn);
	void TranslateDisplayContent(void);
public:
	NV_LANGUAGE m_eLang;
protected:
	CEdit m_editSceneName;
	CComboBox m_cmbSceneClassify;
	CListCtrl m_listAppItem;
	CListCtrl m_listBakItem;
	CEdit m_editItemVal;

	SCENE_ITEM m_stSceneItem;

	int m_iClickIndex;
protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV 支持

	DECLARE_MESSAGE_MAP()
public:
	afx_msg void OnAppItemchangedList(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnBakItemchangedList(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnSceneItemParamChange();
	afx_msg void OnBnClickedSceneeditBtncancel();
	afx_msg void OnBnClickedSceneeditBtnOk();
	afx_msg void OnBnClickedScenesetAdditem();
	afx_msg void OnBnClickedScenesetDelitem();
};
