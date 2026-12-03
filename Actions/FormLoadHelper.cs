using System;
using System.Windows.Forms;

internal static class FormLoadHelper
{
	public static void SetNud(NumericUpDown nud, int value)
	{
		if (nud == null)
		{
			return;
		}
		try
		{
			decimal num = value;
			if (num < nud.Minimum)
			{
				Commom.Log("FormLoadHelper: " + nud.Name + " value " + value + " < min " + nud.Minimum + ", clamped");
				num = nud.Minimum;
			}
			else if (num > nud.Maximum)
			{
				Commom.Log("FormLoadHelper: " + nud.Name + " value " + value + " > max " + nud.Maximum + ", clamped");
				num = nud.Maximum;
			}
			nud.Value = num;
		}
		catch (Exception ex)
		{
			Commom.Log("FormLoadHelper.SetNud failed for " + nud.Name + ": " + ex.Message);
		}
	}

	public static void SetCombo(ComboBox cb, int idx)
	{
		if (cb == null)
		{
			return;
		}
		try
		{
			if (idx < 0 || idx >= cb.Items.Count)
			{
				Commom.Log("FormLoadHelper: " + cb.Name + " index " + idx + " out of range (items=" + cb.Items.Count + "), ignored");
				return;
			}
			cb.SelectedIndex = idx;
		}
		catch (Exception ex)
		{
			Commom.Log("FormLoadHelper.SetCombo failed for " + cb.Name + ": " + ex.Message);
		}
	}
}
