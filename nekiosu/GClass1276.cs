using System;
using System.Security;

// Token: 0x02000977 RID: 2423
public sealed class GClass1276
{
	// Token: 0x0600441C RID: 17436 RVA: 0x001BB01C File Offset: 0x001B921C
	public GClass1276(string string_0, bool bool_0 = false)
	{
		if (bool_0)
		{
			string value;
			string_0 = GClass1273.smethod_4(string_0, "cu24180ncjeiu0ci1nwui", out value);
			Enum.TryParse<GEnum180>(value, out this.genum180_0);
		}
		else
		{
			this.genum180_0 = GEnum180.Raw;
		}
		foreach (char c in string_0)
		{
			this.secureString_0.AppendChar(c);
		}
		this.secureString_0.MakeReadOnly();
		GClass1479.smethod_1(this.method_0(GEnum180.Hashed));
	}

	// Token: 0x0600441D RID: 17437 RVA: 0x001BB0A0 File Offset: 0x001B92A0
	internal string method_0(GEnum180 genum180_1)
	{
		if (genum180_1 == GEnum180.Raw)
		{
			throw new Exception("Raw password not available!");
		}
		if (genum180_1 == GEnum180.Encrypted)
		{
			return GClass1273.smethod_2((GClass1273.GEnum178)1, this.secureString_0.ToUnsecureString(), "cu24180ncjeiu0ci1nwui", this.genum180_0.ToString());
		}
		if (this.genum180_0 != GEnum180.Hashed)
		{
			return GClass1547.smethod_1(this.secureString_0);
		}
		return this.secureString_0.ToUnsecureString();
	}

	// Token: 0x040031F9 RID: 12793
	private readonly SecureString secureString_0 = new SecureString();

	// Token: 0x040031FA RID: 12794
	private readonly GEnum180 genum180_0;
}
