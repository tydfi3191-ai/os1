using System;
using System.Globalization;
using System.Runtime.InteropServices;

// Token: 0x020000FB RID: 251
[ComVisible(false)]
public sealed class GClass488 : GClass470
{
	// Token: 0x0600088F RID: 2191 RVA: 0x00050B58 File Offset: 0x0004ED58
	public override void WriteJson(GClass92 gclass92_0, object object_0, GClass102 gclass102_0)
	{
		GClass509 gclass = (GClass509)object_0;
		GClass93 gclass2 = gclass92_0 as GClass93;
		if (gclass2 != null)
		{
			gclass2.Method12991(gclass.Value);
			return;
		}
		gclass92_0.WriteValue(gclass.Value);
	}

	// Token: 0x06000890 RID: 2192 RVA: 0x0000B632 File Offset: 0x00009832
	public override object ReadJson(GClass86 gclass86_0, Type type_0, object object_0, GClass102 gclass102_0)
	{
		if (gclass86_0.GetTokenType() != GEnum108.Bytes)
		{
			throw new GException3("Expected Bytes but got {0}.".Method6825(CultureInfo.InvariantCulture, gclass86_0.GetTokenType()));
		}
		return new GClass509((byte[])gclass86_0.GetValue());
	}

	// Token: 0x06000891 RID: 2193 RVA: 0x0000B66E File Offset: 0x0000986E
	public override bool CanConvert(Type type_0)
	{
		return type_0 == typeof(GClass509);
	}
}
