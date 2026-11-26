using System;
using System.Collections.Generic;

// Token: 0x02000747 RID: 1863
[Attribute2]
public static class GClass990
{
	// Token: 0x060036D7 RID: 14039 RVA: 0x0016E64C File Offset: 0x0016C84C
	public static double smethod_0(GClass1142 gclass1142_0)
	{
		if (gclass1142_0.gclass1056_0 is GClass1062)
		{
			return 0.0;
		}
		double num = 0.0;
		double num2 = ((GClass1143)gclass1142_0).method_26() * 0.3;
		GClass990.GClass991 gclass = new GClass990.GClass991(int.MaxValue);
		GClass990.GClass991 gclass2 = new GClass990.GClass991(int.MaxValue);
		List<GClass990.GClass991> list = new List<GClass990.GClass991>();
		double num3 = 0.0;
		bool flag = false;
		int num4 = Math.Min(gclass1142_0.int_0, 32);
		int num5 = 0;
		while (num5 < num4 - 2 && gclass1142_0.double_1 - gclass1142_0.method_0(num5).double_1 < 5000.0)
		{
			num5++;
		}
		GClass1143 gclass3 = (GClass1143)gclass1142_0.method_0(num5);
		GClass1143 gclass4 = (GClass1143)gclass1142_0.method_0(num5 + 1);
		for (int i = num5; i > 0; i--)
		{
			GClass1143 gclass5 = (GClass1143)gclass1142_0.method_0(i - 1);
			if (!(gclass5.gclass1056_0 is GClass1062))
			{
				double val = (5000.0 - (gclass1142_0.double_1 - gclass5.double_1)) / 5000.0;
				double num6 = Math.Min((double)(num4 - i) / (double)num4, val);
				double num7 = Math.Max(gclass5.double_0, 1E-07);
				double num8 = Math.Max(gclass3.double_0, 1E-07);
				double num9 = Math.Abs(num8 - num7);
				if (gclass.method_0() == 2147483647)
				{
					gclass = new GClass990.GClass991((int)num7);
				}
				double num10 = Math.Max(num8, num7) / Math.Min(num8, num7);
				double num11 = GClass1614.smethod_19(2.0 - num10 / 8.0, 0.0, 1.0);
				double num12 = GClass1614.smethod_19((num9 - num2) / num2, 0.0, 1.0);
				double num13 = GClass990.smethod_1(num10) * num12 * num11;
				if (gclass3.gclass1056_0 is GClass1057)
				{
					double val2 = gclass5.method_12();
					double double_ = Math.Max(val2, num7) / Math.Min(val2, num7);
					double val3 = gclass5.method_2();
					double val4 = GClass990.smethod_1(Math.Max(val3, num7) / Math.Min(val3, num7));
					num13 = Math.Min(Math.Min(GClass990.smethod_1(double_), val4), num13);
				}
				if (num9 < num2)
				{
					gclass.method_6((int)num7);
				}
				if (flag)
				{
					if (num9 > num2)
					{
						if (gclass5.gclass1056_0 is GClass1057)
						{
							num13 *= 0.5;
						}
						if (gclass.method_7(gclass2, num2))
						{
							num13 *= 0.5;
						}
						if (Math.Max(gclass4.double_0, 1E-07) > num8 + num2 && num8 > num7 + num2)
						{
							num13 *= 0.125;
						}
						if (gclass2.method_2() == gclass.method_2())
						{
							num13 *= 0.5;
						}
						if (num8 > num7 + num2)
						{
							num13 *= 0.65;
						}
						bool flag2 = false;
						using (List<GClass990.GClass991>.Enumerator enumerator = list.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								GClass990.GClass991 gclass6 = enumerator.Current;
								if (gclass6.method_8(gclass, num2))
								{
									if (gclass2.method_8(gclass, num2))
									{
										int num14 = gclass6.method_4();
										gclass6.method_5(num14 + 1);
									}
									double double_2 = GClass1147.smethod_2((double)gclass.method_0(), 58.33, 0.24, 2.75);
									num13 *= Math.Min(3.0 / (double)gclass6.method_4(), GClass1147.smethod_10(1.0 / (double)gclass6.method_4(), double_2));
									flag2 = true;
									break;
								}
							}
							goto IL_49E;
						}
						goto IL_3C3;
						IL_3D4:
						num13 *= 1.0 - gclass3.method_35(gclass5) * 0.75;
						num = ((gclass.method_2() <= 1) ? (num + 0.7 * num6) : (num + Math.Sqrt(num13 * num3) * num6));
						num3 = num13;
						if (num8 + num2 < num7)
						{
							flag = false;
						}
						gclass2 = gclass;
						gclass = new GClass990.GClass991((int)num7);
						goto IL_48B;
						IL_3C3:
						if (gclass.method_2() > 0)
						{
							list.Add(gclass);
							goto IL_3D4;
						}
						goto IL_3D4;
						IL_49E:
						if (!flag2)
						{
							goto IL_3C3;
						}
						goto IL_3D4;
					}
				}
				else if (num8 > num7 + num2)
				{
					flag = true;
					if (gclass5.gclass1056_0 is GClass1057)
					{
						num13 *= 0.6;
					}
					if (gclass3.gclass1056_0 is GClass1057)
					{
						num13 *= 0.6;
					}
					num3 = num13;
					gclass = new GClass990.GClass991((int)num7);
				}
				IL_48B:
				gclass4 = gclass3;
				gclass3 = gclass5;
			}
		}
		num *= GClass1147.smethod_9((double)gclass.method_2(), 22.0, 3.0);
		return Math.Sqrt(4.0 + num * 0.95) / 2.0;
	}

	// Token: 0x060036D8 RID: 14040 RVA: 0x0016EB58 File Offset: 0x0016CD58
	private static double smethod_1(double double_0)
	{
		double double_ = double_0 - Math.Truncate(double_0);
		return 1.0 + 26.0 * Math.Min(0.5, GClass1147.smethod_6(double_));
	}

	// Token: 0x02000748 RID: 1864
	[Attribute2]
	public sealed class GClass991
	{
		// Token: 0x060036D9 RID: 14041 RVA: 0x0002843F File Offset: 0x0002663F
		public GClass991(int int_3)
		{
			this.method_1(int_3);
		}

		// Token: 0x060036DA RID: 14042 RVA: 0x0002845C File Offset: 0x0002665C
		public int method_0()
		{
			return this.int_0;
		}

		// Token: 0x060036DB RID: 14043 RVA: 0x00028464 File Offset: 0x00026664
		private void method_1(int int_3)
		{
			this.int_0 = int_3;
		}

		// Token: 0x060036DC RID: 14044 RVA: 0x0002846D File Offset: 0x0002666D
		public int method_2()
		{
			return this.int_1;
		}

		// Token: 0x060036DD RID: 14045 RVA: 0x00028475 File Offset: 0x00026675
		private void method_3(int int_3)
		{
			this.int_1 = int_3;
		}

		// Token: 0x060036DE RID: 14046 RVA: 0x0002847E File Offset: 0x0002667E
		public int method_4()
		{
			return this.int_2;
		}

		// Token: 0x060036DF RID: 14047 RVA: 0x00028486 File Offset: 0x00026686
		public void method_5(int int_3)
		{
			this.int_2 = int_3;
		}

		// Token: 0x060036E0 RID: 14048 RVA: 0x0016EB98 File Offset: 0x0016CD98
		public void method_6(int int_3)
		{
			if (this.method_0() == 2147483647)
			{
				this.method_1(Math.Max(int_3, 25));
			}
			int num = this.method_2();
			this.method_3(num + 1);
		}

		// Token: 0x060036E1 RID: 14049 RVA: 0x0002848F File Offset: 0x0002668F
		public bool method_7(GClass990.GClass991 gclass991_0, double double_0)
		{
			return this.method_2() > 1 && gclass991_0.method_2() > 1 && (double)Math.Abs(this.method_0() - gclass991_0.method_0()) < double_0 && this.method_2() % 2 == gclass991_0.method_2() % 2;
		}

		// Token: 0x060036E2 RID: 14050 RVA: 0x000284CF File Offset: 0x000266CF
		public bool method_8(GClass990.GClass991 gclass991_0, double double_0)
		{
			return (double)Math.Abs(this.method_0() - gclass991_0.method_0()) < double_0 && this.method_2() == gclass991_0.method_2();
		}

		// Token: 0x060036E3 RID: 14051 RVA: 0x000284F7 File Offset: 0x000266F7
		public override string ToString()
		{
			return string.Format("{0}x{1}", this.method_0(), this.method_2());
		}

		// Token: 0x040028DE RID: 10462
		private int int_0;

		// Token: 0x040028DF RID: 10463
		private int int_1 = 1;

		// Token: 0x040028E0 RID: 10464
		private int int_2 = 1;
	}
}
