using System;
using System.Collections.Generic;
using System.Threading;
using OpenTK.Input;

// Token: 0x02000A58 RID: 2648
public sealed class GClass1594 : GClass1593
{
	// Token: 0x0600491D RID: 18717 RVA: 0x001DC15C File Offset: 0x001DA35C
	internal static void smethod_0(GClass1594.GDelegate112 gdelegate112_2)
	{
		GClass1594.GDelegate112 gdelegate = GClass1594.gdelegate112_0;
		GClass1594.GDelegate112 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GClass1594.GDelegate112 value = (GClass1594.GDelegate112)Delegate.Combine(gdelegate2, gdelegate112_2);
			gdelegate = Interlocked.CompareExchange<GClass1594.GDelegate112>(ref GClass1594.gdelegate112_0, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x0600491E RID: 18718 RVA: 0x001DC190 File Offset: 0x001DA390
	internal static void smethod_1(GClass1594.GDelegate112 gdelegate112_2)
	{
		GClass1594.GDelegate112 gdelegate = GClass1594.gdelegate112_0;
		GClass1594.GDelegate112 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GClass1594.GDelegate112 value = (GClass1594.GDelegate112)Delegate.Remove(gdelegate2, gdelegate112_2);
			gdelegate = Interlocked.CompareExchange<GClass1594.GDelegate112>(ref GClass1594.gdelegate112_0, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x0600491F RID: 18719 RVA: 0x000336AB File Offset: 0x000318AB
	internal static bool smethod_2(GEnum104 genum104_0)
	{
		return genum104_0 != GEnum104.None && GClass1594.list_0.Contains(genum104_0);
	}

	// Token: 0x06004920 RID: 18720 RVA: 0x000336BD File Offset: 0x000318BD
	internal static bool smethod_3(GEnum104 genum104_0)
	{
		return GClass1594.list_1.Contains(genum104_0);
	}

	// Token: 0x06004921 RID: 18721 RVA: 0x000336CA File Offset: 0x000318CA
	internal override bool Initialize()
	{
		this.method_0();
		GClass1187.gclass621_0.method_1(new GDelegate130(this.method_0), 1000, true);
		return true;
	}

	// Token: 0x06004922 RID: 18722 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void Dispose()
	{
	}

	// Token: 0x06004923 RID: 18723 RVA: 0x001DC1C4 File Offset: 0x001DA3C4
	private void method_0()
	{
		for (int i = 0; i < 16; i++)
		{
			JoystickCapabilities capabilities = Joystick.GetCapabilities(i);
			if (capabilities.IsConnected && capabilities.ButtonCount + capabilities.AxisCount + capabilities.HatCount > 0)
			{
				if (!this.bool_2[i] || !capabilities.Equals(this.joystickCapabilities_0[i]))
				{
					this.joystickState_0[i] = Joystick.GetState(i);
					this.joystickCapabilities_0[i] = capabilities;
				}
				this.bool_2[i] = true;
			}
			else
			{
				this.bool_2[i] = false;
			}
		}
	}

	// Token: 0x06004924 RID: 18724 RVA: 0x001DC260 File Offset: 0x001DA460
	internal override void Update(bool bool_3)
	{
		if (!GClass1187.gclass1187_0.method_1())
		{
			return;
		}
		int num = -1;
		int num2 = -1;
		for (int i = 0; i < 16; i++)
		{
			if (this.bool_2[i])
			{
				JoystickState state = Joystick.GetState(i);
				if (state.IsConnected)
				{
					if (num2 == -1 && !state.Equals(this.joystickState_1[i]))
					{
						num2 = i;
					}
					if (i == this.int_0 || num == -1)
					{
						num = i;
					}
				}
				this.joystickState_1[i] = state;
			}
		}
		this.int_0 = ((num2 != -1) ? num2 : num);
		if (this.int_0 != -1)
		{
			this.method_1(ref this.joystickCapabilities_0[this.int_0], ref this.joystickState_1[this.int_0], ref this.joystickState_0[this.int_0]);
		}
	}

	// Token: 0x06004925 RID: 18725 RVA: 0x001DC32C File Offset: 0x001DA52C
	private void method_1(ref JoystickCapabilities joystickCapabilities_1, ref JoystickState joystickState_2, ref JoystickState joystickState_3)
	{
		for (int i = 0; i < 78; i++)
		{
			this.bool_0[i] = false;
		}
		List<GEnum104> list = new List<GEnum104>(78);
		for (int j = 0; j < joystickCapabilities_1.ButtonCount; j++)
		{
			if (joystickState_2.IsButtonDown(j))
			{
				this.bool_0[j] = true;
				list.Add((GEnum104)300 + j);
			}
		}
		for (int k = 0; k < joystickCapabilities_1.AxisCount; k++)
		{
			JoystickAxis joystickAxis = k;
			float axis = joystickState_2.GetAxis(joystickAxis);
			float num = (float)Math.Round((double)(joystickState_3.GetAxis(joystickAxis) / this.float_0)) * this.float_0;
			float num2 = num + (-1f - num) * this.float_2;
			float num3 = num + (1f - num) * this.float_2;
			if (Math.Abs(axis - num) >= this.float_1)
			{
				if (axis < num2)
				{
					int num4 = 340 + k * 2;
					this.bool_0[num4 - 300] = true;
					list.Add((GEnum104)num4);
				}
				else if (axis > num3)
				{
					int num5 = 340 + k * 2 + 1;
					this.bool_0[num5 - 300] = true;
					list.Add((GEnum104)num5);
				}
			}
		}
		for (int l = 0; l < Math.Max(1, joystickCapabilities_1.HatCount); l++)
		{
			JoystickHatState hat = joystickState_2.GetHat(l);
			if (hat.IsUp)
			{
				int num6 = 362 + l * 4;
				this.bool_0[num6 - 300] = true;
				list.Add((GEnum104)num6);
			}
			if (hat.IsRight)
			{
				int num7 = 362 + l * 4 + 1;
				this.bool_0[num7 - 300] = true;
				list.Add((GEnum104)num7);
			}
			if (hat.IsDown)
			{
				int num8 = 362 + l * 4 + 2;
				this.bool_0[num8 - 300] = true;
				list.Add((GEnum104)num8);
			}
			if (hat.IsLeft)
			{
				int num9 = 362 + l * 4 + 3;
				this.bool_0[num9 - 300] = true;
				list.Add((GEnum104)num9);
			}
		}
		if (GClass1594.gdelegate112_1 != null && list.Count > 0)
		{
			GClass1594.gdelegate112_1(null, list);
		}
		if (GClass1594.gdelegate112_0 != null)
		{
			List<GEnum104> list2 = new List<GEnum104>(78);
			for (int m = 0; m < 78; m++)
			{
				if (this.bool_1[m] && !this.bool_0[m])
				{
					list2.Add((GEnum104)300 + m);
				}
			}
			if (list2.Count > 0)
			{
				GClass1594.gdelegate112_0(null, list2);
			}
		}
		GClass1594.list_1.Clear();
		GClass1594.list_1.AddRange(GClass1594.list_0);
		GClass1594.list_0.Clear();
		GClass1594.list_0.AddRange(list);
		this.bool_0.CopyTo(this.bool_1, 0);
	}

	// Token: 0x06004926 RID: 18726 RVA: 0x000090C4 File Offset: 0x000072C4
	internal override bool IsActive()
	{
		return false;
	}

	// Token: 0x06004927 RID: 18727 RVA: 0x0000A863 File Offset: 0x00008A63
	internal override int GetPriority()
	{
		return 2;
	}

	// Token: 0x04003697 RID: 13975
	private static GClass1594.GDelegate112 gdelegate112_0;

	// Token: 0x04003698 RID: 13976
	private static GClass1594.GDelegate112 gdelegate112_1;

	// Token: 0x04003699 RID: 13977
	internal static List<GEnum104> list_0 = new List<GEnum104>(78);

	// Token: 0x0400369A RID: 13978
	internal static List<GEnum104> list_1 = new List<GEnum104>(78);

	// Token: 0x0400369B RID: 13979
	private bool[] bool_0 = new bool[78];

	// Token: 0x0400369C RID: 13980
	private bool[] bool_1 = new bool[78];

	// Token: 0x0400369D RID: 13981
	private bool[] bool_2 = new bool[16];

	// Token: 0x0400369E RID: 13982
	private JoystickCapabilities[] joystickCapabilities_0 = new JoystickCapabilities[16];

	// Token: 0x0400369F RID: 13983
	private JoystickState[] joystickState_0 = new JoystickState[16];

	// Token: 0x040036A0 RID: 13984
	private JoystickState[] joystickState_1 = new JoystickState[16];

	// Token: 0x040036A1 RID: 13985
	private int int_0 = -1;

	// Token: 0x040036A2 RID: 13986
	private float float_0 = 1f;

	// Token: 0x040036A3 RID: 13987
	private float float_1 = 0.25f;

	// Token: 0x040036A4 RID: 13988
	private float float_2 = 0.5f;

	// Token: 0x02000A59 RID: 2649
	// (Invoke) Token: 0x0600492B RID: 18731
	public delegate void GDelegate112(object object_0, List<GEnum104> list_0);
}
