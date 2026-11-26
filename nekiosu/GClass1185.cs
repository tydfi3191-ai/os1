using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security;
using System.Windows.Forms;
using OpenTK.Graphics;

// Token: 0x02000897 RID: 2199
public sealed class GClass1185 : GClass1184
{
	// Token: 0x06003F13 RID: 16147 RVA: 0x00199180 File Offset: 0x00197380
	public GClass1185(GClass1186 gclass1186_1, GraphicsContextFlags graphicsContextFlags_0)
	{
		GClass1185.GClass1196 CS_0024_003C_003E8__locals2 = new GClass1185.GClass1196();
		this.gclass1186_0 = gclass1186_1;
		base.method_1(new GClass1566(graphicsContextFlags_0));
		this.method_8().method_1(new EventHandler(base.method_4));
		this.method_8().method_2(new EventHandler(base.method_5));
		CS_0024_003C_003E8__locals2.intptr_0 = this.method_8().GetWindowHandle();
		this.gclass1495_0 = new GClass1495<bool>(() => GClass1185.GetForegroundWindow().Equals(CS_0024_003C_003E8__locals2.intptr_0), 50, true);
	}

	// Token: 0x06003F14 RID: 16148 RVA: 0x0002CF5A File Offset: 0x0002B15A
	public override GControl1 GetGLWindow()
	{
		return this.method_8().method_9();
	}

	// Token: 0x06003F15 RID: 16149 RVA: 0x0002CF67 File Offset: 0x0002B167
	public GClass1566 method_8()
	{
		return base.method_0() as GClass1566;
	}

	// Token: 0x06003F16 RID: 16150 RVA: 0x00199218 File Offset: 0x00197418
	private void method_9(object sender, EventArgs e)
	{
		GClass1185.GStruct129 gstruct;
		do
		{
			if (!this.bool_0)
			{
				base.method_7(sender, e);
			}
			else
			{
				this.method_8().method_10();
			}
		}
		while (!GClass1185.PeekMessage(out gstruct, IntPtr.Zero, 0U, 0U, 0U));
	}

	// Token: 0x06003F17 RID: 16151 RVA: 0x0002CF74 File Offset: 0x0002B174
	internal override void SetFlag10615_13769()
	{
		this.bool_0 = true;
	}

	// Token: 0x06003F18 RID: 16152 RVA: 0x00199258 File Offset: 0x00197458
	internal override void RunMessageLoop()
	{
		Exception ex = null;
		try
		{
			Application.Idle += this.method_9;
			Application.Run(this.method_8().method_9());
		}
		catch (OutOfMemoryException ex)
		{
		}
		finally
		{
			Application.Idle -= this.method_9;
			if (ex == null || !(ex is OutOfMemoryException))
			{
				base.method_6(this, null);
			}
		}
	}

	// Token: 0x06003F19 RID: 16153
	[DllImport("user32.dll")]
	private static extern IntPtr GetForegroundWindow();

	// Token: 0x06003F1A RID: 16154
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool PeekMessage(out GClass1185.GStruct129 gstruct129_0, IntPtr intptr_0, uint uint_0, uint uint_1, uint uint_2);

	// Token: 0x04002E1E RID: 11806
	private bool bool_0;

	// Token: 0x04002E1F RID: 11807
	private GClass1186 gclass1186_0;

	// Token: 0x02000898 RID: 2200
	public enum GEnum176 : uint
	{

	}

	// Token: 0x02000899 RID: 2201
	public sealed class GClass1196
	{
		// Token: 0x04002E21 RID: 11809
		public IntPtr intptr_0;
	}

	// Token: 0x0200089A RID: 2202
	public struct GStruct129
	{
		// Token: 0x04002E22 RID: 11810
		public IntPtr intptr_0;

		// Token: 0x04002E23 RID: 11811
		public GClass1185.GEnum176 genum176_0;

		// Token: 0x04002E24 RID: 11812
		public IntPtr intptr_1;

		// Token: 0x04002E25 RID: 11813
		public IntPtr intptr_2;

		// Token: 0x04002E26 RID: 11814
		public uint uint_0;

		// Token: 0x04002E27 RID: 11815
		public Point point_0;
	}
}
