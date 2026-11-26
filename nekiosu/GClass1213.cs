using System;

// Token: 0x020008B2 RID: 2226
public sealed class GClass1213 : GClass1208
{
	// Token: 0x06003FB3 RID: 16307 RVA: 0x0019BA70 File Offset: 0x00199C70
	public GClass1213()
	{
		base.method_2(new GStruct84(244f, 30f));
		this.gclass1360_1 = GClass757.smethod_0(GClass651.smethod_25());
		this.gclass1360_1.genum196_0 = (GEnum196)6;
		this.gclass1360_1.gstruct84_2 = new GStruct84(0.5f, 0.5f);
		this.gclass1360_1.gstruct84_1 = new GStruct84(base.method_1().X / 2f, base.method_1().Y / 2f);
		this.gclass1360_1.bool_1 = true;
		this.gclass1360_1.method_2(new EventHandler(GClass1213.GClass1206.instance.method_0));
		this.gclass1405_0.method_11(this.gclass1360_1);
	}

	// Token: 0x06003FB4 RID: 16308 RVA: 0x0002D889 File Offset: 0x0002BA89
	public override void Dispose()
	{
		base.Dispose();
		this.gclass1360_1.Dispose();
	}

	// Token: 0x04002E8F RID: 11919
	private GClass1360 gclass1360_1;

	// Token: 0x020008B3 RID: 2227
	[Serializable]
	public sealed class GClass1206
	{
		// Token: 0x06003FB5 RID: 16309 RVA: 0x0002D89C File Offset: 0x0002BA9C
		internal void method_0(object sender, EventArgs e)
		{
			GClass1187.gclass582_0.method_44();
		}

		// Token: 0x04002E90 RID: 11920
		public static readonly GClass1213.GClass1206 instance = new GClass1213.GClass1206();

		// Token: 0x04002E91 RID: 11921
		public static EventHandler logoutCallback;
	}
}
