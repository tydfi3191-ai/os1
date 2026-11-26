using System;
using System.ComponentModel;
using System.Runtime.InteropServices;

// Token: 0x02000172 RID: 370
[ComVisible(false)]
[GAttribute18(1)]
[GAttribute17(0)]
public sealed class GClass178 : PropertyDescriptor
{
	// Token: 0x1700009D RID: 157
	// (get) Token: 0x06000C58 RID: 3160 RVA: 0x0000E078 File Offset: 0x0000C278
	public override Type ComponentType
	{
		get
		{
			return typeof(GClass499);
		}
	}

	// Token: 0x1700009E RID: 158
	// (get) Token: 0x06000C59 RID: 3161 RVA: 0x000090C4 File Offset: 0x000072C4
	public override bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700009F RID: 159
	// (get) Token: 0x06000C5A RID: 3162 RVA: 0x0000E084 File Offset: 0x0000C284
	public override Type PropertyType
	{
		get
		{
			return typeof(object);
		}
	}

	// Token: 0x170000A0 RID: 160
	// (get) Token: 0x06000C5B RID: 3163 RVA: 0x0000E090 File Offset: 0x0000C290
	protected override int NameHashCode
	{
		get
		{
			return base.NameHashCode;
		}
	}

	// Token: 0x06000C5C RID: 3164 RVA: 0x0000E098 File Offset: 0x0000C298
	public GClass178(string string_0) : base(string_0, null)
	{
	}

	// Token: 0x06000C5D RID: 3165 RVA: 0x0000E0A2 File Offset: 0x0000C2A2
	private static GClass499 Method8900(object object_0)
	{
		return (GClass499)object_0;
	}

	// Token: 0x06000C5E RID: 3166 RVA: 0x000090C4 File Offset: 0x000072C4
	public override bool CanResetValue(object component)
	{
		return false;
	}

	// Token: 0x06000C5F RID: 3167 RVA: 0x0000E0AA File Offset: 0x0000C2AA
	[GAttribute18(2)]
	public override object GetValue(object component)
	{
		GClass499 gclass = component as GClass499;
		if (gclass == null)
		{
			return null;
		}
		return gclass[this.Name];
	}

	// Token: 0x06000C60 RID: 3168 RVA: 0x00006E54 File Offset: 0x00005054
	public override void ResetValue(object component)
	{
	}

	// Token: 0x06000C61 RID: 3169 RVA: 0x0005DD60 File Offset: 0x0005BF60
	[GAttribute18(2)]
	public override void SetValue(object component, object value)
	{
		GClass499 gclass = component as GClass499;
		if (gclass != null)
		{
			GClass495 value2 = (value as GClass495) ?? new GClass501(value);
			gclass[this.Name] = value2;
		}
	}

	// Token: 0x06000C62 RID: 3170 RVA: 0x000090C4 File Offset: 0x000072C4
	public override bool ShouldSerializeValue(object component)
	{
		return false;
	}
}
