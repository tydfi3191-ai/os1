using System;

// Token: 0x020008D0 RID: 2256
public sealed class GClass1219 : GClass1208
{
	// Token: 0x060040AB RID: 16555 RVA: 0x001A2020 File Offset: 0x001A0220
	public GClass1219(string string_0)
	{
		this.gclass1367_0 = new GClass1367("nekiosu " + string_0, 12f, new GStruct84(0f, 10f), new GStruct84(244f, 0f), 1f, true, GStruct88.White, true);
		this.gclass1367_0.genum270_0 = (GEnum270)2;
		this.gclass1405_0.method_11(this.gclass1367_0);
		base.method_2(base.method_1() + new GStruct84(0f, 20f));
		base.method_9("version");
	}

	// Token: 0x060040AC RID: 16556 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool IsHeader()
	{
		return true;
	}

	// Token: 0x04002F45 RID: 12101
	private GClass1367 gclass1367_0;

	// Token: 0x020008D1 RID: 2257
	[Serializable]
	public sealed class GClass1230
	{
		// Token: 0x060040AD RID: 16557 RVA: 0x00006E54 File Offset: 0x00005054
		internal void method_0(object sender, EventArgs e)
		{
		}

		// Token: 0x04002F46 RID: 12102
		public static readonly GClass1219.GClass1230 versionLabelCallbacks = new GClass1219.GClass1230();

		// Token: 0x04002F47 RID: 12103
		public static EventHandler eventHandler;
	}
}
