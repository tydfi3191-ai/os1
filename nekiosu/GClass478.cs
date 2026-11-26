using System;
using System.Globalization;
using System.Runtime.InteropServices;

// Token: 0x020000CF RID: 207
[ComVisible(false)]
[GAttribute17(0)]
[GAttribute18(1)]
public sealed class GClass478 : GClass470
{
	// Token: 0x06000558 RID: 1368 RVA: 0x00009274 File Offset: 0x00007474
	public override void WriteJson(GClass92 gclass92_0, [GAttribute17(2)] object object_0, GClass102 gclass102_0)
	{
		if (object_0 == null)
		{
			gclass92_0.WriteNull();
			return;
		}
		if (!(object_0 is Version))
		{
			throw new GException3("Expected Version object value");
		}
		gclass92_0.WriteValue(object_0.ToString());
	}

	// Token: 0x06000559 RID: 1369 RVA: 0x000468F8 File Offset: 0x00044AF8
	[return: GAttribute17(2)]
	public override object ReadJson(GClass86 gclass86_0, Type type_0, [GAttribute17(2)] object object_0, GClass102 gclass102_0)
	{
		if (gclass86_0.GetTokenType() == GEnum108.Null)
		{
			return null;
		}
		if (gclass86_0.GetTokenType() == GEnum108.String)
		{
			try
			{
				return new Version((string)gclass86_0.GetValue());
			}
			catch (Exception exception_)
			{
				throw GException3.Method1687(gclass86_0, "Error parsing version string: {0}".Method6825(CultureInfo.InvariantCulture, gclass86_0.GetValue()), exception_);
			}
		}
		throw GException3.Method1687(gclass86_0, "Unexpected token or value when parsing version. Token: {0}, Value: {1}".Method6825(CultureInfo.InvariantCulture, gclass86_0.GetTokenType(), gclass86_0.GetValue()));
	}

	// Token: 0x0600055A RID: 1370 RVA: 0x0000929F File Offset: 0x0000749F
	public override bool CanConvert(Type type_0)
	{
		return type_0 == typeof(Version);
	}
}
