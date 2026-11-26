using System;
using System.Globalization;
using System.Runtime.InteropServices;

// Token: 0x0200038C RID: 908
[ComVisible(false)]
[Serializable]
public struct GStruct87
{
	// Token: 0x1700014A RID: 330
	// (get) Token: 0x06001C24 RID: 7204 RVA: 0x00017D65 File Offset: 0x00015F65
	public int ScrollWheelValue
	{
		get
		{
			return this.wheel;
		}
	}

	// Token: 0x1700014B RID: 331
	// (get) Token: 0x06001C25 RID: 7205 RVA: 0x00017D6D File Offset: 0x00015F6D
	public GEnum103 XButton2
	{
		get
		{
			return this.xb2;
		}
	}

	// Token: 0x1700014C RID: 332
	// (get) Token: 0x06001C26 RID: 7206 RVA: 0x00017D75 File Offset: 0x00015F75
	public GEnum103 XButton1
	{
		get
		{
			return this.xb1;
		}
	}

	// Token: 0x1700014D RID: 333
	// (get) Token: 0x06001C27 RID: 7207 RVA: 0x00017D7D File Offset: 0x00015F7D
	public GEnum103 MiddleButton
	{
		get
		{
			return this.middle;
		}
	}

	// Token: 0x1700014E RID: 334
	// (get) Token: 0x06001C28 RID: 7208 RVA: 0x00017D85 File Offset: 0x00015F85
	public GEnum103 RightButton
	{
		get
		{
			return this.right;
		}
	}

	// Token: 0x1700014F RID: 335
	// (get) Token: 0x06001C29 RID: 7209 RVA: 0x00017D8D File Offset: 0x00015F8D
	public GEnum103 LeftButton
	{
		get
		{
			return this.left;
		}
	}

	// Token: 0x17000150 RID: 336
	// (get) Token: 0x06001C2A RID: 7210 RVA: 0x00017D95 File Offset: 0x00015F95
	public int Y
	{
		get
		{
			return this.y;
		}
	}

	// Token: 0x17000151 RID: 337
	// (get) Token: 0x06001C2B RID: 7211 RVA: 0x00017D9D File Offset: 0x00015F9D
	public int X
	{
		get
		{
			return this.x;
		}
	}

	// Token: 0x06001C2C RID: 7212 RVA: 0x000994F0 File Offset: 0x000976F0
	public override string ToString()
	{
		string text = string.Empty;
		if (this.left == GEnum103.Pressed)
		{
			string str = (text.Length == 0) ? string.Empty : " ";
			text = text + str + "Left";
		}
		if (this.right == GEnum103.Pressed)
		{
			string str2 = (text.Length == 0) ? string.Empty : " ";
			text = text + str2 + "Right";
		}
		if (this.middle == GEnum103.Pressed)
		{
			string str3 = (text.Length == 0) ? string.Empty : " ";
			text = text + str3 + "Middle";
		}
		if (this.xb1 == GEnum103.Pressed)
		{
			string str4 = (text.Length == 0) ? string.Empty : " ";
			text = text + str4 + "XButton1";
		}
		if (this.xb2 == GEnum103.Pressed)
		{
			string str5 = (text.Length == 0) ? string.Empty : " ";
			text = text + str5 + "XButton2";
		}
		if (text.Length == 0)
		{
			text = "None";
		}
		object[] args = new object[]
		{
			this.x,
			this.y,
			text,
			this.wheel
		};
		return string.Format(CultureInfo.CurrentCulture, "{{X:{0} Y:{1} Buttons:{2} Wheel:{3}}}", args);
	}

	// Token: 0x06001C2D RID: 7213 RVA: 0x00099634 File Offset: 0x00097834
	[return: MarshalAs(UnmanagedType.U1)]
	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (obj.GetType() != typeof(GStruct87))
		{
			return false;
		}
		GStruct87 gstruct87_ = (GStruct87)obj;
		return this == gstruct87_;
	}

	// Token: 0x06001C2E RID: 7214 RVA: 0x00099674 File Offset: 0x00097874
	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe static bool operator ==(GStruct87 gstruct87_0, GStruct87 gstruct87_1)
	{
		uint num = (uint)sizeof(GStruct87);
		GStruct87* ptr = &gstruct87_1;
		GStruct87* ptr2 = &gstruct87_0;
		int num2;
		if (num != 0U)
		{
			sbyte b = *(sbyte*)ptr2;
			sbyte b2 = *(sbyte*)ptr;
			if (b >= b2)
			{
				while (b <= b2)
				{
					if (num == 1U)
					{
						goto IL_64;
					}
					num -= 1U;
					ptr2 += 1 / sizeof(GStruct87);
					ptr += 1 / sizeof(GStruct87);
					b = *(sbyte*)ptr2;
					b2 = *(sbyte*)ptr;
					if (b < b2)
					{
						break;
					}
				}
			}
			num2 = 0;
			goto IL_67;
		}
		IL_64:
		num2 = 1;
		IL_67:
		return (byte)num2 > 0;
	}

	// Token: 0x06001C2F RID: 7215 RVA: 0x00017DA5 File Offset: 0x00015FA5
	[return: MarshalAs(UnmanagedType.U1)]
	public static bool operator !=(GStruct87 gstruct87_0, GStruct87 gstruct87_1)
	{
		return !(gstruct87_0 == gstruct87_1);
	}

	// Token: 0x04000DB0 RID: 3504
	internal int x;

	// Token: 0x04000DB1 RID: 3505
	internal int y;

	// Token: 0x04000DB2 RID: 3506
	internal GEnum103 left;

	// Token: 0x04000DB3 RID: 3507
	internal GEnum103 right;

	// Token: 0x04000DB4 RID: 3508
	internal GEnum103 middle;

	// Token: 0x04000DB5 RID: 3509
	internal GEnum103 xb1;

	// Token: 0x04000DB6 RID: 3510
	internal GEnum103 xb2;

	// Token: 0x04000DB7 RID: 3511
	internal int wheel;
}
