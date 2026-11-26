using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000103 RID: 259
[GAttribute18(1)]
[GAttribute17(0)]
public abstract class GClass104
{
	// Token: 0x060008F9 RID: 2297 RVA: 0x0000BB48 File Offset: 0x00009D48
	protected GClass104(GClass102 gclass102_0)
	{
		GClass228.Method12216(gclass102_0, "serializer");
		this.jsonSerializer2 = gclass102_0;
		this._recoveredType17753200 = gclass102_0.RecoveredType17751205;
	}

	// Token: 0x060008FA RID: 2298 RVA: 0x0000BB6E File Offset: 0x00009D6E
	internal GClass238<string, object> Method4116()
	{
		if (this._recoveredType24513198 == null)
		{
			this._recoveredType24513198 = new GClass238<string, object>(EqualityComparer<string>.Default, new GClass104.GClass107(), "A different value already has the Id '{0}'.", "A different Id has already been assigned for value '{0}'. This error may be caused by an object being reused multiple times during deserialization and can be fixed with the setting ObjectCreationHandling.Replace.");
		}
		return this._recoveredType24513198;
	}

	// Token: 0x060008FB RID: 2299 RVA: 0x00051E94 File Offset: 0x00050094
	protected GEnum24 Method4117([GAttribute17(2)] GClass268 gclass268_0, GClass200 gclass200_0)
	{
		GEnum24? nullable7775_ = gclass200_0.GetNullable7775_9913();
		if (nullable7775_ != null)
		{
			return nullable7775_.GetValueOrDefault();
		}
		GEnum24? genum = (gclass268_0 != null) ? gclass268_0.GetNullable6949_8953() : null;
		if (genum == null)
		{
			return this.jsonSerializer2.nullValueHandling2;
		}
		return genum.GetValueOrDefault();
	}

	// Token: 0x060008FC RID: 2300 RVA: 0x0000BB9D File Offset: 0x00009D9D
	private GClass489 Method4118([GAttribute17(2)] object object_0, [GAttribute17(2)] object object_1, string string_0, Exception exception_0)
	{
		if (this.errorContext2 == null)
		{
			this.errorContext2 = new GClass489(object_0, object_1, string_0, exception_0);
		}
		if (this.errorContext2.Error != exception_0)
		{
			throw new InvalidOperationException("Current error context error is different to requested error.");
		}
		return this.errorContext2;
	}

	// Token: 0x060008FD RID: 2301 RVA: 0x0000BBD7 File Offset: 0x00009DD7
	protected void Method4119()
	{
		if (this.errorContext2 == null)
		{
			throw new InvalidOperationException("Could not clear error context. Error context is already null.");
		}
		this.errorContext2 = null;
	}

	// Token: 0x060008FE RID: 2302 RVA: 0x00051EEC File Offset: 0x000500EC
	[GAttribute18(2)]
	protected bool Method4120(object object_0, GClass262 gclass262_0, object object_1, GInterface5 ginterface5_0, [GAttribute17(1)] string string_0, [GAttribute17(1)] Exception exception_0)
	{
		GClass489 gclass = this.Method4118(object_0, object_1, string_0, exception_0);
		if (this._recoveredType17753200 != null && this._recoveredType17753200.GetLevelFilter() >= TraceLevel.Error && !gclass.GetFlag10909_14383())
		{
			gclass.SetFlag10909_14384(true);
			string text = (base.GetType() == typeof(GClass106)) ? "Error serializing" : "Error deserializing";
			if (gclass262_0 != null)
			{
				string str = text;
				string str2 = " ";
				Type underlyingType = gclass262_0.GetUnderlyingType();
				text = str + str2 + ((underlyingType != null) ? underlyingType.ToString() : null);
			}
			text = text + ". " + exception_0.Message;
			if (!(exception_0 is GException0))
			{
				text = GStruct29.Method3522(ginterface5_0, string_0, text);
			}
			this._recoveredType17753200.WriteTrace(TraceLevel.Error, text, exception_0);
		}
		if (gclass262_0 != null && object_0 != null)
		{
			gclass262_0.InvokeErrorCallbacks(object_0, this.jsonSerializer2.Method1785(), gclass);
		}
		if (!gclass.Handled)
		{
			this.jsonSerializer2.Method3857(new GEventArgs1(object_0, gclass));
		}
		return gclass.Handled;
	}

	// Token: 0x040004E8 RID: 1256
	[GAttribute17(2)]
	private GClass489 errorContext2;

	// Token: 0x040004E9 RID: 1257
	[GAttribute17(new byte[]
	{
		2,
		1,
		1
	})]
	private GClass238<string, object> _recoveredType24513198;

	// Token: 0x040004EA RID: 1258
	internal readonly GClass102 jsonSerializer2;

	// Token: 0x040004EB RID: 1259
	[GAttribute17(2)]
	internal readonly GInterface16 _recoveredType17753200;

	// Token: 0x040004EC RID: 1260
	[GAttribute17(2)]
	protected GClass103 _recoveredType03193201;

	// Token: 0x02000104 RID: 260
	[GAttribute18(0)]
	public sealed class GClass107 : IEqualityComparer<object>
	{
		// Token: 0x060008FF RID: 2303 RVA: 0x0000BBF3 File Offset: 0x00009DF3
		[GAttribute18(2)]
		private bool Method4114(object object_0, object object_1)
		{
			return object_0 == object_1;
		}

		// Token: 0x06000900 RID: 2304 RVA: 0x0000BBF9 File Offset: 0x00009DF9
		bool IEqualityComparer<object>.Equals(object x, object y)
		{
			return this.Method4114(x, y);
		}

		// Token: 0x06000901 RID: 2305 RVA: 0x0000BC03 File Offset: 0x00009E03
		[GAttribute18(1)]
		private int Method4115(object object_0)
		{
			return RuntimeHelpers.GetHashCode(object_0);
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x0000BC0B File Offset: 0x00009E0B
		int IEqualityComparer<object>.GetHashCode(object obj)
		{
			return this.Method4115(obj);
		}
	}
}
