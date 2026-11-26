using System;

// Token: 0x02000BAC RID: 2988
public class GClass585 : GClass562
{
	// Token: 0x0600522D RID: 21037 RVA: 0x00038F12 File Offset: 0x00037112
	public GClass585() : base(GClass1187.gclass1187_0)
	{
		this.Initialize();
	}

	// Token: 0x0600522E RID: 21038 RVA: 0x00038F40 File Offset: 0x00037140
	public override void Draw()
	{
		base.Draw();
	}

	// Token: 0x0600522F RID: 21039 RVA: 0x0020B7B0 File Offset: 0x002099B0
	public override void Update()
	{
		if (!this.bool_0)
		{
			return;
		}
		if (this.gclass1531_0 == null && (GClass1519.gclass1531_0 == null || GClass1519.smethod_9() || GClass1519.bool_2))
		{
			float num = (float)Math.Pow(0.949999988079071, GClass1187.double_0);
			for (int i = 0; i < 1024; i++)
			{
				if (this.float_1[i] < 0.01f)
				{
					this.float_1[i] = 0f;
				}
				else
				{
					this.float_1[i] *= num;
				}
			}
		}
		else
		{
			try
			{
				Class160.smethod_10((this.gclass1531_0 != null) ? this.gclass1531_0.method_0() : GClass1519.gclass1531_0.method_0(), this.float_1, -2147483645);
			}
			catch
			{
			}
			if (this.float_0 != 1f)
			{
				for (int j = 0; j < 1024; j++)
				{
					this.float_1[j] *= this.float_0;
				}
			}
		}
		base.Update();
	}

	// Token: 0x04003E9F RID: 16031
	internal float float_0 = 1f;

	// Token: 0x04003EA0 RID: 16032
	internal GClass1531 gclass1531_0;

	// Token: 0x04003EA1 RID: 16033
	internal float[] float_1 = new float[1024];

	// Token: 0x04003EA2 RID: 16034
	protected bool bool_0;
}
