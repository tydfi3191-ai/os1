using System;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

// Token: 0x020002EC RID: 748
[ComVisible(false)]
public sealed class GClass418
{
	// Token: 0x06001667 RID: 5735 RVA: 0x00006D4B File Offset: 0x00004F4B
	private GClass418()
	{
	}

	// Token: 0x06001668 RID: 5736 RVA: 0x000142C9 File Offset: 0x000124C9
	public static int GetNumber3101_4008()
	{
		return GClass418.number3;
	}

	// Token: 0x06001669 RID: 5737 RVA: 0x000142D0 File Offset: 0x000124D0
	public static void Method4009(int int_0)
	{
		if (int_0 < 0 || int_0 > 65535 || int_0 == 1 || int_0 == 2 || int_0 == 3 || int_0 == 42)
		{
			throw new ArgumentOutOfRangeException("#=zUkSU2UA=");
		}
		GClass418.number3 = int_0;
	}

	// Token: 0x0600166A RID: 5738 RVA: 0x00014300 File Offset: 0x00012500
	public static string Method4010(byte[] byte_0, int int_0)
	{
		if (byte_0 == null)
		{
			return string.Empty;
		}
		return Encoding.GetEncoding(GClass418.GetNumber3101_4008()).GetString(byte_0, 0, int_0);
	}

	// Token: 0x0600166B RID: 5739 RVA: 0x0001431D File Offset: 0x0001251D
	public static string Method4010(byte[] byte_0)
	{
		if (byte_0 == null)
		{
			return string.Empty;
		}
		return GClass418.Method4010(byte_0, byte_0.Length);
	}

	// Token: 0x0600166C RID: 5740 RVA: 0x00014331 File Offset: 0x00012531
	public static string Method4012(int int_0, byte[] byte_0, int int_1)
	{
		if (byte_0 == null)
		{
			return string.Empty;
		}
		if ((int_0 & 2048) != 0)
		{
			return Encoding.UTF8.GetString(byte_0, 0, int_1);
		}
		return GClass418.Method4010(byte_0, int_1);
	}

	// Token: 0x0600166D RID: 5741 RVA: 0x0001435A File Offset: 0x0001255A
	public static string Method4012(int int_0, byte[] byte_0)
	{
		if (byte_0 == null)
		{
			return string.Empty;
		}
		if ((int_0 & 2048) != 0)
		{
			return Encoding.UTF8.GetString(byte_0, 0, byte_0.Length);
		}
		return GClass418.Method4010(byte_0, byte_0.Length);
	}

	// Token: 0x0600166E RID: 5742 RVA: 0x00014387 File Offset: 0x00012587
	public static byte[] Method4014(string string_0)
	{
		if (string_0 == null)
		{
			return new byte[0];
		}
		return Encoding.GetEncoding(GClass418.GetNumber3101_4008()).GetBytes(string_0);
	}

	// Token: 0x0600166F RID: 5743 RVA: 0x000143A3 File Offset: 0x000125A3
	public static byte[] Method4014(int int_0, string string_0)
	{
		if (string_0 == null)
		{
			return new byte[0];
		}
		if ((int_0 & 2048) != 0)
		{
			return Encoding.UTF8.GetBytes(string_0);
		}
		return GClass418.Method4014(string_0);
	}

	// Token: 0x04000A82 RID: 2690
	private static int number3 = (Thread.CurrentThread.CurrentCulture.TextInfo.OEMCodePage == 1 || Thread.CurrentThread.CurrentCulture.TextInfo.OEMCodePage == 2 || Thread.CurrentThread.CurrentCulture.TextInfo.OEMCodePage == 3 || Thread.CurrentThread.CurrentCulture.TextInfo.OEMCodePage == 42) ? 437 : Thread.CurrentThread.CurrentCulture.TextInfo.OEMCodePage;
}
