using System;
using System.Globalization;

// Token: 0x020001B0 RID: 432
[GAttribute18(1)]
[GAttribute17(0)]
public sealed class GClass222 : GInterface11
{
	// Token: 0x06000DE1 RID: 3553 RVA: 0x0005FAD0 File Offset: 0x0005DCD0
	private GClass238<string, object> Method11691(object object_0)
	{
		GClass104 gclass = object_0 as GClass104;
		if (gclass == null)
		{
			GClass103 gclass2 = object_0 as GClass103;
			if (gclass2 == null)
			{
				throw new GException0("The DefaultReferenceResolver can only be used internally.");
			}
			gclass = gclass2.Method1809();
		}
		return gclass.Method4116();
	}

	// Token: 0x06000DE2 RID: 3554 RVA: 0x0005FB08 File Offset: 0x0005DD08
	public object Method11692(object object_0, string string_0)
	{
		object result;
		this.Method11691(object_0).Method13500(string_0, out result);
		return result;
	}

	// Token: 0x06000DE3 RID: 3555 RVA: 0x0005FB28 File Offset: 0x0005DD28
	public string Method11693(object object_0, object object_1)
	{
		GClass238<string, object> gclass = this.Method11691(object_0);
		string text;
		if (!gclass.Method13501(object_1, out text))
		{
			this.number++;
			text = this.number.ToString(CultureInfo.InvariantCulture);
			gclass.Method13499(text, object_1);
		}
		return text;
	}

	// Token: 0x06000DE4 RID: 3556 RVA: 0x0000F2DE File Offset: 0x0000D4DE
	public void Method11694(object object_0, string string_0, object object_1)
	{
		this.Method11691(object_0).Method13499(string_0, object_1);
	}

	// Token: 0x06000DE5 RID: 3557 RVA: 0x0005FB70 File Offset: 0x0005DD70
	public bool Method11695(object object_0, object object_1)
	{
		string text;
		return this.Method11691(object_0).Method13501(object_1, out text);
	}

	// Token: 0x040006D2 RID: 1746
	private int number;
}
