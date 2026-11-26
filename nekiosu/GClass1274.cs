using System;
using System.Text;

// Token: 0x02000973 RID: 2419
public sealed class GClass1274
{
	// Token: 0x06004419 RID: 17433 RVA: 0x00030BE6 File Offset: 0x0002EDE6
	internal GClass1274()
	{
	}

	// Token: 0x0600441A RID: 17434 RVA: 0x001BAF00 File Offset: 0x001B9100
	internal GClass1274(Exception exception_1)
	{
		this.exception_0 = exception_1;
		this.string_3 = exception_1.GetType().ToString();
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string text in exception_1.ToString().Split(new char[]
		{
			'\n'
		}))
		{
			if (text.Contains("Microsoft.Xna.Framework.Game.Tick"))
			{
				break;
			}
			stringBuilder.AppendLine(text.Trim(new char[]
			{
				'\r'
			}));
		}
		this.string_2 = stringBuilder.ToString();
	}

	// Token: 0x040031EC RID: 12780
	internal string string_0 = string.Empty;

	// Token: 0x040031ED RID: 12781
	internal string string_1 = string.Empty;

	// Token: 0x040031EE RID: 12782
	internal string string_2 = string.Empty;

	// Token: 0x040031EF RID: 12783
	public string string_3 = string.Empty;

	// Token: 0x040031F0 RID: 12784
	public Exception exception_0;

	// Token: 0x040031F1 RID: 12785
	public byte[] byte_0;

	// Token: 0x040031F2 RID: 12786
	internal bool bool_0;
}
