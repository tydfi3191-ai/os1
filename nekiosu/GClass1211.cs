using System;
using System.Collections.Generic;

// Token: 0x020008B0 RID: 2224
public sealed class GClass1211<TItem> : GClass1208 where TItem : IComparable
{
	// Token: 0x06003FA5 RID: 16293 RVA: 0x0002D727 File Offset: 0x0002B927
	public GClass1211(GEnum116 genum116_0, IEnumerable<GClass1205> ienumerable_1 = null, GClass1494<TItem> gclass1494_1 = null, EventHandler eventHandler_1 = null) : this(GClass1311.smethod_0(genum116_0), ienumerable_1, gclass1494_1, eventHandler_1)
	{
		base.method_9(genum116_0.ToString());
	}

	// Token: 0x06003FA6 RID: 16294 RVA: 0x0019B81C File Offset: 0x00199A1C
	public GClass1211(string string_0, IEnumerable<GClass1205> ienumerable_1 = null, GClass1494<TItem> gclass1494_1 = null, EventHandler eventHandler_1 = null)
	{
		this.gclass1494_0 = gclass1494_1;
		if (gclass1494_1 != null)
		{
			((GInterface55)gclass1494_1).SubscribeChanged(delegate(object sender, EventArgs e)
			{
				this.gclass1376_0.method_17(this.gclass1494_0.GetBoxedValue(), true);
				base.method_0();
			});
		}
		GClass1367 gclass = new GClass1367(string_0, 12f, GStruct84.Zero, 1f, true, GStruct88.White);
		this.gclass1405_0.method_11(gclass);
		base.method_2(gclass.GetTextSize() + new GStruct84(5f, 0f));
		this.gclass1376_0 = new GClass1376(this.gclass1405_0, string.Empty, new GStruct84(base.method_1().X, 0f), 244f - base.method_1().X, 1f)
		{
			int_0 = 10
		};
		this.gclass1376_0.method_0(new EventHandler(this.method_18));
		this.gclass1376_0.method_1(new EventHandler(this.method_17));
		this.gclass1376_0.gclass1367_0.bool_2 = true;
		if (eventHandler_1 != null)
		{
			this.gclass1376_0.method_0(eventHandler_1);
		}
		if (ienumerable_1 != null)
		{
			foreach (GClass1205 gclass2 in ienumerable_1)
			{
				this.gclass1376_0.method_8(gclass2);
				base.method_9(gclass2.string_0);
			}
		}
		if (gclass1494_1 != null)
		{
			this.gclass1376_0.method_17(gclass1494_1.GetBoxedValue(), true);
		}
		base.method_9(string_0);
	}

	// Token: 0x06003FA7 RID: 16295 RVA: 0x0002D74C File Offset: 0x0002B94C
	internal override bool IsDefaultValue()
	{
		if (!this.bool_2)
		{
			GClass1494<TItem> gclass = this.gclass1494_0;
			return gclass == null || gclass.method_0();
		}
		return true;
	}

	// Token: 0x06003FA8 RID: 16296 RVA: 0x0002D769 File Offset: 0x0002B969
	protected override void ResetToDefault()
	{
		this.gclass1494_0.SetValue(this.gclass1494_0.gparam_1);
		base.ResetToDefault();
		this.gclass1376_0.method_17(this.gclass1494_0.GetBoxedValue(), false);
	}

	// Token: 0x06003FA9 RID: 16297 RVA: 0x0002D79F File Offset: 0x0002B99F
	private void method_17(object sender, EventArgs e)
	{
		base.method_4(this.gclass1376_0.method_2() ? ((float)this.gclass1376_0.list_1.Count * base.method_1().Y) : 0f);
	}

	// Token: 0x06003FAA RID: 16298 RVA: 0x0002D7D8 File Offset: 0x0002B9D8
	private void method_18(object sender, EventArgs e)
	{
		if (this.gclass1494_0 != null)
		{
			this.gclass1494_0.SetBoxedValue(this.gclass1376_0.object_0);
		}
		base.method_4(0f);
	}

	// Token: 0x06003FAB RID: 16299 RVA: 0x0002D803 File Offset: 0x0002BA03
	public override void Dispose()
	{
		base.Dispose();
		GClass1376 gclass = this.gclass1376_0;
		if (gclass != null)
		{
			gclass.method_16();
		}
		GClass1494<TItem> gclass2 = this.gclass1494_0;
		if (gclass2 == null)
		{
			return;
		}
		((GInterface55)gclass2).UnsubscribeChanged(delegate(object sender, EventArgs e)
		{
			this.gclass1376_0.method_17(this.gclass1494_0.GetBoxedValue(), true);
			base.method_0();
		});
	}

	// Token: 0x04002E8A RID: 11914
	internal GClass1376 gclass1376_0;

	// Token: 0x04002E8B RID: 11915
	private GClass1494<TItem> gclass1494_0;

	// Token: 0x04002E8C RID: 11916
	internal bool bool_2;
}
