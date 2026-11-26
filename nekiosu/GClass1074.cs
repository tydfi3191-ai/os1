using System;

// Token: 0x020007C3 RID: 1987
public sealed class GClass1074 : GClass1072
{
	// Token: 0x060039EC RID: 14828 RVA: 0x00182040 File Offset: 0x00180240
	public GClass1074(GClass1095 gclass1095_1, GStruct84 gstruct84_3, int int_17, bool bool_11, GEnum223 genum223_1, string string_2) : base(gclass1095_1, gstruct84_3, int_17, bool_11, genum223_1, "drop")
	{
		GClass1074.GClass1031 gclass = new GClass1074.GClass1031();
		this.list_1.ForEach(delegate(GClass1360 gclass1360_0)
		{
			gclass1360_0.float_2 *= 0.8f;
		});
		float num = (float)(this.gclass1095_0.gclass1083_0 as GClass1087).gclass1543_0.method_2() * 2f;
		gclass.gclass1413_0 = new GClass1413(GEnum201.Rotation, num, 0f, this.int_0 - this.gclass1095_0.int_0, this.int_0 + 2000, (GEnum264)0);
		gclass.gclass1413_0.float_1 = (float)gclass.gclass1413_0.method_0() / 200f + num;
		this.list_1.ForEach(new Action<GClass1360>(gclass.method_0));
	}

	// Token: 0x060039ED RID: 14829 RVA: 0x00182118 File Offset: 0x00180318
	internal override void PlayHitSound()
	{
		GClass1539 gclass = this.gclass1095_0.gclass1051_0.method_89((double)(this.int_0 + 2));
		GEnum225 genum = (this.genum225_0 == GEnum225.None) ? gclass.genum225_0 : this.genum225_0;
		GClass1519.smethod_32(new GStruct146(this.genum223_0, genum, gclass.genum224_0, gclass.int_0, (this.genum225_1 == GEnum225.None) ? genum : this.genum225_1), this.GetSamplePan());
	}

	// Token: 0x060039EE RID: 14830 RVA: 0x0018218C File Offset: 0x0018038C
	internal override GEnum162 GetOrCalculateJudgement()
	{
		this.bool_1 = true;
		if (this.bool_9)
		{
			this.genum162_0 = (GEnum162)2048;
			this.PlayHitSound();
		}
		else
		{
			this.genum162_0 = (GEnum162)(-131072);
		}
		this.ApplyJudgementAnimation(this.genum162_0 > (GEnum162)0);
		return this.genum162_0;
	}

	// Token: 0x020007C4 RID: 1988
	[Serializable]
	public sealed class GClass1030
	{
		// Token: 0x04002ACA RID: 10954
		public static readonly GClass1074.GClass1030 instance = new GClass1074.GClass1030();

		// Token: 0x04002ACB RID: 10955
		public static Action<GClass1360> action;
	}

	// Token: 0x020007C5 RID: 1989
	public sealed class GClass1031
	{
		// Token: 0x060039F1 RID: 14833 RVA: 0x00029F82 File Offset: 0x00028182
		internal void method_0(GClass1360 gclass1360_0)
		{
			gclass1360_0.list_0.Add(this.gclass1413_0);
		}

		// Token: 0x04002ACC RID: 10956
		public GClass1413 gclass1413_0;
	}
}
