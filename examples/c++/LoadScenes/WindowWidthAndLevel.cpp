#include "stdafx.h"
#include "WindowWidthAndLevel.h"

CWindowWidthAndLevel::CWindowWidthAndLevel() : m_iWindowWidth(0), m_iWindowLevel(0)
{
	memset(m_wLut, 0, sizeof(m_wLut));
	memset(m_byLut, 0, sizeof(m_byLut));
}

bool CWindowWidthAndLevel::CalculateWidthAndLevel(const vector<unsigned short>& vImageBuffer)
{
	if (vImageBuffer.empty())
	{
		return false;
	}

	int iSize = vImageBuffer.size();
	int max_gray = 65535;
	unsigned short arrayGrayCnt[65536] = {0};
	vector<unsigned short> vGrayVal;
	double dGraySum = 0.0;

	int iValue = 0;
	for (int i = 0; i < iSize; ++i)
	{
		iValue = vImageBuffer[i];
		dGraySum += iValue;
		arrayGrayCnt[iValue]++;
	}

	for (int i = 0; i <= max_gray; ++i)
	{
		if (arrayGrayCnt[i])
		{
			vGrayVal.push_back(i);
		}
	}

	if (vGrayVal.size() > 0)
	{
		sort(vGrayVal.begin(), vGrayVal.end());
		int iMissCnt = vGrayVal.size() * 0.1;
		m_iWindowWidth = abs(vGrayVal[vGrayVal.size() - iMissCnt] - vGrayVal[iMissCnt]);
	}
	else
	{
		m_iWindowWidth = 200;
	}

	m_iWindowLevel = dGraySum / iSize;

	return true;
}

bool CWindowWidthAndLevel::CalculateByLut()
{
	if (m_iWindowWidth == 0 || m_iWindowLevel == 0)
	{
		return false;
	}

	int max_gray = 65535;

	double dValue = 0;
	long a = m_iWindowLevel - m_iWindowWidth / 2;
	for (int i = 0; i <= max_gray; ++i)
	{
		dValue = (double)(i - a) / (double)m_iWindowWidth * max_gray + 0.5;
		if (dValue < 0)
		{
			dValue = 0;
		}
		if (dValue > max_gray)
		{
			dValue = max_gray;
		}
		m_wLut[i] = (unsigned short)dValue;
	}

	for (int i = 0; i <= max_gray; ++i)
	{
		m_byLut[i] = m_wLut[i] >> 8;
	}

	return true;
}