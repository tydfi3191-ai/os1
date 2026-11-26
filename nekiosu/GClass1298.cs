using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

// Token: 0x020009B2 RID: 2482
[ComVisible(false)]
public class GClass1298 : IDisposable
{
	// Token: 0x0600458C RID: 17804 RVA: 0x001C2DCC File Offset: 0x001C0FCC
	static GClass1298()
	{
		GClass348 gclass = new GClass348();
		gclass.SetMaxWorkerThreads(64);
		gclass.Method9344(true);
		gclass.SetIdleTimeout(300000);
		GClass1298.threadPool = new GClass364(gclass);
		GClass1298.gameLog = GClass1479.smethod_6(GEnum206.Network, true);
		ServicePointManager.Expect100Continue = false;
		ServicePointManager.DefaultConnectionLimit = 12;
		ServicePointManager.CheckCertificateRevocationList = false;
		foreach (SecurityProtocolType securityProtocolType in new int[]
		{
			3072,
			768,
			192
		})
		{
			try
			{
				GClass1298.gameLog.method_3(string.Format("Attempting to use protocol {0}..", securityProtocolType), (GEnum245)1);
				ServicePointManager.SecurityProtocol = securityProtocolType;
				GClass1298.gameLog.method_3("Success!", (GEnum245)1);
				break;
			}
			catch
			{
			}
		}
	}

	// Token: 0x0600458D RID: 17805 RVA: 0x001C2E9C File Offset: 0x001C109C
	public GClass1298(string string_0, params object[] object_0)
	{
		this.method_1((object_0.Length == 0) ? string_0 : string.Format(string_0, object_0));
	}

	// Token: 0x0600458E RID: 17806 RVA: 0x00031927 File Offset: 0x0002FB27
	public string method_0()
	{
		return this.url;
	}

	// Token: 0x0600458F RID: 17807 RVA: 0x0003192F File Offset: 0x0002FB2F
	private void method_1(string string_0)
	{
		if (!string_0.StartsWith("https://"))
		{
			string_0 = "https://" + string_0.Replace("http://", string.Empty);
		}
		this.url = string_0;
	}

	// Token: 0x06004590 RID: 17808 RVA: 0x00031961 File Offset: 0x0002FB61
	public bool method_2()
	{
		return this.isFailedOrAborted;
	}

	// Token: 0x06004591 RID: 17809 RVA: 0x00031969 File Offset: 0x0002FB69
	private void method_3(bool bool_0)
	{
		this.isFailedOrAborted = bool_0;
	}

	// Token: 0x06004592 RID: 17810 RVA: 0x00031972 File Offset: 0x0002FB72
	public bool method_4()
	{
		return this.isSucceeded;
	}

	// Token: 0x06004593 RID: 17811 RVA: 0x0003197A File Offset: 0x0002FB7A
	private void method_5(bool bool_0)
	{
		this.isSucceeded = bool_0;
	}

	// Token: 0x06004594 RID: 17812 RVA: 0x001C2F08 File Offset: 0x001C1108
	public void method_6(GClass1298.GDelegate104 gdelegate104_0)
	{
		GClass1298.GDelegate104 gdelegate = this.uploadProgress;
		GClass1298.GDelegate104 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GClass1298.GDelegate104 value = (GClass1298.GDelegate104)Delegate.Combine(gdelegate2, gdelegate104_0);
			gdelegate = Interlocked.CompareExchange<GClass1298.GDelegate104>(ref this.uploadProgress, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06004595 RID: 17813 RVA: 0x001C2F40 File Offset: 0x001C1140
	public void method_7(GClass1298.GDelegate104 gdelegate104_0)
	{
		GClass1298.GDelegate104 gdelegate = this.downloadProgress;
		GClass1298.GDelegate104 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GClass1298.GDelegate104 value = (GClass1298.GDelegate104)Delegate.Combine(gdelegate2, gdelegate104_0);
			gdelegate = Interlocked.CompareExchange<GClass1298.GDelegate104>(ref this.downloadProgress, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06004596 RID: 17814 RVA: 0x001C2F78 File Offset: 0x001C1178
	public void method_8(GClass1298.GDelegate105 gdelegate105_0)
	{
		GClass1298.GDelegate105 gdelegate = this.completed;
		GClass1298.GDelegate105 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GClass1298.GDelegate105 value = (GClass1298.GDelegate105)Delegate.Combine(gdelegate2, gdelegate105_0);
			gdelegate = Interlocked.CompareExchange<GClass1298.GDelegate105>(ref this.completed, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06004597 RID: 17815 RVA: 0x001C2FB0 File Offset: 0x001C11B0
	public void method_9(GClass1298.GDelegate106 gdelegate106_0)
	{
		GClass1298.GDelegate106 gdelegate = this.responseReceived;
		GClass1298.GDelegate106 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GClass1298.GDelegate106 value = (GClass1298.GDelegate106)Delegate.Combine(gdelegate2, gdelegate106_0);
			gdelegate = Interlocked.CompareExchange<GClass1298.GDelegate106>(ref this.responseReceived, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06004598 RID: 17816 RVA: 0x001C2FE8 File Offset: 0x001C11E8
	~GClass1298()
	{
		this.method_24(false);
	}

	// Token: 0x06004599 RID: 17817 RVA: 0x00031983 File Offset: 0x0002FB83
	protected virtual HttpWebRequest CreateHttpRequest()
	{
		GClass516.smethod_8("HTTP, downloads, telemetry and updates");
		return null;
	}

	// Token: 0x0600459A RID: 17818 RVA: 0x00031990 File Offset: 0x0002FB90
	private IPEndPoint method_10(ServicePoint servicePoint_0, IPEndPoint ipendPoint_0, int int_0)
	{
		this.usedIPv6 |= (ipendPoint_0.AddressFamily == AddressFamily.InterNetworkV6);
		return null;
	}

	// Token: 0x0600459B RID: 17819 RVA: 0x000319AA File Offset: 0x0002FBAA
	protected virtual Stream CreateResponseStream()
	{
		return new MemoryStream();
	}

	// Token: 0x0600459C RID: 17820 RVA: 0x001C3018 File Offset: 0x001C1218
	public string method_11()
	{
		string result;
		try
		{
			this.responseStream.Seek(0L, SeekOrigin.Begin);
			result = new StreamReader(this.responseStream, Encoding.UTF8).ReadToEnd();
		}
		catch
		{
			result = null;
		}
		return result;
	}

	// Token: 0x0600459D RID: 17821 RVA: 0x001C306C File Offset: 0x001C126C
	public byte[] method_12()
	{
		byte[] result;
		try
		{
			MemoryStream memoryStream = new MemoryStream((int)this.responseStream.Length);
			try
			{
				this.responseStream.Seek(0L, SeekOrigin.Begin);
				this.responseStream.CopyTo(memoryStream);
				result = memoryStream.ToArray();
			}
			finally
			{
				((IDisposable)memoryStream).Dispose();
			}
		}
		catch
		{
			result = null;
		}
		return result;
	}

	// Token: 0x0600459E RID: 17822 RVA: 0x001C30E0 File Offset: 0x001C12E0
	public void Start()
	{
		this.workItem = GClass1298.threadPool.Method36622(new Action(this.method_13), (GEnum59)2);
		if (GClass1298.threadPool.GetNumber6512_8339() == GClass1298.threadPool.GetMaxThreads())
		{
			GClass1298.gameLog.method_3("WARNING: ThreadPool is saturated!", (GEnum245)3);
		}
	}

	// Token: 0x0600459F RID: 17823 RVA: 0x001C3130 File Offset: 0x001C1330
	private void method_13()
	{
		if (this.method_2())
		{
			return;
		}
		if (GClass517.smethod_1(this.url))
		{
			this.method_14();
			return;
		}
		this.method_3(true);
		WebException exception_ = new WebException("Offline build: network services are disabled.", WebExceptionStatus.RequestCanceled);
		GClass1298.GDelegate105 gdelegate = this.completed;
		if (gdelegate != null)
		{
			gdelegate(this, exception_);
		}
		if (!this.keepHandlers)
		{
			this.method_21();
		}
	}

	// Token: 0x060045A0 RID: 17824 RVA: 0x001C3190 File Offset: 0x001C1390
	private void method_14()
	{
		this.description = "beatmap mirror";
		this.lastActivityTicks = DateTime.Now.Ticks;
		try
		{
			this.httpResponse = GClass517.Get(this.url, this.idleTimeoutMs, delegate(HttpWebRequest httpWebRequest_0)
			{
				this.httpRequest = httpWebRequest_0;
			});
			GClass1298.GDelegate106 gdelegate = this.responseReceived;
			if (gdelegate != null)
			{
				gdelegate(this);
			}
			long contentLength = this.httpResponse.ContentLength;
			this.responseStream = this.CreateResponseStream();
			this.bytesRead = 0;
			this.networkStream = this.httpResponse.GetResponseStream();
			byte[] array = new byte[32768];
			int num;
			while ((num = this.networkStream.Read(array, 0, array.Length)) > 0)
			{
				if (this.method_2())
				{
					return;
				}
				this.responseStream.Write(array, 0, num);
				this.bytesRead += num;
				this.lastActivityTicks = DateTime.Now.Ticks;
				GClass1298.GDelegate104 gdelegate2 = this.downloadProgress;
				if (gdelegate2 != null)
				{
					gdelegate2(this, (long)this.bytesRead, contentLength);
				}
			}
			this.networkStream.Dispose();
			this.networkStream = null;
			this.Finish(null);
		}
		catch (Exception exception_)
		{
			if (!this.method_2())
			{
				this.Finish(exception_);
			}
		}
	}

	// Token: 0x060045A1 RID: 17825 RVA: 0x001C32D4 File Offset: 0x001C14D4
	public void method_15(Action<HttpWebRequest> action_0)
	{
		Action<HttpWebRequest> action = this.requestCustomizers;
		Action<HttpWebRequest> action2;
		do
		{
			action2 = action;
			Action<HttpWebRequest> value = (Action<HttpWebRequest>)Delegate.Combine(action2, action_0);
			action = Interlocked.CompareExchange<Action<HttpWebRequest>>(ref this.requestCustomizers, value, action2);
		}
		while (action != action2);
	}

	// Token: 0x060045A2 RID: 17826 RVA: 0x000319B1 File Offset: 0x0002FBB1
	public virtual void RunSynchronously()
	{
		GClass516.smethod_8("synchronous network services");
	}

	// Token: 0x060045A3 RID: 17827 RVA: 0x001C330C File Offset: 0x001C150C
	protected virtual void Finish(Exception exception_0)
	{
		if (this.method_2())
		{
			return;
		}
		WebException ex = exception_0 as WebException;
		if (ex != null)
		{
			bool flag = true;
			HttpWebResponse httpWebResponse = ex.Response as HttpWebResponse;
			HttpStatusCode? httpStatusCode = new HttpStatusCode?((httpWebResponse != null) ? httpWebResponse.StatusCode : HttpStatusCode.RequestTimeout);
			if (httpStatusCode != null)
			{
				HttpStatusCode valueOrDefault = httpStatusCode.GetValueOrDefault();
				if (valueOrDefault - HttpStatusCode.Forbidden > 2)
				{
					if (valueOrDefault == HttpStatusCode.RequestTimeout && this.method_23())
					{
						exception_0 = new WebException(string.Format("Timeout to {0} ({1}) after {2} seconds idle (read {3} bytes).", new object[]
						{
							this.method_0(),
							this.description,
							this.method_22() / 1000L,
							this.bytesRead
						}), WebExceptionStatus.Timeout);
					}
				}
				else
				{
					flag = false;
				}
			}
			if (flag)
			{
				int num = this.retriesLeft;
				this.retriesLeft = num - 1;
				if (num > 0 && this.bytesRead == 0)
				{
					GClass1298.gameLog.method_3(string.Format("Request to {0} ({1}) failed with {2} (retrying {3}/{4}).", new object[]
					{
						this.method_0(),
						this.description,
						httpStatusCode,
						2 - this.retriesLeft,
						2
					}), (GEnum245)1);
					this.method_13();
					return;
				}
			}
			if (GClass1298.usingFallbackPath == null && flag && this.usedIPv6)
			{
				GClass1298.usingFallbackPath = new bool?(true);
				GClass1298.gameLog.method_3("---------------------- USING FALLBACK PATH! ---------------------", (GEnum245)1);
			}
			GClass1298.gameLog.method_3(string.Format("Request to {0} ({1}) failed with {2} (FAILED).", this.method_0(), this.description, httpStatusCode), (GEnum245)1);
		}
		else if (exception_0 == null)
		{
			if (GClass1298.usingFallbackPath == null)
			{
				GClass1298.usingFallbackPath = new bool?(false);
			}
			GClass1298.gameLog.method_3(string.Concat(new string[]
			{
				"Request to ",
				this.method_0(),
				" (",
				this.description,
				") successfully completed!"
			}), (GEnum245)1);
		}
		HttpWebResponse httpWebResponse2 = this.httpResponse;
		if (httpWebResponse2 != null)
		{
			httpWebResponse2.Close();
		}
		GClass1298.GDelegate105 gdelegate = this.completed;
		if (gdelegate != null)
		{
			gdelegate(this, exception_0);
		}
		if (!this.keepHandlers)
		{
			this.method_21();
		}
		if (exception_0 != null)
		{
			this.method_3(true);
			return;
		}
		this.method_5(true);
	}

	// Token: 0x060045A4 RID: 17828 RVA: 0x001C3548 File Offset: 0x001C1748
	private void method_16()
	{
		try
		{
			HttpWebRequest httpWebRequest = this.httpRequest;
			if (httpWebRequest != null)
			{
				httpWebRequest.Abort();
			}
			HttpWebResponse httpWebResponse = this.httpResponse;
			if (httpWebResponse != null)
			{
				httpWebResponse.Close();
			}
		}
		catch
		{
		}
	}

	// Token: 0x060045A5 RID: 17829 RVA: 0x000319BD File Offset: 0x0002FBBD
	public void method_17()
	{
		if (!this.method_2())
		{
			this.method_3(true);
			this.method_16();
			GInterface29 ginterface = this.workItem;
			if (ginterface != null)
			{
				ginterface.Method134352();
			}
			this.workItem = null;
			if (!this.keepHandlers)
			{
				this.method_21();
			}
		}
	}

	// Token: 0x060045A6 RID: 17830 RVA: 0x000319FB File Offset: 0x0002FBFB
	public void method_18(byte[] byte_0)
	{
		this.requestBody.Write(byte_0, 0, byte_0.Length);
	}

	// Token: 0x060045A7 RID: 17831 RVA: 0x00031A0D File Offset: 0x0002FC0D
	public void method_19(string string_0, byte[] byte_0)
	{
		this.files.Add(string_0, byte_0);
	}

	// Token: 0x060045A8 RID: 17832 RVA: 0x00031A1C File Offset: 0x0002FC1C
	public void method_20(string string_0, string string_1)
	{
		this.formFields.Add(string_0, string_1);
	}

	// Token: 0x060045A9 RID: 17833 RVA: 0x001C358C File Offset: 0x001C178C
	private void method_21()
	{
		this.uploadProgress = null;
		this.downloadProgress = null;
		this.completed = null;
		this.responseReceived = null;
		try
		{
			HttpWebRequest httpWebRequest = this.httpRequest;
			if (((httpWebRequest != null) ? httpWebRequest.ServicePoint.BindIPEndPointDelegate : null) != null)
			{
				ServicePoint servicePoint = this.httpRequest.ServicePoint;
				servicePoint.BindIPEndPointDelegate = (BindIPEndPoint)Delegate.Remove(servicePoint.BindIPEndPointDelegate, new BindIPEndPoint(this.method_10));
			}
		}
		catch
		{
		}
	}

	// Token: 0x060045AA RID: 17834 RVA: 0x001C3610 File Offset: 0x001C1810
	private long method_22()
	{
		return (DateTime.Now.Ticks - this.lastActivityTicks) / 10000L;
	}

	// Token: 0x060045AB RID: 17835 RVA: 0x00031A2B File Offset: 0x0002FC2B
	private bool method_23()
	{
		return this.method_22() > (long)this.idleTimeoutMs;
	}

	// Token: 0x060045AC RID: 17836 RVA: 0x001C363C File Offset: 0x001C183C
	protected void method_24(bool bool_0)
	{
		if (!this.isDisposed)
		{
			this.isDisposed = true;
			if (!(this.responseStream is MemoryStream))
			{
				Stream stream = this.responseStream;
				if (stream != null)
				{
					stream.Dispose();
				}
			}
			Stream stream2 = this.networkStream;
			if (stream2 != null)
			{
				stream2.Dispose();
			}
			HttpWebResponse httpWebResponse = this.httpResponse;
			if (httpWebResponse != null)
			{
				httpWebResponse.Close();
			}
			this.method_21();
		}
	}

	// Token: 0x060045AD RID: 17837 RVA: 0x00031A3C File Offset: 0x0002FC3C
	public void Dispose()
	{
		this.method_24(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060045AE RID: 17838 RVA: 0x001C36A0 File Offset: 0x001C18A0
	public void method_25(int int_0)
	{
		this.maxRetries = int_0;
		this.retriesLeft = int_0;
	}

	// Token: 0x040032EA RID: 13034
	private string url;

	// Token: 0x040032EB RID: 13035
	private bool isFailedOrAborted;

	// Token: 0x040032EC RID: 13036
	private bool isSucceeded;

	// Token: 0x040032ED RID: 13037
	private GClass1298.GDelegate104 uploadProgress;

	// Token: 0x040032EE RID: 13038
	private GClass1298.GDelegate104 downloadProgress;

	// Token: 0x040032EF RID: 13039
	private GClass1298.GDelegate105 completed;

	// Token: 0x040032F0 RID: 13040
	private GClass1298.GDelegate106 responseReceived;

	// Token: 0x040032F1 RID: 13041
	public bool keepHandlers;

	// Token: 0x040032F2 RID: 13042
	public bool isUpdateDownload;

	// Token: 0x040032F3 RID: 13043
	public Dictionary<string, string> formFields = new Dictionary<string, string>();

	// Token: 0x040032F4 RID: 13044
	public Dictionary<string, byte[]> files = new Dictionary<string, byte[]>();

	// Token: 0x040032F5 RID: 13045
	public Dictionary<string, string> extraHeaders = new Dictionary<string, string>();

	// Token: 0x040032F6 RID: 13046
	public int idleTimeoutMs = 16384;

	// Token: 0x040032F7 RID: 13047
	private static GClass1479 gameLog;

	// Token: 0x040032F8 RID: 13048
	private static GClass364 threadPool;

	// Token: 0x040032F9 RID: 13049
	private GInterface29 workItem;

	// Token: 0x040032FA RID: 13050
	private string description;

	// Token: 0x040032FB RID: 13051
	private HttpWebRequest httpRequest;

	// Token: 0x040032FC RID: 13052
	private HttpWebResponse httpResponse;

	// Token: 0x040032FD RID: 13053
	private Stream networkStream;

	// Token: 0x040032FE RID: 13054
	private static AddressFamily? preferredAddressFamily = new AddressFamily?(AddressFamily.InterNetwork);

	// Token: 0x040032FF RID: 13055
	public static bool httpCompatibilityMode = false;

	// Token: 0x04003300 RID: 13056
	private static bool? usingFallbackPath;

	// Token: 0x04003301 RID: 13057
	private bool usedIPv6;

	// Token: 0x04003302 RID: 13058
	private int bytesRead;

	// Token: 0x04003303 RID: 13059
	private readonly MemoryStream requestBody = new MemoryStream();

	// Token: 0x04003304 RID: 13060
	public Stream responseStream;

	// Token: 0x04003305 RID: 13061
	private Action<HttpWebRequest> requestCustomizers;

	// Token: 0x04003306 RID: 13062
	private long lastActivityTicks;

	// Token: 0x04003307 RID: 13063
	private bool isDisposed;

	// Token: 0x04003308 RID: 13064
	private int maxRetries = 2;

	// Token: 0x04003309 RID: 13065
	private int retriesLeft = 2;

	// Token: 0x0400330A RID: 13066
	public static bool hasInvalidCertificate;

	// Token: 0x020009B3 RID: 2483
	// (Invoke) Token: 0x060045B1 RID: 17841
	public delegate void GDelegate104(GClass1298 gclass1298_0, long long_0, long long_1);

	// Token: 0x020009B4 RID: 2484
	// (Invoke) Token: 0x060045B5 RID: 17845
	public delegate void GDelegate105(GClass1298 gclass1298_0, Exception exception_0);

	// Token: 0x020009B5 RID: 2485
	// (Invoke) Token: 0x060045B9 RID: 17849
	public delegate void GDelegate106(GClass1298 gclass1298_0);
}
