using System;
using System.IO;
using System.Runtime.InteropServices;

// Token: 0x020002DF RID: 735
[ComVisible(false)]
public class GClass411 : GInterface41
{
	// Token: 0x0600160F RID: 5647 RVA: 0x00013FE8 File Offset: 0x000121E8
	public GClass411(string string_0)
	{
		this._recoveredType02811323 = new GClass409(string_0);
	}

	// Token: 0x06001610 RID: 5648 RVA: 0x00077968 File Offset: 0x00075B68
	public virtual bool Method11363(string string_0)
	{
		bool result = false;
		if (string_0 != null)
		{
			string string_ = (string_0.Length > 0) ? Path.GetFullPath(string_0) : string.Empty;
			result = this._recoveredType02811323.Method11363(string_);
		}
		return result;
	}

	// Token: 0x04000A6C RID: 2668
	private GClass409 _recoveredType02811323;
}
