#pragma once

#include "../../../inc/nvTypes.h"
#include "../../../inc/nvDentalDet.h"
#include <vector>
#include <algorithm>
using namespace std;

class CWindowWidthAndLevel
{
public:
	CWindowWidthAndLevel();

public:
	//函数：根据图像源数据计算窗宽窗位
	//PARAM1：图像源数据
	bool CalculateWidthAndLevel(const vector<unsigned short>& vImageBuffer);

	bool CalculateByLut();

public:
	//窗宽
	int m_iWindowWidth;
	//窗位
	int m_iWindowLevel;
	int m_wLut[65536];
	int m_byLut[65536];
};