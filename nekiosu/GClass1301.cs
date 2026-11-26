using System;
using System.Net;

// Token: 0x020009B9 RID: 2489
public sealed class GClass1301 : GClass1298
{
	// Token: 0x060045CA RID: 17866 RVA: 0x001C36C0 File Offset: 0x001C18C0
	public GClass1301(string string_0, string string_1, string string_2, bool bool_0) : base(GClass526.string_2 + "/users", Array.Empty<object>())
	{
		base.method_20("user[username]", string_0);
		base.method_20("user[user_email]", string_1);
		base.method_20("user[password]", string_2);
		base.method_20("check", bool_0 ? "1" : "0");
	}

	// Token: 0x060045CB RID: 17867 RVA: 0x00031AF2 File Offset: 0x0002FCF2
	protected override HttpWebRequest CreateHttpRequest()
	{
		HttpWebRequest httpWebRequest = base.CreateHttpRequest();
		httpWebRequest.Accept = "application/json";
		return httpWebRequest;
	}
}
