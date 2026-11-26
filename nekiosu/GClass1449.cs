using System;

// Token: 0x02000B04 RID: 2820
public sealed class GClass1449
{
	// Token: 0x06004E6D RID: 20077 RVA: 0x001F7AB0 File Offset: 0x001F5CB0
	internal GClass1449(GClass1405 gclass1405_0, GStruct84 gstruct84_1, GClass1255 gclass1255_1)
	{
		this.gclass1360_0 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, gstruct84_1, 0.999f, true, GStruct88.Gray, null);
		this.gclass1360_0.float_2 = 1.6f;
		this.gclass1360_0.float_3 = 0f;
		gclass1405_0.method_11(this.gclass1360_0);
		this.gclass1255_0 = gclass1255_1;
		this.gstruct84_0 = gstruct84_1;
		this.gclass1367_0 = new GClass1367[10];
		for (int i = 0; i < 10; i++)
		{
			this.gclass1367_0[i] = new GClass1367(string.Empty, 15f, gstruct84_1 + new GStruct84(0f, (float)(15 * i)), 1f, true, GStruct88.White);
			this.gclass1367_0[i].float_3 = 0f;
			gclass1405_0.method_11(this.gclass1367_0[i]);
		}
	}

	// Token: 0x06004E6E RID: 20078 RVA: 0x001F7B98 File Offset: 0x001F5D98
	internal void method_0(GStruct84 gstruct84_1)
	{
		this.gclass1360_0.gstruct84_1 = gstruct84_1;
		for (int i = 0; i < 10; i++)
		{
			this.gclass1367_0[i].gstruct84_1 = gstruct84_1 + new GStruct84(0f, (float)(15 * i));
		}
	}

	// Token: 0x06004E6F RID: 20079 RVA: 0x001F7BE0 File Offset: 0x001F5DE0
	internal void Refresh()
	{
		if (GClass1187.bool_23)
		{
			return;
		}
		if (this.gclass1255_0.list_0.Count != 0 && !(this.gclass1255_0.Text == string.Empty))
		{
			this.Show();
			float num = 90f;
			this.method_0(this.gstruct84_0 + (this.bool_0 ? GStruct84.Zero : new GStruct84(0f, (float)(-15 * this.gclass1255_0.list_0.Count))));
			for (int i = 0; i < this.gclass1255_0.list_0.Count; i++)
			{
				this.gclass1367_0[i].SetText(string.Format("{0}.{1}", i + 1, this.gclass1255_0.list_0[i]));
				float x = this.gclass1367_0[i].GetTextSize().X;
				if (x > num)
				{
					num = x;
				}
			}
			this.gclass1360_0.gstruct84_2 = new GStruct84(Math.Min(num, 250f), (float)(15 * this.gclass1255_0.list_0.Count));
			return;
		}
		this.Hide();
	}

	// Token: 0x06004E70 RID: 20080 RVA: 0x001F7D08 File Offset: 0x001F5F08
	internal void Show()
	{
		this.gclass1360_0.float_3 = 1f;
		for (int i = 0; i < 10; i++)
		{
			this.gclass1367_0[i].float_3 = 1f;
		}
	}

	// Token: 0x06004E71 RID: 20081 RVA: 0x001F7D44 File Offset: 0x001F5F44
	internal void Hide()
	{
		this.gclass1360_0.float_3 = 0f;
		for (int i = 0; i < 10; i++)
		{
			this.gclass1367_0[i].float_3 = 0f;
			this.gclass1367_0[i].SetText(string.Empty);
		}
	}

	// Token: 0x04003A77 RID: 14967
	private GClass1360 gclass1360_0;

	// Token: 0x04003A78 RID: 14968
	private GClass1367[] gclass1367_0;

	// Token: 0x04003A79 RID: 14969
	private GClass1255 gclass1255_0;

	// Token: 0x04003A7A RID: 14970
	internal GStruct84 gstruct84_0;

	// Token: 0x04003A7B RID: 14971
	internal bool bool_0 = true;
}
