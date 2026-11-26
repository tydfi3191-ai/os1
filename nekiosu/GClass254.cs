using System;
using System.Runtime.InteropServices;

// Token: 0x020001E8 RID: 488
[GAttribute17(0)]
[GAttribute18(1)]
[ComVisible(false)]
public abstract class GClass254
{
	// Token: 0x06000F80 RID: 3968 RVA: 0x0001040D File Offset: 0x0000E60D
	public bool GetProcessDictionaryKeys()
	{
		return this.processDictionaryKeys;
	}

	// Token: 0x06000F81 RID: 3969 RVA: 0x00010415 File Offset: 0x0000E615
	public void SetProcessDictionaryKeys(bool bool_0)
	{
		this.processDictionaryKeys = bool_0;
	}

	// Token: 0x06000F82 RID: 3970 RVA: 0x0001041E File Offset: 0x0000E61E
	public bool GetProcessExtensionDataNames()
	{
		return this.processExtensionDataNames;
	}

	// Token: 0x06000F83 RID: 3971 RVA: 0x00010426 File Offset: 0x0000E626
	public void SetProcessExtensionDataNames(bool bool_0)
	{
		this.processExtensionDataNames = bool_0;
	}

	// Token: 0x06000F84 RID: 3972 RVA: 0x0001042F File Offset: 0x0000E62F
	public bool GetOverrideSpecifiedNames()
	{
		return this.overrideSpecifiedNames;
	}

	// Token: 0x06000F85 RID: 3973 RVA: 0x00010437 File Offset: 0x0000E637
	public void SetOverrideSpecifiedNames(bool bool_0)
	{
		this.overrideSpecifiedNames = bool_0;
	}

	// Token: 0x06000F86 RID: 3974 RVA: 0x00010440 File Offset: 0x0000E640
	public virtual string GetPropertyName(string string_0, bool bool_0)
	{
		if (bool_0 && !this.GetOverrideSpecifiedNames())
		{
			return string_0;
		}
		return this.Method12215(string_0);
	}

	// Token: 0x06000F87 RID: 3975 RVA: 0x00010456 File Offset: 0x0000E656
	public virtual string GetExtensionDataName(string string_0)
	{
		if (!this.GetProcessExtensionDataNames())
		{
			return string_0;
		}
		return this.Method12215(string_0);
	}

	// Token: 0x06000F88 RID: 3976 RVA: 0x00010469 File Offset: 0x0000E669
	public virtual string GetDictionaryKey(string string_0)
	{
		if (!this.GetProcessDictionaryKeys())
		{
			return string_0;
		}
		return this.Method12215(string_0);
	}

	// Token: 0x06000F89 RID: 3977
	protected abstract string Method12215(string string_0);

	// Token: 0x06000F8A RID: 3978 RVA: 0x0006430C File Offset: 0x0006250C
	public override int GetHashCode()
	{
		return ((base.GetType().GetHashCode() * 397 ^ this.GetProcessDictionaryKeys().GetHashCode()) * 397 ^ this.GetProcessExtensionDataNames().GetHashCode()) * 397 ^ this.GetOverrideSpecifiedNames().GetHashCode();
	}

	// Token: 0x06000F8B RID: 3979 RVA: 0x0001047C File Offset: 0x0000E67C
	[GAttribute18(2)]
	public override bool Equals(object obj)
	{
		return this.IsEquivalentTo(obj as GClass254);
	}

	// Token: 0x06000F8C RID: 3980 RVA: 0x00064364 File Offset: 0x00062564
	[GAttribute18(2)]
	protected bool IsEquivalentTo(GClass254 gclass254_0)
	{
		return gclass254_0 != null && (base.GetType() == gclass254_0.GetType() && this.GetProcessDictionaryKeys() == gclass254_0.GetProcessDictionaryKeys() && this.GetProcessExtensionDataNames() == gclass254_0.GetProcessExtensionDataNames()) && this.GetOverrideSpecifiedNames() == gclass254_0.GetOverrideSpecifiedNames();
	}

	// Token: 0x04000786 RID: 1926
	private bool processDictionaryKeys;

	// Token: 0x04000787 RID: 1927
	private bool processExtensionDataNames;

	// Token: 0x04000788 RID: 1928
	private bool overrideSpecifiedNames;
}
