using System;
using System.Runtime.InteropServices;

// Token: 0x0200039C RID: 924
[ComVisible(false)]
[GAttribute9]
[Serializable]
public struct GStruct102
{
	// Token: 0x04000E2C RID: 3628
	[GAttribute8]
	public GEnum106 GuitarType;

	// Token: 0x04000E2D RID: 3629
	[GAttribute8]
	public GStruct100 ButtonState;

	// Token: 0x04000E2E RID: 3630
	[GAttribute8]
	public GStruct101 FretButtonState;

	// Token: 0x04000E2F RID: 3631
	[GAttribute8]
	public GStruct101 TouchbarState;

	// Token: 0x04000E30 RID: 3632
	[GAttribute8]
	public GStruct108 RawJoystick;

	// Token: 0x04000E31 RID: 3633
	[GAttribute8]
	public GStruct111 Joystick;

	// Token: 0x04000E32 RID: 3634
	[GAttribute8]
	public byte RawWhammyBar;

	// Token: 0x04000E33 RID: 3635
	[GAttribute8]
	public float WhammyBar;
}
