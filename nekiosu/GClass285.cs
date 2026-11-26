using System;

// Token: 0x0200020A RID: 522
[GAttribute18(1)]
[GAttribute17(0)]
public static class GClass285
{
	// Token: 0x0600107A RID: 4218 RVA: 0x0006703C File Offset: 0x0006523C
	public static int IndexOf(this GStruct33 gstruct33_0, char char_0, int int_0, int int_1)
	{
		int num = Array.IndexOf<char>(gstruct33_0.GetCharArray9358_11931(), char_0, gstruct33_0.GetNumber9359_11932() + int_0, int_1);
		if (num == -1)
		{
			return -1;
		}
		return num - gstruct33_0.GetNumber9359_11932();
	}

	// Token: 0x0600107B RID: 4219 RVA: 0x00067070 File Offset: 0x00065270
	public static bool StartsWith(this GStruct33 gstruct33_0, string string_0)
	{
		if (string_0.Length > gstruct33_0.GetNumber9360_11933())
		{
			return false;
		}
		char[] charArray9358_ = gstruct33_0.GetCharArray9358_11931();
		for (int i = 0; i < string_0.Length; i++)
		{
			if (string_0[i] != charArray9358_[i + gstruct33_0.GetNumber9359_11932()])
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x0600107C RID: 4220 RVA: 0x000670C0 File Offset: 0x000652C0
	public static bool EndsWith(this GStruct33 gstruct33_0, string string_0)
	{
		if (string_0.Length > gstruct33_0.GetNumber9360_11933())
		{
			return false;
		}
		char[] charArray9358_ = gstruct33_0.GetCharArray9358_11931();
		int num = gstruct33_0.GetNumber9359_11932() + gstruct33_0.GetNumber9360_11933() - string_0.Length;
		for (int i = 0; i < string_0.Length; i++)
		{
			if (string_0[i] != charArray9358_[i + num])
			{
				return false;
			}
		}
		return true;
	}
}
