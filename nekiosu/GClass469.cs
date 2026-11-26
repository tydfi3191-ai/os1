using System;
using System.Runtime.InteropServices;

// Token: 0x020003A9 RID: 937
[GAttribute9]
[ComVisible(false)]
[Serializable]
public sealed class GClass469
{
	// Token: 0x06001CCD RID: 7373 RVA: 0x000185D4 File Offset: 0x000167D4
	public GClass469()
	{
		this.IRState.IRSensors = new GStruct103[4];
	}

	// Token: 0x04000E63 RID: 3683
	[GAttribute8]
	public GStruct89 AccelCalibrationInfo;

	// Token: 0x04000E64 RID: 3684
	[GAttribute8]
	public GStruct90 AccelState;

	// Token: 0x04000E65 RID: 3685
	[GAttribute8]
	public GStruct95 ButtonState;

	// Token: 0x04000E66 RID: 3686
	[GAttribute8]
	public GStruct104 IRState;

	// Token: 0x04000E67 RID: 3687
	[GAttribute8]
	public byte BatteryRaw;

	// Token: 0x04000E68 RID: 3688
	[GAttribute8]
	public float Battery;

	// Token: 0x04000E69 RID: 3689
	[GAttribute8]
	public bool Rumble;

	// Token: 0x04000E6A RID: 3690
	[GAttribute8]
	public bool Extension;

	// Token: 0x04000E6B RID: 3691
	[GAttribute8]
	public GEnum105 ExtensionType;

	// Token: 0x04000E6C RID: 3692
	[GAttribute8]
	public GStruct107 NunchukState;

	// Token: 0x04000E6D RID: 3693
	[GAttribute8]
	public GStruct98 ClassicControllerState;

	// Token: 0x04000E6E RID: 3694
	[GAttribute8]
	public GStruct102 GuitarState;

	// Token: 0x04000E6F RID: 3695
	[GAttribute8]
	public GStruct112 TaikoDrumState;

	// Token: 0x04000E70 RID: 3696
	[GAttribute8]
	public GStruct99 DrumsState;

	// Token: 0x04000E71 RID: 3697
	public GStruct94 BalanceBoardState;

	// Token: 0x04000E72 RID: 3698
	[GAttribute8]
	public GStruct105 LEDState;
}
