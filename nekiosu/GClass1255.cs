using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using System.Threading;
using System.Windows.Forms;

// Token: 0x0200091C RID: 2332
public sealed class GClass1255 : TextBox
{
	// Token: 0x06004261 RID: 16993
	[SuppressUnmanagedCodeSecurity]
	[DllImport("Imm32.dll")]
	private static extern IntPtr ImmGetContext(IntPtr intptr_0);

	// Token: 0x06004262 RID: 16994
	[SuppressUnmanagedCodeSecurity]
	[DllImport("Imm32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern int ImmGetCompositionString(IntPtr intptr_0, int int_1, byte[] byte_0, int int_2);

	// Token: 0x06004263 RID: 16995
	[SuppressUnmanagedCodeSecurity]
	[DllImport("Imm32.dll")]
	private static extern bool ImmReleaseContext(IntPtr intptr_0, IntPtr intptr_1);

	// Token: 0x06004264 RID: 16996
	[SuppressUnmanagedCodeSecurity]
	[DllImport("Imm32.dll", CharSet = CharSet.Auto)]
	public static extern uint ImmGetCandidateList(IntPtr intptr_0, uint uint_0, IntPtr intptr_1, uint uint_1);

	// Token: 0x06004265 RID: 16997 RVA: 0x001ACF14 File Offset: 0x001AB114
	protected override void WndProc(ref Message msg)
	{
		int msg2 = msg.Msg;
		if (msg2 <= 123)
		{
			if (msg2 != 8)
			{
				if (msg2 != 123)
				{
					goto IL_2C9;
				}
				return;
			}
		}
		else if (msg2 != 260)
		{
			switch (msg2)
			{
			case 269:
				this.bool_0 = true;
				if (this.gdelegate128_0 != null)
				{
					this.gdelegate128_0(true);
				}
				base.Parent.Location = new Point(base.Parent.Location.X, base.Parent.Location.Y - 5000);
				goto IL_2C9;
			case 270:
				break;
			case 271:
			{
				bool flag = false;
				if ((int)msg.LParam == 24600)
				{
					flag = true;
				}
				if (((int)msg.LParam & 8) > 0)
				{
					IntPtr intPtr = GClass1255.ImmGetContext(base.Handle);
					int num = GClass1255.ImmGetCompositionString(intPtr, 8, null, 0);
					byte[] array = new byte[num];
					GClass1255.ImmGetCompositionString(intPtr, 8, array, num);
					GClass1255.ImmReleaseContext(base.Handle, intPtr);
					this.method_0(Encoding.Unicode.GetString(array));
				}
				if (flag)
				{
					return;
				}
				goto IL_2C9;
			}
			default:
				if (msg2 != 642)
				{
					goto IL_2C9;
				}
				switch (msg.WParam.ToInt32())
				{
				case 3:
				case 5:
				{
					IntPtr intPtr2 = GClass1255.ImmGetContext(base.Handle);
					uint num2 = GClass1255.ImmGetCandidateList(intPtr2, 0U, IntPtr.Zero, 0U);
					this.list_0.Clear();
					if (num2 != 0U)
					{
						IntPtr intPtr3 = Marshal.AllocHGlobal((int)num2);
						num2 = GClass1255.ImmGetCandidateList(intPtr2, 0U, intPtr3, num2);
						GClass1255.GStruct130 gstruct = (GClass1255.GStruct130)Marshal.PtrToStructure(intPtr3, typeof(GClass1255.GStruct130));
						if (gstruct.uint_2 > 1U)
						{
							int num3 = (int)gstruct.uint_4;
							while ((long)num3 < (long)((ulong)gstruct.uint_2) && (long)num3 - (long)((ulong)gstruct.uint_4) <= (long)((ulong)(gstruct.uint_5 - 1U)))
							{
								int num4 = Marshal.ReadInt32(intPtr3, 24 + 4 * num3);
								string item = Marshal.PtrToStringUni((IntPtr)(intPtr3.ToInt32() + num4));
								this.list_0.Add(item);
								num3++;
							}
						}
						Marshal.FreeHGlobal(intPtr3);
					}
					GClass1255.ImmReleaseContext(base.Handle, intPtr2);
					goto IL_2C9;
				}
				case 4:
					this.list_0.Clear();
					goto IL_2C9;
				default:
					goto IL_2C9;
				}
				break;
			}
		}
		else
		{
			if ((int)msg.WParam == 121)
			{
				return;
			}
			goto IL_2C9;
		}
		this.bool_0 = false;
		if (msg.Msg == 270)
		{
			this.int_0 = GClass1187.int_2;
		}
		if (this.gdelegate128_0 != null)
		{
			this.gdelegate128_0(false);
		}
		base.Parent.Location = new Point(base.Parent.Location.X, base.Parent.Location.Y + 5000);
		IL_2C9:
		base.WndProc(ref msg);
	}

	// Token: 0x06004266 RID: 16998 RVA: 0x0002F8C6 File Offset: 0x0002DAC6
	private void method_0(string string_0)
	{
		GDelegate129 gdelegate = this.gdelegate129_0;
		if (gdelegate == null)
		{
			return;
		}
		gdelegate(string_0);
	}

	// Token: 0x06004267 RID: 16999 RVA: 0x001AD1F4 File Offset: 0x001AB3F4
	internal void method_1(GDelegate129 gdelegate129_1)
	{
		GDelegate129 gdelegate = this.gdelegate129_0;
		GDelegate129 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate129 value = (GDelegate129)Delegate.Combine(gdelegate2, gdelegate129_1);
			gdelegate = Interlocked.CompareExchange<GDelegate129>(ref this.gdelegate129_0, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06004268 RID: 17000 RVA: 0x001AD22C File Offset: 0x001AB42C
	internal void method_2(GDelegate128 gdelegate128_1)
	{
		GDelegate128 gdelegate = this.gdelegate128_0;
		GDelegate128 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate128 value = (GDelegate128)Delegate.Combine(gdelegate2, gdelegate128_1);
			gdelegate = Interlocked.CompareExchange<GDelegate128>(ref this.gdelegate128_0, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x04003088 RID: 12424
	internal bool bool_0;

	// Token: 0x04003089 RID: 12425
	internal int int_0;

	// Token: 0x0400308A RID: 12426
	internal List<string> list_0 = new List<string>();

	// Token: 0x0400308B RID: 12427
	private GDelegate129 gdelegate129_0;

	// Token: 0x0400308C RID: 12428
	private GDelegate128 gdelegate128_0;

	// Token: 0x0200091D RID: 2333
	public struct GStruct130
	{
		// Token: 0x0400308D RID: 12429
		public uint uint_0;

		// Token: 0x0400308E RID: 12430
		public uint uint_1;

		// Token: 0x0400308F RID: 12431
		public uint uint_2;

		// Token: 0x04003090 RID: 12432
		public uint uint_3;

		// Token: 0x04003091 RID: 12433
		public uint uint_4;

		// Token: 0x04003092 RID: 12434
		public uint uint_5;

		// Token: 0x04003093 RID: 12435
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1, ArraySubType = UnmanagedType.U4)]
		public uint[] uint_6;
	}
}
