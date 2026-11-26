using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;

// Token: 0x02000150 RID: 336
[ComVisible(false)]
public sealed class GClass154
{
	// Token: 0x06000B61 RID: 2913 RVA: 0x0005C398 File Offset: 0x0005A598
	public GClass154()
	{
		this.SetFlag5117_6423(true);
		this.SetFlag5112_6413(true);
	}

	// Token: 0x06000B62 RID: 2914 RVA: 0x0000D704 File Offset: 0x0000B904
	public string GetText5091_6370()
	{
		return this.text2;
	}

	// Token: 0x06000B63 RID: 2915 RVA: 0x0000D70C File Offset: 0x0000B90C
	public void SetText5091_6371(string string_0)
	{
		this.text2 = string_0;
	}

	// Token: 0x06000B64 RID: 2916 RVA: 0x0000D715 File Offset: 0x0000B915
	public string GetText5092_6372()
	{
		return this.text3;
	}

	// Token: 0x06000B65 RID: 2917 RVA: 0x0000D71D File Offset: 0x0000B91D
	public void SetText5092_6373(string string_0)
	{
		this.text3 = string_0;
	}

	// Token: 0x06000B66 RID: 2918 RVA: 0x0000D726 File Offset: 0x0000B926
	public bool? GetNullable5093_6374()
	{
		return this.nullable2;
	}

	// Token: 0x06000B67 RID: 2919 RVA: 0x0000D72E File Offset: 0x0000B92E
	public void SetNullable5093_6375(bool? nullable_0)
	{
		this.nullable2 = nullable_0;
	}

	// Token: 0x06000B68 RID: 2920 RVA: 0x0000D737 File Offset: 0x0000B937
	public bool? GetNullable5094_6376()
	{
		return this.nullable3;
	}

	// Token: 0x06000B69 RID: 2921 RVA: 0x0000D73F File Offset: 0x0000B93F
	public void SetNullable5094_6377(bool? nullable_0)
	{
		this.nullable3 = nullable_0;
	}

	// Token: 0x06000B6A RID: 2922 RVA: 0x0000D748 File Offset: 0x0000B948
	public bool? GetNullable5095_6378()
	{
		return this.nullable4;
	}

	// Token: 0x06000B6B RID: 2923 RVA: 0x0000D750 File Offset: 0x0000B950
	public void SetNullable5095_6379(bool? nullable_0)
	{
		this.nullable4 = nullable_0;
	}

	// Token: 0x06000B6C RID: 2924 RVA: 0x0000D759 File Offset: 0x0000B959
	public bool? GetNullable5096_6380()
	{
		return this.nullable5;
	}

	// Token: 0x06000B6D RID: 2925 RVA: 0x0000D761 File Offset: 0x0000B961
	public void SetNullable5096_6381(bool? nullable_0)
	{
		this.nullable5 = nullable_0;
	}

	// Token: 0x06000B6E RID: 2926 RVA: 0x0000D76A File Offset: 0x0000B96A
	public string GetText5097_6382()
	{
		return this.text4;
	}

	// Token: 0x06000B6F RID: 2927 RVA: 0x0000D772 File Offset: 0x0000B972
	public void SetText5097_6383(string string_0)
	{
		this.text4 = string_0;
	}

	// Token: 0x06000B70 RID: 2928 RVA: 0x0000D77B File Offset: 0x0000B97B
	public GEnum109? GetNullable5098_6384()
	{
		return this.nullable6;
	}

	// Token: 0x06000B71 RID: 2929 RVA: 0x0000D783 File Offset: 0x0000B983
	public void SetNullable5098_6385(GEnum109? nullable_0)
	{
		this.nullable6 = nullable_0;
	}

	// Token: 0x06000B72 RID: 2930 RVA: 0x0000D78C File Offset: 0x0000B98C
	public string GetText5099_6386()
	{
		return this.text5;
	}

	// Token: 0x06000B73 RID: 2931 RVA: 0x0000D794 File Offset: 0x0000B994
	public void SetText5099_6387(string string_0)
	{
		this.text5 = string_0;
	}

	// Token: 0x06000B74 RID: 2932 RVA: 0x0000D79D File Offset: 0x0000B99D
	public int? GetNullable5100_6388()
	{
		return this.nullable7;
	}

	// Token: 0x06000B75 RID: 2933 RVA: 0x0000D7A5 File Offset: 0x0000B9A5
	public void SetNullable5100_6389(int? nullable_0)
	{
		this.nullable7 = nullable_0;
	}

	// Token: 0x06000B76 RID: 2934 RVA: 0x0000D7AE File Offset: 0x0000B9AE
	public int? GetNullable5101_6390()
	{
		return this.nullable8;
	}

	// Token: 0x06000B77 RID: 2935 RVA: 0x0000D7B6 File Offset: 0x0000B9B6
	public void SetNullable5101_6391(int? nullable_0)
	{
		this.nullable8 = nullable_0;
	}

	// Token: 0x06000B78 RID: 2936 RVA: 0x0000D7BF File Offset: 0x0000B9BF
	public double? GetNullable5102_6392()
	{
		return this.nullable9;
	}

	// Token: 0x06000B79 RID: 2937 RVA: 0x0000D7C7 File Offset: 0x0000B9C7
	public void SetNullable5102_6393(double? nullable_0)
	{
		this.nullable9 = nullable_0;
	}

	// Token: 0x06000B7A RID: 2938 RVA: 0x0000D7D0 File Offset: 0x0000B9D0
	public double? GetNullable5103_6394()
	{
		return this.nullable10;
	}

	// Token: 0x06000B7B RID: 2939 RVA: 0x0000D7D8 File Offset: 0x0000B9D8
	public void SetNullable5103_6395(double? nullable_0)
	{
		this.nullable10 = nullable_0;
	}

	// Token: 0x06000B7C RID: 2940 RVA: 0x0000D7E1 File Offset: 0x0000B9E1
	public double? GetNullable5104_6396()
	{
		return this.nullable11;
	}

	// Token: 0x06000B7D RID: 2941 RVA: 0x0000D7E9 File Offset: 0x0000B9E9
	public void SetNullable5104_6397(double? nullable_0)
	{
		this.nullable11 = nullable_0;
	}

	// Token: 0x06000B7E RID: 2942 RVA: 0x0000D7F2 File Offset: 0x0000B9F2
	public bool? GetNullable5105_6398()
	{
		return this.nullable12;
	}

	// Token: 0x06000B7F RID: 2943 RVA: 0x0000D7FA File Offset: 0x0000B9FA
	public void SetNullable5105_6399(bool? nullable_0)
	{
		this.nullable12 = nullable_0;
	}

	// Token: 0x06000B80 RID: 2944 RVA: 0x0000D803 File Offset: 0x0000BA03
	public bool? GetNullable5106_6400()
	{
		return this.nullable13;
	}

	// Token: 0x06000B81 RID: 2945 RVA: 0x0000D80B File Offset: 0x0000BA0B
	public void SetNullable5106_6401(bool? nullable_0)
	{
		this.nullable13 = nullable_0;
	}

	// Token: 0x06000B82 RID: 2946 RVA: 0x0000D814 File Offset: 0x0000BA14
	public int? GetNullable5107_6402()
	{
		return this.nullable14;
	}

	// Token: 0x06000B83 RID: 2947 RVA: 0x0000D81C File Offset: 0x0000BA1C
	public void SetNullable5107_6403(int? nullable_0)
	{
		this.nullable14 = nullable_0;
	}

	// Token: 0x06000B84 RID: 2948 RVA: 0x0000D825 File Offset: 0x0000BA25
	public int? GetNullable5108_6404()
	{
		return this.nullable15;
	}

	// Token: 0x06000B85 RID: 2949 RVA: 0x0000D82D File Offset: 0x0000BA2D
	public void SetNullable5108_6405(int? nullable_0)
	{
		this.nullable15 = nullable_0;
	}

	// Token: 0x06000B86 RID: 2950 RVA: 0x0000D836 File Offset: 0x0000BA36
	public IList<GClass154> GetIList5109_6406()
	{
		return this.iList2;
	}

	// Token: 0x06000B87 RID: 2951 RVA: 0x0000D83E File Offset: 0x0000BA3E
	public void SetIList5109_6407(IList<GClass154> ilist_0)
	{
		this.iList2 = ilist_0;
	}

	// Token: 0x06000B88 RID: 2952 RVA: 0x0000D847 File Offset: 0x0000BA47
	public bool GetFlag5110_6408()
	{
		return this.flag2;
	}

	// Token: 0x06000B89 RID: 2953 RVA: 0x0000D84F File Offset: 0x0000BA4F
	public void SetFlag5110_6409(bool bool_0)
	{
		this.flag2 = bool_0;
	}

	// Token: 0x06000B8A RID: 2954 RVA: 0x0000D858 File Offset: 0x0000BA58
	public GClass154 GetRecoveredType11435111_6410()
	{
		return this._recoveredType11435111;
	}

	// Token: 0x06000B8B RID: 2955 RVA: 0x0000D860 File Offset: 0x0000BA60
	public void SetRecoveredType11435111_6411(GClass154 gclass154_0)
	{
		this._recoveredType11435111 = gclass154_0;
	}

	// Token: 0x06000B8C RID: 2956 RVA: 0x0000D869 File Offset: 0x0000BA69
	public bool GetFlag5112_6412()
	{
		return this.flag3;
	}

	// Token: 0x06000B8D RID: 2957 RVA: 0x0000D871 File Offset: 0x0000BA71
	public void SetFlag5112_6413(bool bool_0)
	{
		this.flag3 = bool_0;
	}

	// Token: 0x06000B8E RID: 2958 RVA: 0x0000D87A File Offset: 0x0000BA7A
	public bool GetFlag5113_6414()
	{
		return this.flag4;
	}

	// Token: 0x06000B8F RID: 2959 RVA: 0x0000D882 File Offset: 0x0000BA82
	public void SetFlag5113_6415(bool bool_0)
	{
		this.flag4 = bool_0;
	}

	// Token: 0x06000B90 RID: 2960 RVA: 0x0000D88B File Offset: 0x0000BA8B
	public IDictionary<string, GClass154> GetIDictionary5114_6416()
	{
		return this.iDictionary2;
	}

	// Token: 0x06000B91 RID: 2961 RVA: 0x0000D893 File Offset: 0x0000BA93
	public void SetIDictionary5114_6417(IDictionary<string, GClass154> idictionary_0)
	{
		this.iDictionary2 = idictionary_0;
	}

	// Token: 0x06000B92 RID: 2962 RVA: 0x0000D89C File Offset: 0x0000BA9C
	public GClass154 GetRecoveredType11435115_6418()
	{
		return this._recoveredType11435115;
	}

	// Token: 0x06000B93 RID: 2963 RVA: 0x0000D8A4 File Offset: 0x0000BAA4
	public void SetRecoveredType11435115_6419(GClass154 gclass154_0)
	{
		this._recoveredType11435115 = gclass154_0;
	}

	// Token: 0x06000B94 RID: 2964 RVA: 0x0000D8AD File Offset: 0x0000BAAD
	public IDictionary<string, GClass154> GetIDictionary5116_6420()
	{
		return this.iDictionary3;
	}

	// Token: 0x06000B95 RID: 2965 RVA: 0x0000D8B5 File Offset: 0x0000BAB5
	public void SetIDictionary5116_6421(IDictionary<string, GClass154> idictionary_0)
	{
		this.iDictionary3 = idictionary_0;
	}

	// Token: 0x06000B96 RID: 2966 RVA: 0x0000D8BE File Offset: 0x0000BABE
	public bool GetFlag5117_6422()
	{
		return this.flag5;
	}

	// Token: 0x06000B97 RID: 2967 RVA: 0x0000D8C6 File Offset: 0x0000BAC6
	public void SetFlag5117_6423(bool bool_0)
	{
		this.flag5 = bool_0;
	}

	// Token: 0x06000B98 RID: 2968 RVA: 0x0000D8CF File Offset: 0x0000BACF
	public string GetText5118_6424()
	{
		return this.text6;
	}

	// Token: 0x06000B99 RID: 2969 RVA: 0x0000D8D7 File Offset: 0x0000BAD7
	public void SetText5118_6425(string string_0)
	{
		this.text6 = string_0;
	}

	// Token: 0x06000B9A RID: 2970 RVA: 0x0000D8E0 File Offset: 0x0000BAE0
	public IList<GClass495> GetIList5119_6426()
	{
		return this.iList3;
	}

	// Token: 0x06000B9B RID: 2971 RVA: 0x0000D8E8 File Offset: 0x0000BAE8
	public void SetIList5119_6427(IList<GClass495> ilist_0)
	{
		this.iList3 = ilist_0;
	}

	// Token: 0x06000B9C RID: 2972 RVA: 0x0000D8F1 File Offset: 0x0000BAF1
	public GEnum109? GetNullable5120_6428()
	{
		return this.nullable16;
	}

	// Token: 0x06000B9D RID: 2973 RVA: 0x0000D8F9 File Offset: 0x0000BAF9
	public void SetNullable5120_6429(GEnum109? nullable_0)
	{
		this.nullable16 = nullable_0;
	}

	// Token: 0x06000B9E RID: 2974 RVA: 0x0000D902 File Offset: 0x0000BB02
	public GClass495 GetJToken5121_6430()
	{
		return this.jToken2;
	}

	// Token: 0x06000B9F RID: 2975 RVA: 0x0000D90A File Offset: 0x0000BB0A
	public void SetJToken5121_6431(GClass495 gclass495_0)
	{
		this.jToken2 = gclass495_0;
	}

	// Token: 0x06000BA0 RID: 2976 RVA: 0x0000D913 File Offset: 0x0000BB13
	public IList<GClass154> GetIList5122_6432()
	{
		return this.iList4;
	}

	// Token: 0x06000BA1 RID: 2977 RVA: 0x0000D91B File Offset: 0x0000BB1B
	public void SetIList5122_6433(IList<GClass154> ilist_0)
	{
		this.iList4 = ilist_0;
	}

	// Token: 0x06000BA2 RID: 2978 RVA: 0x0000D924 File Offset: 0x0000BB24
	public string GetText5123_6434()
	{
		return this.text7;
	}

	// Token: 0x06000BA3 RID: 2979 RVA: 0x0000D92C File Offset: 0x0000BB2C
	public void SetText5123_6435(string string_0)
	{
		this.text7 = string_0;
	}

	// Token: 0x06000BA4 RID: 2980 RVA: 0x0000D935 File Offset: 0x0000BB35
	internal string GetText5124_6436()
	{
		return this.text8;
	}

	// Token: 0x06000BA5 RID: 2981 RVA: 0x0000D93D File Offset: 0x0000BB3D
	internal void SetText5124_6437(string string_0)
	{
		this.text8 = string_0;
	}

	// Token: 0x06000BA6 RID: 2982 RVA: 0x0000D946 File Offset: 0x0000BB46
	internal string GetText5125_6438()
	{
		return this.text9;
	}

	// Token: 0x06000BA7 RID: 2983 RVA: 0x0000D94E File Offset: 0x0000BB4E
	internal string GetText5126_6439()
	{
		return this.text10;
	}

	// Token: 0x06000BA8 RID: 2984 RVA: 0x0000D956 File Offset: 0x0000BB56
	internal void SetText5126_6440(string string_0)
	{
		this.text10 = string_0;
	}

	// Token: 0x06000BA9 RID: 2985 RVA: 0x0000D95F File Offset: 0x0000BB5F
	internal bool GetFlag5127_6441()
	{
		return this.flag6;
	}

	// Token: 0x06000BAA RID: 2986 RVA: 0x0000D967 File Offset: 0x0000BB67
	internal void SetFlag5127_6442(bool bool_0)
	{
		this.flag6 = bool_0;
	}

	// Token: 0x06000BAB RID: 2987 RVA: 0x0000D970 File Offset: 0x0000BB70
	public static GClass154 Method6443(GClass86 gclass86_0)
	{
		return GClass154.Method6443(gclass86_0, new GClass224());
	}

	// Token: 0x06000BAC RID: 2988 RVA: 0x0000D97D File Offset: 0x0000BB7D
	public static GClass154 Method6443(GClass86 gclass86_0, GClass224 gclass224_0)
	{
		GClass228.Method12216(gclass86_0, "reader");
		GClass228.Method12216(gclass224_0, "resolver");
		return new GClass241(gclass224_0).Read(gclass86_0);
	}

	// Token: 0x06000BAD RID: 2989 RVA: 0x0000D9A1 File Offset: 0x0000BBA1
	public static GClass154 Method6445(string string_0)
	{
		return GClass154.Method6445(string_0, new GClass224());
	}

	// Token: 0x06000BAE RID: 2990 RVA: 0x0005C3D4 File Offset: 0x0005A5D4
	public static GClass154 Method6445(string string_0, GClass224 gclass224_0)
	{
		GClass228.Method12216(string_0, "json");
		GClass86 gclass = new GClass88(new StringReader(string_0));
		GClass154 result;
		try
		{
			result = GClass154.Method6443(gclass, gclass224_0);
		}
		finally
		{
			((IDisposable)gclass).Dispose();
		}
		return result;
	}

	// Token: 0x06000BAF RID: 2991 RVA: 0x0000D9AE File Offset: 0x0000BBAE
	public void Method6447(GClass92 gclass92_0)
	{
		this.Method6447(gclass92_0, new GClass224());
	}

	// Token: 0x06000BB0 RID: 2992 RVA: 0x0000D9BC File Offset: 0x0000BBBC
	public void Method6447(GClass92 gclass92_0, GClass224 gclass224_0)
	{
		GClass228.Method12216(gclass92_0, "writer");
		GClass228.Method12216(gclass224_0, "resolver");
		new GClass99(gclass92_0, gclass224_0).Method6919(this);
	}

	// Token: 0x06000BB1 RID: 2993 RVA: 0x0005C41C File Offset: 0x0005A61C
	public override string ToString()
	{
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		GClass94 gclass = new GClass94(stringWriter);
		gclass.SetFormatting((GEnum20)1);
		this.Method6447(gclass);
		return stringWriter.ToString();
	}

	// Token: 0x040005A1 RID: 1441
	private string text2;

	// Token: 0x040005A2 RID: 1442
	private string text3;

	// Token: 0x040005A3 RID: 1443
	private bool? nullable2;

	// Token: 0x040005A4 RID: 1444
	private bool? nullable3;

	// Token: 0x040005A5 RID: 1445
	private bool? nullable4;

	// Token: 0x040005A6 RID: 1446
	private bool? nullable5;

	// Token: 0x040005A7 RID: 1447
	private string text4;

	// Token: 0x040005A8 RID: 1448
	private GEnum109? nullable6;

	// Token: 0x040005A9 RID: 1449
	private string text5;

	// Token: 0x040005AA RID: 1450
	private int? nullable7;

	// Token: 0x040005AB RID: 1451
	private int? nullable8;

	// Token: 0x040005AC RID: 1452
	private double? nullable9;

	// Token: 0x040005AD RID: 1453
	private double? nullable10;

	// Token: 0x040005AE RID: 1454
	private double? nullable11;

	// Token: 0x040005AF RID: 1455
	private bool? nullable12;

	// Token: 0x040005B0 RID: 1456
	private bool? nullable13;

	// Token: 0x040005B1 RID: 1457
	private int? nullable14;

	// Token: 0x040005B2 RID: 1458
	private int? nullable15;

	// Token: 0x040005B3 RID: 1459
	private IList<GClass154> iList2;

	// Token: 0x040005B4 RID: 1460
	private bool flag2;

	// Token: 0x040005B5 RID: 1461
	private GClass154 _recoveredType11435111;

	// Token: 0x040005B6 RID: 1462
	private bool flag3;

	// Token: 0x040005B7 RID: 1463
	private bool flag4;

	// Token: 0x040005B8 RID: 1464
	private IDictionary<string, GClass154> iDictionary2;

	// Token: 0x040005B9 RID: 1465
	private GClass154 _recoveredType11435115;

	// Token: 0x040005BA RID: 1466
	private IDictionary<string, GClass154> iDictionary3;

	// Token: 0x040005BB RID: 1467
	private bool flag5;

	// Token: 0x040005BC RID: 1468
	private string text6;

	// Token: 0x040005BD RID: 1469
	private IList<GClass495> iList3;

	// Token: 0x040005BE RID: 1470
	private GEnum109? nullable16;

	// Token: 0x040005BF RID: 1471
	private GClass495 jToken2;

	// Token: 0x040005C0 RID: 1472
	private IList<GClass154> iList4;

	// Token: 0x040005C1 RID: 1473
	private string text7;

	// Token: 0x040005C2 RID: 1474
	private string text8;

	// Token: 0x040005C3 RID: 1475
	private readonly string text9 = Guid.NewGuid().ToString("N");

	// Token: 0x040005C4 RID: 1476
	private string text10;

	// Token: 0x040005C5 RID: 1477
	private bool flag6;
}
