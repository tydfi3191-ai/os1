using System;
using Microsoft.StylusInput;
using Microsoft.StylusInput.PluginData;

// Token: 0x02000A67 RID: 2663
public sealed class GClass1342 : IStylusAsyncPlugin
{
	// Token: 0x1700030B RID: 779
	// (get) Token: 0x060049C6 RID: 18886 RVA: 0x00033B4C File Offset: 0x00031D4C
	public DataInterestMask DataInterest
	{
		get
		{
			return (DataInterestMask)2688;
		}
	}

	// Token: 0x060049C7 RID: 18887 RVA: 0x00033B53 File Offset: 0x00031D53
	internal GClass1342(GClass1601 gclass1601_1)
	{
		this.gclass1601_0 = gclass1601_1;
	}

	// Token: 0x060049C8 RID: 18888 RVA: 0x00033B62 File Offset: 0x00031D62
	public void StylusDown(RealTimeStylus sender, StylusDownData data)
	{
		this.gclass1601_0.bool_1 = true;
		this.gclass1601_0.genum103_0 = GEnum103.Pressed;
	}

	// Token: 0x060049C9 RID: 18889 RVA: 0x00033B7C File Offset: 0x00031D7C
	public void StylusUp(RealTimeStylus sender, StylusUpData data)
	{
		this.gclass1601_0.genum103_0 = GEnum103.Released;
	}

	// Token: 0x060049CA RID: 18890 RVA: 0x00006E54 File Offset: 0x00005054
	public void TabletRemoved(RealTimeStylus sender, TabletRemovedData data)
	{
	}

	// Token: 0x060049CB RID: 18891 RVA: 0x00006E54 File Offset: 0x00005054
	public void CustomStylusDataAdded(RealTimeStylus sender, CustomStylusData data)
	{
	}

	// Token: 0x060049CC RID: 18892 RVA: 0x00006E54 File Offset: 0x00005054
	public void RealTimeStylusDisabled(RealTimeStylus sender, RealTimeStylusDisabledData data)
	{
	}

	// Token: 0x060049CD RID: 18893 RVA: 0x00006E54 File Offset: 0x00005054
	public void StylusOutOfRange(RealTimeStylus sender, StylusOutOfRangeData data)
	{
	}

	// Token: 0x060049CE RID: 18894 RVA: 0x00006E54 File Offset: 0x00005054
	public void StylusButtonUp(RealTimeStylus sender, StylusButtonUpData data)
	{
	}

	// Token: 0x060049CF RID: 18895 RVA: 0x00006E54 File Offset: 0x00005054
	public void StylusInRange(RealTimeStylus sender, StylusInRangeData data)
	{
	}

	// Token: 0x060049D0 RID: 18896 RVA: 0x00006E54 File Offset: 0x00005054
	public void RealTimeStylusEnabled(RealTimeStylus sender, RealTimeStylusEnabledData data)
	{
	}

	// Token: 0x060049D1 RID: 18897 RVA: 0x00006E54 File Offset: 0x00005054
	public void TabletAdded(RealTimeStylus sender, TabletAddedData data)
	{
	}

	// Token: 0x060049D2 RID: 18898 RVA: 0x00006E54 File Offset: 0x00005054
	public void Error(RealTimeStylus sender, ErrorData data)
	{
	}

	// Token: 0x060049D3 RID: 18899 RVA: 0x00006E54 File Offset: 0x00005054
	public void InAirPackets(RealTimeStylus sender, InAirPacketsData data)
	{
	}

	// Token: 0x060049D4 RID: 18900 RVA: 0x00006E54 File Offset: 0x00005054
	public void Packets(RealTimeStylus sender, PacketsData data)
	{
	}

	// Token: 0x060049D5 RID: 18901 RVA: 0x0001502D File Offset: 0x0001322D
	public void SystemGesture(RealTimeStylus sender, SystemGestureData data)
	{
		throw new NotImplementedException();
	}

	// Token: 0x060049D6 RID: 18902 RVA: 0x00006E54 File Offset: 0x00005054
	public void StylusButtonDown(RealTimeStylus sender, StylusButtonDownData data)
	{
	}

	// Token: 0x040036FD RID: 14077
	private GClass1601 gclass1601_0;
}
