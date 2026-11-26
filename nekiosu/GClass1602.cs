using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security;
using System.Threading;

// Token: 0x02000A6A RID: 2666
public sealed class GClass1602 : GClass1593, GInterface60
{
	// Token: 0x060049EF RID: 18927 RVA: 0x001DF354 File Offset: 0x001DD554
	internal override bool Initialize()
	{
		if (GClass1486.string_0 == string.Empty)
		{
			this.method_2();
		}
		else
		{
			string[] array = GClass1486.string_0.Split(new char[]
			{
				':'
			});
			this.gstruct84_1 = new GStruct84(float.Parse(array[0]), float.Parse(array[1]));
			this.gstruct84_0 = new GStruct84(float.Parse(array[2]), float.Parse(array[3]));
			this.bool_0 = true;
		}
		new Thread(new ThreadStart(this.method_0))
		{
			IsBackground = true
		}.Start();
		return true;
	}

	// Token: 0x060049F0 RID: 18928 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void Dispose()
	{
	}

	// Token: 0x060049F1 RID: 18929 RVA: 0x00033C02 File Offset: 0x00031E02
	internal override void OnWindowSizeChanged()
	{
		this.method_2();
		base.OnWindowSizeChanged();
	}

	// Token: 0x060049F2 RID: 18930 RVA: 0x00006E54 File Offset: 0x00005054
	public void SetPosition(GStruct84 gstruct84_2)
	{
	}

	// Token: 0x060049F3 RID: 18931 RVA: 0x00033C10 File Offset: 0x00031E10
	public GStruct84 GetPosition()
	{
		return new GStruct84((float)this.int_0, (float)this.int_1);
	}

	// Token: 0x060049F4 RID: 18932 RVA: 0x00033C25 File Offset: 0x00031E25
	public GEnum103? GetLeftButton()
	{
		return new GEnum103?(this.genum103_1);
	}

	// Token: 0x060049F5 RID: 18933 RVA: 0x00033C32 File Offset: 0x00031E32
	public GEnum103? GetRightButton()
	{
		return new GEnum103?(this.genum103_2);
	}

	// Token: 0x060049F6 RID: 18934 RVA: 0x001DDD58 File Offset: 0x001DBF58
	public GEnum103? GetMiddleButton()
	{
		return null;
	}

	// Token: 0x060049F7 RID: 18935 RVA: 0x001DDD58 File Offset: 0x001DBF58
	public GEnum103? GetBackButton()
	{
		return null;
	}

	// Token: 0x060049F8 RID: 18936 RVA: 0x001DDD58 File Offset: 0x001DBF58
	public GEnum103? GetForwardButton()
	{
		return null;
	}

	// Token: 0x060049F9 RID: 18937 RVA: 0x00033BB0 File Offset: 0x00031DB0
	public List<GStruct84> GetPositionHistory()
	{
		return new List<GStruct84>();
	}

	// Token: 0x060049FA RID: 18938 RVA: 0x001DF3EC File Offset: 0x001DD5EC
	internal override bool IsActive()
	{
		bool flag;
		if (!(flag = (GClass1486.gclass1491_71 && this.bool_0 && (this.bool_3 || this.genum103_0 == GEnum103.Pressed))) && this.bool_1)
		{
			flag = true;
			this.bool_1 = false;
		}
		else if (flag)
		{
			this.bool_1 = true;
		}
		return flag && GClass1187.gclass1187_0.method_1() && !GClass1340.bool_5;
	}

	// Token: 0x060049FB RID: 18939 RVA: 0x0000A863 File Offset: 0x00008A63
	internal override int GetPriority()
	{
		return 2;
	}

	// Token: 0x060049FC RID: 18940 RVA: 0x001DF460 File Offset: 0x001DD660
	internal override void Update(bool bool_4)
	{
		this.genum103_1 = GEnum103.Released;
		this.genum103_2 = GEnum103.Released;
		if (this.bool_3)
		{
			this.bool_2 = (GClass567.bool_6 || GClass1328.smethod_0() || GClass1187.genum113_1 != GEnum113.Play || !this.bool_2);
			if (this.bool_2)
			{
				this.genum103_1 = GEnum103.Pressed;
			}
			else
			{
				this.genum103_2 = GEnum103.Pressed;
			}
			this.bool_3 = false;
			return;
		}
		if (this.bool_2 && this.genum103_0 == GEnum103.Pressed)
		{
			this.genum103_1 = this.genum103_0;
			return;
		}
		if (!this.bool_2 && this.genum103_0 == GEnum103.Pressed)
		{
			this.genum103_2 = this.genum103_0;
		}
	}

	// Token: 0x060049FD RID: 18941 RVA: 0x001DF508 File Offset: 0x001DD708
	private void method_0()
	{
		try
		{
			this.method_1();
		}
		catch (Exception)
		{
		}
	}

	// Token: 0x060049FE RID: 18942 RVA: 0x001DF530 File Offset: 0x001DD730
	private unsafe void method_1()
	{
		uint[] array = new uint[32];
		int num;
		GClass1602.EloGetScreenInfo(array, out num);
		GClass1602.GStruct137 gstruct = default(GClass1602.GStruct137);
		uint num2 = array[0];
		bool flag = false;
		int num3 = 0;
		int num4 = 0;
		for (;;)
		{
			GClass1602.EloGetTouch(&gstruct, false, (GClass1602.GEnum195)4, ref num2);
			if (!this.bool_0)
			{
				this.method_3(gstruct);
			}
			else
			{
				this.int_0 = (int)(((float)gstruct.int_0 - this.gstruct84_0.X) / this.gstruct84_1.X);
				this.int_1 = (int)(((float)gstruct.int_1 - this.gstruct84_0.Y) / this.gstruct84_1.Y);
				if (!flag)
				{
					if (gstruct.int_2 > num3)
					{
						flag = true;
						this.bool_3 = true;
					}
				}
				else if (gstruct.int_2 <= Math.Max(12, num4 - (GClass567.bool_7 ? 20 : 100)))
				{
					flag = false;
					num4 = 0;
				}
				if (flag && gstruct.int_2 > num4)
				{
					num4 = gstruct.int_2;
				}
				this.genum103_0 = ((gstruct.genum194_0 != (GClass1602.GEnum194)4) ? GEnum103.Pressed : GEnum103.Released);
				num3 = gstruct.int_2;
			}
		}
	}

	// Token: 0x060049FF RID: 18943 RVA: 0x00033C3F File Offset: 0x00031E3F
	internal void method_2()
	{
		GClass1233.smethod_1("Touchscreen Input Enabled - Please calibrate by touching top-left and bottom-right corners", 20000, (GEnum197)0);
		this.bool_0 = false;
		this.gstruct82_0 = GStruct82.GetZero();
		this.gstruct82_2 = GStruct82.GetZero();
		GClass1486.string_0 = string.Empty;
	}

	// Token: 0x06004A00 RID: 18944 RVA: 0x001DF63C File Offset: 0x001DD83C
	private void method_3(GClass1602.GStruct137 gstruct137_0)
	{
		Thread.Sleep(50);
		GStruct82 gstruct = GClass1340.smethod_15();
		if (this.gstruct82_0.X == 0)
		{
			if (gstruct.X < 200)
			{
				this.gstruct82_0.X = gstruct137_0.int_0;
				this.gstruct82_1.X = gstruct.X;
			}
		}
		else if (gstruct.X > 600)
		{
			this.gstruct82_2.X = gstruct137_0.int_0;
			this.gstruct82_3.X = gstruct.X;
		}
		if (this.gstruct82_0.Y == 0)
		{
			if (gstruct.Y < 200)
			{
				this.gstruct82_0.Y = gstruct137_0.int_1;
				this.gstruct82_1.Y = gstruct.Y;
			}
		}
		else if (gstruct.Y > 600)
		{
			this.gstruct82_2.Y = gstruct137_0.int_1;
			this.gstruct82_3.Y = gstruct.Y;
		}
		if (this.gstruct82_2.X > 0 && this.gstruct82_2.Y > 0)
		{
			this.bool_0 = true;
			this.gstruct84_1.X = (float)(this.gstruct82_2.X - this.gstruct82_0.X) / (float)(this.gstruct82_3.X - this.gstruct82_1.X);
			this.gstruct84_1.Y = (float)(this.gstruct82_2.Y - this.gstruct82_0.Y) / (float)(this.gstruct82_3.Y - this.gstruct82_1.Y);
			this.gstruct84_0.X = (float)this.gstruct82_0.X - (float)this.gstruct82_1.X * this.gstruct84_1.X;
			this.gstruct84_0.Y = (float)this.gstruct82_0.Y - (float)this.gstruct82_1.Y * this.gstruct84_1.Y;
			GClass1486.string_0 = string.Concat(new string[]
			{
				this.gstruct84_1.X.ToString(GClass1187.numberFormatInfo_0),
				":",
				this.gstruct84_1.Y.ToString(GClass1187.numberFormatInfo_0),
				":",
				this.gstruct84_0.X.ToString(GClass1187.numberFormatInfo_0),
				":",
				this.gstruct84_0.Y.ToString(GClass1187.numberFormatInfo_0)
			});
			GClass1233.smethod_1("Touchscreen Calibration Complete!", 2000, (GEnum197)0);
		}
	}

	// Token: 0x06004A01 RID: 18945
	[SuppressUnmanagedCodeSecurity]
	[SuppressUnmanagedCodeSecurity]
	[DllImport("EloPubIf.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int EloGetScreenInfo(uint[] uint_0, out int int_2);

	// Token: 0x06004A02 RID: 18946
	[SuppressUnmanagedCodeSecurity]
	[SuppressUnmanagedCodeSecurity]
	[DllImport("EloPubIf.dll", CallingConvention = CallingConvention.Cdecl)]
	private unsafe static extern int EloGetTouch(GClass1602.GStruct137* pGstruct137_0, bool bool_4, GClass1602.GEnum195 genum195_0, ref uint uint_0);

	// Token: 0x04003705 RID: 14085
	private bool bool_0;

	// Token: 0x04003706 RID: 14086
	private bool bool_1;

	// Token: 0x04003707 RID: 14087
	private bool bool_2;

	// Token: 0x04003708 RID: 14088
	private bool bool_3;

	// Token: 0x04003709 RID: 14089
	private int int_0;

	// Token: 0x0400370A RID: 14090
	private int int_1;

	// Token: 0x0400370B RID: 14091
	private GStruct82 gstruct82_0;

	// Token: 0x0400370C RID: 14092
	private GStruct82 gstruct82_1;

	// Token: 0x0400370D RID: 14093
	private GStruct82 gstruct82_2;

	// Token: 0x0400370E RID: 14094
	private GStruct82 gstruct82_3;

	// Token: 0x0400370F RID: 14095
	private GStruct84 gstruct84_0;

	// Token: 0x04003710 RID: 14096
	private GStruct84 gstruct84_1;

	// Token: 0x04003711 RID: 14097
	private GEnum103 genum103_0;

	// Token: 0x04003712 RID: 14098
	private GEnum103 genum103_1;

	// Token: 0x04003713 RID: 14099
	private GEnum103 genum103_2;

	// Token: 0x02000A6B RID: 2667
	public enum GEnum194
	{

	}

	// Token: 0x02000A6C RID: 2668
	public enum GEnum195
	{

	}

	// Token: 0x02000A6D RID: 2669
	public struct GStruct137
	{
		// Token: 0x04003716 RID: 14102
		public int int_0;

		// Token: 0x04003717 RID: 14103
		public int int_1;

		// Token: 0x04003718 RID: 14104
		public int int_2;

		// Token: 0x04003719 RID: 14105
		public GClass1602.GEnum194 genum194_0;
	}
}
