using System;
using System.Globalization;
using System.Runtime.InteropServices;

// Token: 0x0200038D RID: 909
[ComVisible(false)]
public struct GStruct88 : IEquatable<GStruct88>
{
	// Token: 0x17000152 RID: 338
	// (get) Token: 0x06001C30 RID: 7216 RVA: 0x00017DB1 File Offset: 0x00015FB1
	public static GStruct88 TransparentBlack
	{
		get
		{
			return new GStruct88(0U);
		}
	}

	// Token: 0x17000153 RID: 339
	// (get) Token: 0x06001C31 RID: 7217 RVA: 0x00017DB9 File Offset: 0x00015FB9
	public static GStruct88 TransparentWhite
	{
		get
		{
			return new GStruct88(16777215U);
		}
	}

	// Token: 0x17000154 RID: 340
	// (get) Token: 0x06001C32 RID: 7218 RVA: 0x00017DC5 File Offset: 0x00015FC5
	public static GStruct88 AliceBlue
	{
		get
		{
			return new GStruct88(4293982463U);
		}
	}

	// Token: 0x17000155 RID: 341
	// (get) Token: 0x06001C33 RID: 7219 RVA: 0x00017DD1 File Offset: 0x00015FD1
	public static GStruct88 AntiqueWhite
	{
		get
		{
			return new GStruct88(4294634455U);
		}
	}

	// Token: 0x17000156 RID: 342
	// (get) Token: 0x06001C34 RID: 7220 RVA: 0x00017DDD File Offset: 0x00015FDD
	public static GStruct88 Aqua
	{
		get
		{
			return new GStruct88(4278255615U);
		}
	}

	// Token: 0x17000157 RID: 343
	// (get) Token: 0x06001C35 RID: 7221 RVA: 0x00017DE9 File Offset: 0x00015FE9
	public static GStruct88 Aquamarine
	{
		get
		{
			return new GStruct88(4286578644U);
		}
	}

	// Token: 0x17000158 RID: 344
	// (get) Token: 0x06001C36 RID: 7222 RVA: 0x00017DF5 File Offset: 0x00015FF5
	public static GStruct88 Azure
	{
		get
		{
			return new GStruct88(4293984255U);
		}
	}

	// Token: 0x17000159 RID: 345
	// (get) Token: 0x06001C37 RID: 7223 RVA: 0x00017E01 File Offset: 0x00016001
	public static GStruct88 Beige
	{
		get
		{
			return new GStruct88(4294309340U);
		}
	}

	// Token: 0x1700015A RID: 346
	// (get) Token: 0x06001C38 RID: 7224 RVA: 0x00017E0D File Offset: 0x0001600D
	public static GStruct88 Bisque
	{
		get
		{
			return new GStruct88(4294960324U);
		}
	}

	// Token: 0x1700015B RID: 347
	// (get) Token: 0x06001C39 RID: 7225 RVA: 0x00017E19 File Offset: 0x00016019
	public static GStruct88 Black
	{
		get
		{
			return new GStruct88(4278190080U);
		}
	}

	// Token: 0x1700015C RID: 348
	// (get) Token: 0x06001C3A RID: 7226 RVA: 0x00017E25 File Offset: 0x00016025
	public static GStruct88 BlanchedAlmond
	{
		get
		{
			return new GStruct88(4294962125U);
		}
	}

	// Token: 0x1700015D RID: 349
	// (get) Token: 0x06001C3B RID: 7227 RVA: 0x00017E31 File Offset: 0x00016031
	public static GStruct88 Blue
	{
		get
		{
			return new GStruct88(4278190335U);
		}
	}

	// Token: 0x1700015E RID: 350
	// (get) Token: 0x06001C3C RID: 7228 RVA: 0x00017E3D File Offset: 0x0001603D
	public static GStruct88 BlueViolet
	{
		get
		{
			return new GStruct88(4287245282U);
		}
	}

	// Token: 0x1700015F RID: 351
	// (get) Token: 0x06001C3D RID: 7229 RVA: 0x00017E49 File Offset: 0x00016049
	public static GStruct88 Brown
	{
		get
		{
			return new GStruct88(4289014314U);
		}
	}

	// Token: 0x17000160 RID: 352
	// (get) Token: 0x06001C3E RID: 7230 RVA: 0x00017E55 File Offset: 0x00016055
	public static GStruct88 BurlyWood
	{
		get
		{
			return new GStruct88(4292786311U);
		}
	}

	// Token: 0x17000161 RID: 353
	// (get) Token: 0x06001C3F RID: 7231 RVA: 0x00017E61 File Offset: 0x00016061
	public static GStruct88 CadetBlue
	{
		get
		{
			return new GStruct88(4284456608U);
		}
	}

	// Token: 0x17000162 RID: 354
	// (get) Token: 0x06001C40 RID: 7232 RVA: 0x00017E6D File Offset: 0x0001606D
	public static GStruct88 Chartreuse
	{
		get
		{
			return new GStruct88(4286578432U);
		}
	}

	// Token: 0x17000163 RID: 355
	// (get) Token: 0x06001C41 RID: 7233 RVA: 0x00017E79 File Offset: 0x00016079
	public static GStruct88 Chocolate
	{
		get
		{
			return new GStruct88(4291979550U);
		}
	}

	// Token: 0x17000164 RID: 356
	// (get) Token: 0x06001C42 RID: 7234 RVA: 0x00017E85 File Offset: 0x00016085
	public static GStruct88 Coral
	{
		get
		{
			return new GStruct88(4294934352U);
		}
	}

	// Token: 0x17000165 RID: 357
	// (get) Token: 0x06001C43 RID: 7235 RVA: 0x00017E91 File Offset: 0x00016091
	public static GStruct88 CornflowerBlue
	{
		get
		{
			return new GStruct88(4284782061U);
		}
	}

	// Token: 0x17000166 RID: 358
	// (get) Token: 0x06001C44 RID: 7236 RVA: 0x00017E9D File Offset: 0x0001609D
	public static GStruct88 Cornsilk
	{
		get
		{
			return new GStruct88(4294965468U);
		}
	}

	// Token: 0x17000167 RID: 359
	// (get) Token: 0x06001C45 RID: 7237 RVA: 0x00017EA9 File Offset: 0x000160A9
	public static GStruct88 Crimson
	{
		get
		{
			return new GStruct88(4292613180U);
		}
	}

	// Token: 0x17000168 RID: 360
	// (get) Token: 0x06001C46 RID: 7238 RVA: 0x00017DDD File Offset: 0x00015FDD
	public static GStruct88 Cyan
	{
		get
		{
			return new GStruct88(4278255615U);
		}
	}

	// Token: 0x17000169 RID: 361
	// (get) Token: 0x06001C47 RID: 7239 RVA: 0x00017EB5 File Offset: 0x000160B5
	public static GStruct88 DarkBlue
	{
		get
		{
			return new GStruct88(4278190219U);
		}
	}

	// Token: 0x1700016A RID: 362
	// (get) Token: 0x06001C48 RID: 7240 RVA: 0x00017EC1 File Offset: 0x000160C1
	public static GStruct88 DarkCyan
	{
		get
		{
			return new GStruct88(4278225803U);
		}
	}

	// Token: 0x1700016B RID: 363
	// (get) Token: 0x06001C49 RID: 7241 RVA: 0x00017ECD File Offset: 0x000160CD
	public static GStruct88 DarkGoldenrod
	{
		get
		{
			return new GStruct88(4290283019U);
		}
	}

	// Token: 0x1700016C RID: 364
	// (get) Token: 0x06001C4A RID: 7242 RVA: 0x00017ED9 File Offset: 0x000160D9
	public static GStruct88 DarkGray
	{
		get
		{
			return new GStruct88(4289309097U);
		}
	}

	// Token: 0x1700016D RID: 365
	// (get) Token: 0x06001C4B RID: 7243 RVA: 0x00017EE5 File Offset: 0x000160E5
	public static GStruct88 DarkGreen
	{
		get
		{
			return new GStruct88(4278215680U);
		}
	}

	// Token: 0x1700016E RID: 366
	// (get) Token: 0x06001C4C RID: 7244 RVA: 0x00017EF1 File Offset: 0x000160F1
	public static GStruct88 DarkKhaki
	{
		get
		{
			return new GStruct88(4290623339U);
		}
	}

	// Token: 0x1700016F RID: 367
	// (get) Token: 0x06001C4D RID: 7245 RVA: 0x00017EFD File Offset: 0x000160FD
	public static GStruct88 DarkMagenta
	{
		get
		{
			return new GStruct88(4287299723U);
		}
	}

	// Token: 0x17000170 RID: 368
	// (get) Token: 0x06001C4E RID: 7246 RVA: 0x00017F09 File Offset: 0x00016109
	public static GStruct88 DarkOliveGreen
	{
		get
		{
			return new GStruct88(4283788079U);
		}
	}

	// Token: 0x17000171 RID: 369
	// (get) Token: 0x06001C4F RID: 7247 RVA: 0x00017F15 File Offset: 0x00016115
	public static GStruct88 DarkOrange
	{
		get
		{
			return new GStruct88(4294937600U);
		}
	}

	// Token: 0x17000172 RID: 370
	// (get) Token: 0x06001C50 RID: 7248 RVA: 0x00017F21 File Offset: 0x00016121
	public static GStruct88 DarkOrchid
	{
		get
		{
			return new GStruct88(4288230092U);
		}
	}

	// Token: 0x17000173 RID: 371
	// (get) Token: 0x06001C51 RID: 7249 RVA: 0x00017F2D File Offset: 0x0001612D
	public static GStruct88 DarkRed
	{
		get
		{
			return new GStruct88(4287299584U);
		}
	}

	// Token: 0x17000174 RID: 372
	// (get) Token: 0x06001C52 RID: 7250 RVA: 0x00017F39 File Offset: 0x00016139
	public static GStruct88 DarkSalmon
	{
		get
		{
			return new GStruct88(4293498490U);
		}
	}

	// Token: 0x17000175 RID: 373
	// (get) Token: 0x06001C53 RID: 7251 RVA: 0x00017F45 File Offset: 0x00016145
	public static GStruct88 DarkSeaGreen
	{
		get
		{
			return new GStruct88(4287609995U);
		}
	}

	// Token: 0x17000176 RID: 374
	// (get) Token: 0x06001C54 RID: 7252 RVA: 0x00017F51 File Offset: 0x00016151
	public static GStruct88 DarkSlateBlue
	{
		get
		{
			return new GStruct88(4282924427U);
		}
	}

	// Token: 0x17000177 RID: 375
	// (get) Token: 0x06001C55 RID: 7253 RVA: 0x00017F5D File Offset: 0x0001615D
	public static GStruct88 DarkSlateGray
	{
		get
		{
			return new GStruct88(4281290575U);
		}
	}

	// Token: 0x17000178 RID: 376
	// (get) Token: 0x06001C56 RID: 7254 RVA: 0x00017F69 File Offset: 0x00016169
	public static GStruct88 DarkTurquoise
	{
		get
		{
			return new GStruct88(4278243025U);
		}
	}

	// Token: 0x17000179 RID: 377
	// (get) Token: 0x06001C57 RID: 7255 RVA: 0x00017F75 File Offset: 0x00016175
	public static GStruct88 DarkViolet
	{
		get
		{
			return new GStruct88(4287889619U);
		}
	}

	// Token: 0x1700017A RID: 378
	// (get) Token: 0x06001C58 RID: 7256 RVA: 0x00017F81 File Offset: 0x00016181
	public static GStruct88 DeepPink
	{
		get
		{
			return new GStruct88(4294907027U);
		}
	}

	// Token: 0x1700017B RID: 379
	// (get) Token: 0x06001C59 RID: 7257 RVA: 0x00017F8D File Offset: 0x0001618D
	public static GStruct88 DeepSkyBlue
	{
		get
		{
			return new GStruct88(4278239231U);
		}
	}

	// Token: 0x1700017C RID: 380
	// (get) Token: 0x06001C5A RID: 7258 RVA: 0x00017F99 File Offset: 0x00016199
	public static GStruct88 DimGray
	{
		get
		{
			return new GStruct88(4285098345U);
		}
	}

	// Token: 0x1700017D RID: 381
	// (get) Token: 0x06001C5B RID: 7259 RVA: 0x00017FA5 File Offset: 0x000161A5
	public static GStruct88 DodgerBlue
	{
		get
		{
			return new GStruct88(4280193279U);
		}
	}

	// Token: 0x1700017E RID: 382
	// (get) Token: 0x06001C5C RID: 7260 RVA: 0x00017FB1 File Offset: 0x000161B1
	public static GStruct88 Firebrick
	{
		get
		{
			return new GStruct88(4289864226U);
		}
	}

	// Token: 0x1700017F RID: 383
	// (get) Token: 0x06001C5D RID: 7261 RVA: 0x00017FBD File Offset: 0x000161BD
	public static GStruct88 FloralWhite
	{
		get
		{
			return new GStruct88(4294966000U);
		}
	}

	// Token: 0x17000180 RID: 384
	// (get) Token: 0x06001C5E RID: 7262 RVA: 0x00017FC9 File Offset: 0x000161C9
	public static GStruct88 ForestGreen
	{
		get
		{
			return new GStruct88(4280453922U);
		}
	}

	// Token: 0x17000181 RID: 385
	// (get) Token: 0x06001C5F RID: 7263 RVA: 0x00017FD5 File Offset: 0x000161D5
	public static GStruct88 Fuchsia
	{
		get
		{
			return new GStruct88(4294902015U);
		}
	}

	// Token: 0x17000182 RID: 386
	// (get) Token: 0x06001C60 RID: 7264 RVA: 0x00017FE1 File Offset: 0x000161E1
	public static GStruct88 Gainsboro
	{
		get
		{
			return new GStruct88(4292664540U);
		}
	}

	// Token: 0x17000183 RID: 387
	// (get) Token: 0x06001C61 RID: 7265 RVA: 0x00017FED File Offset: 0x000161ED
	public static GStruct88 GhostWhite
	{
		get
		{
			return new GStruct88(4294506751U);
		}
	}

	// Token: 0x17000184 RID: 388
	// (get) Token: 0x06001C62 RID: 7266 RVA: 0x00017FF9 File Offset: 0x000161F9
	public static GStruct88 Gold
	{
		get
		{
			return new GStruct88(4294956800U);
		}
	}

	// Token: 0x17000185 RID: 389
	// (get) Token: 0x06001C63 RID: 7267 RVA: 0x00018005 File Offset: 0x00016205
	public static GStruct88 Goldenrod
	{
		get
		{
			return new GStruct88(4292519200U);
		}
	}

	// Token: 0x17000186 RID: 390
	// (get) Token: 0x06001C64 RID: 7268 RVA: 0x00018011 File Offset: 0x00016211
	public static GStruct88 Gray
	{
		get
		{
			return new GStruct88(4286611584U);
		}
	}

	// Token: 0x17000187 RID: 391
	// (get) Token: 0x06001C65 RID: 7269 RVA: 0x0001801D File Offset: 0x0001621D
	public static GStruct88 Green
	{
		get
		{
			return new GStruct88(4278222848U);
		}
	}

	// Token: 0x17000188 RID: 392
	// (get) Token: 0x06001C66 RID: 7270 RVA: 0x00018029 File Offset: 0x00016229
	public static GStruct88 GreenYellow
	{
		get
		{
			return new GStruct88(4289593135U);
		}
	}

	// Token: 0x17000189 RID: 393
	// (get) Token: 0x06001C67 RID: 7271 RVA: 0x00018035 File Offset: 0x00016235
	public static GStruct88 Honeydew
	{
		get
		{
			return new GStruct88(4293984240U);
		}
	}

	// Token: 0x1700018A RID: 394
	// (get) Token: 0x06001C68 RID: 7272 RVA: 0x00018041 File Offset: 0x00016241
	public static GStruct88 HotPink
	{
		get
		{
			return new GStruct88(4294928820U);
		}
	}

	// Token: 0x1700018B RID: 395
	// (get) Token: 0x06001C69 RID: 7273 RVA: 0x0001804D File Offset: 0x0001624D
	public static GStruct88 IndianRed
	{
		get
		{
			return new GStruct88(4291648604U);
		}
	}

	// Token: 0x1700018C RID: 396
	// (get) Token: 0x06001C6A RID: 7274 RVA: 0x00018059 File Offset: 0x00016259
	public static GStruct88 Indigo
	{
		get
		{
			return new GStruct88(4283105410U);
		}
	}

	// Token: 0x1700018D RID: 397
	// (get) Token: 0x06001C6B RID: 7275 RVA: 0x00018065 File Offset: 0x00016265
	public static GStruct88 Ivory
	{
		get
		{
			return new GStruct88(4294967280U);
		}
	}

	// Token: 0x1700018E RID: 398
	// (get) Token: 0x06001C6C RID: 7276 RVA: 0x0001806E File Offset: 0x0001626E
	public static GStruct88 Khaki
	{
		get
		{
			return new GStruct88(4293977740U);
		}
	}

	// Token: 0x1700018F RID: 399
	// (get) Token: 0x06001C6D RID: 7277 RVA: 0x0001807A File Offset: 0x0001627A
	public static GStruct88 Lavender
	{
		get
		{
			return new GStruct88(4293322490U);
		}
	}

	// Token: 0x17000190 RID: 400
	// (get) Token: 0x06001C6E RID: 7278 RVA: 0x00018086 File Offset: 0x00016286
	public static GStruct88 LavenderBlush
	{
		get
		{
			return new GStruct88(4294963445U);
		}
	}

	// Token: 0x17000191 RID: 401
	// (get) Token: 0x06001C6F RID: 7279 RVA: 0x00018092 File Offset: 0x00016292
	public static GStruct88 LawnGreen
	{
		get
		{
			return new GStruct88(4286381056U);
		}
	}

	// Token: 0x17000192 RID: 402
	// (get) Token: 0x06001C70 RID: 7280 RVA: 0x0001809E File Offset: 0x0001629E
	public static GStruct88 LemonChiffon
	{
		get
		{
			return new GStruct88(4294965965U);
		}
	}

	// Token: 0x17000193 RID: 403
	// (get) Token: 0x06001C71 RID: 7281 RVA: 0x000180AA File Offset: 0x000162AA
	public static GStruct88 LightBlue
	{
		get
		{
			return new GStruct88(4289583334U);
		}
	}

	// Token: 0x17000194 RID: 404
	// (get) Token: 0x06001C72 RID: 7282 RVA: 0x000180B6 File Offset: 0x000162B6
	public static GStruct88 LightCoral
	{
		get
		{
			return new GStruct88(4293951616U);
		}
	}

	// Token: 0x17000195 RID: 405
	// (get) Token: 0x06001C73 RID: 7283 RVA: 0x000180C2 File Offset: 0x000162C2
	public static GStruct88 LightCyan
	{
		get
		{
			return new GStruct88(4292935679U);
		}
	}

	// Token: 0x17000196 RID: 406
	// (get) Token: 0x06001C74 RID: 7284 RVA: 0x000180CE File Offset: 0x000162CE
	public static GStruct88 LightGoldenrodYellow
	{
		get
		{
			return new GStruct88(4294638290U);
		}
	}

	// Token: 0x17000197 RID: 407
	// (get) Token: 0x06001C75 RID: 7285 RVA: 0x000180DA File Offset: 0x000162DA
	public static GStruct88 LightGreen
	{
		get
		{
			return new GStruct88(4287688336U);
		}
	}

	// Token: 0x17000198 RID: 408
	// (get) Token: 0x06001C76 RID: 7286 RVA: 0x000180E6 File Offset: 0x000162E6
	public static GStruct88 LightGray
	{
		get
		{
			return new GStruct88(4292072403U);
		}
	}

	// Token: 0x17000199 RID: 409
	// (get) Token: 0x06001C77 RID: 7287 RVA: 0x000180F2 File Offset: 0x000162F2
	public static GStruct88 LightPink
	{
		get
		{
			return new GStruct88(4294948545U);
		}
	}

	// Token: 0x1700019A RID: 410
	// (get) Token: 0x06001C78 RID: 7288 RVA: 0x000180FE File Offset: 0x000162FE
	public static GStruct88 LightSalmon
	{
		get
		{
			return new GStruct88(4294942842U);
		}
	}

	// Token: 0x1700019B RID: 411
	// (get) Token: 0x06001C79 RID: 7289 RVA: 0x0001810A File Offset: 0x0001630A
	public static GStruct88 LightSeaGreen
	{
		get
		{
			return new GStruct88(4280332970U);
		}
	}

	// Token: 0x1700019C RID: 412
	// (get) Token: 0x06001C7A RID: 7290 RVA: 0x00018116 File Offset: 0x00016316
	public static GStruct88 LightSkyBlue
	{
		get
		{
			return new GStruct88(4287090426U);
		}
	}

	// Token: 0x1700019D RID: 413
	// (get) Token: 0x06001C7B RID: 7291 RVA: 0x00018122 File Offset: 0x00016322
	public static GStruct88 LightSlateGray
	{
		get
		{
			return new GStruct88(4286023833U);
		}
	}

	// Token: 0x1700019E RID: 414
	// (get) Token: 0x06001C7C RID: 7292 RVA: 0x0001812E File Offset: 0x0001632E
	public static GStruct88 LightSteelBlue
	{
		get
		{
			return new GStruct88(4289774814U);
		}
	}

	// Token: 0x1700019F RID: 415
	// (get) Token: 0x06001C7D RID: 7293 RVA: 0x0001813A File Offset: 0x0001633A
	public static GStruct88 LightYellow
	{
		get
		{
			return new GStruct88(4294967264U);
		}
	}

	// Token: 0x170001A0 RID: 416
	// (get) Token: 0x06001C7E RID: 7294 RVA: 0x00018143 File Offset: 0x00016343
	public static GStruct88 Lime
	{
		get
		{
			return new GStruct88(4278255360U);
		}
	}

	// Token: 0x170001A1 RID: 417
	// (get) Token: 0x06001C7F RID: 7295 RVA: 0x0001814F File Offset: 0x0001634F
	public static GStruct88 LimeGreen
	{
		get
		{
			return new GStruct88(4281519410U);
		}
	}

	// Token: 0x170001A2 RID: 418
	// (get) Token: 0x06001C80 RID: 7296 RVA: 0x0001815B File Offset: 0x0001635B
	public static GStruct88 Linen
	{
		get
		{
			return new GStruct88(4294635750U);
		}
	}

	// Token: 0x170001A3 RID: 419
	// (get) Token: 0x06001C81 RID: 7297 RVA: 0x00017FD5 File Offset: 0x000161D5
	public static GStruct88 Magenta
	{
		get
		{
			return new GStruct88(4294902015U);
		}
	}

	// Token: 0x170001A4 RID: 420
	// (get) Token: 0x06001C82 RID: 7298 RVA: 0x00018167 File Offset: 0x00016367
	public static GStruct88 Maroon
	{
		get
		{
			return new GStruct88(4286578688U);
		}
	}

	// Token: 0x170001A5 RID: 421
	// (get) Token: 0x06001C83 RID: 7299 RVA: 0x00018173 File Offset: 0x00016373
	public static GStruct88 MediumAquamarine
	{
		get
		{
			return new GStruct88(4284927402U);
		}
	}

	// Token: 0x170001A6 RID: 422
	// (get) Token: 0x06001C84 RID: 7300 RVA: 0x0001817F File Offset: 0x0001637F
	public static GStruct88 MediumBlue
	{
		get
		{
			return new GStruct88(4278190285U);
		}
	}

	// Token: 0x170001A7 RID: 423
	// (get) Token: 0x06001C85 RID: 7301 RVA: 0x0001818B File Offset: 0x0001638B
	public static GStruct88 MediumOrchid
	{
		get
		{
			return new GStruct88(4290401747U);
		}
	}

	// Token: 0x170001A8 RID: 424
	// (get) Token: 0x06001C86 RID: 7302 RVA: 0x00018197 File Offset: 0x00016397
	public static GStruct88 MediumPurple
	{
		get
		{
			return new GStruct88(4287852763U);
		}
	}

	// Token: 0x170001A9 RID: 425
	// (get) Token: 0x06001C87 RID: 7303 RVA: 0x000181A3 File Offset: 0x000163A3
	public static GStruct88 MediumSeaGreen
	{
		get
		{
			return new GStruct88(4282168177U);
		}
	}

	// Token: 0x170001AA RID: 426
	// (get) Token: 0x06001C88 RID: 7304 RVA: 0x000181AF File Offset: 0x000163AF
	public static GStruct88 MediumSlateBlue
	{
		get
		{
			return new GStruct88(4286277870U);
		}
	}

	// Token: 0x170001AB RID: 427
	// (get) Token: 0x06001C89 RID: 7305 RVA: 0x000181BB File Offset: 0x000163BB
	public static GStruct88 MediumSpringGreen
	{
		get
		{
			return new GStruct88(4278254234U);
		}
	}

	// Token: 0x170001AC RID: 428
	// (get) Token: 0x06001C8A RID: 7306 RVA: 0x000181C7 File Offset: 0x000163C7
	public static GStruct88 MediumTurquoise
	{
		get
		{
			return new GStruct88(4282962380U);
		}
	}

	// Token: 0x170001AD RID: 429
	// (get) Token: 0x06001C8B RID: 7307 RVA: 0x000181D3 File Offset: 0x000163D3
	public static GStruct88 MediumVioletRed
	{
		get
		{
			return new GStruct88(4291237253U);
		}
	}

	// Token: 0x170001AE RID: 430
	// (get) Token: 0x06001C8C RID: 7308 RVA: 0x000181DF File Offset: 0x000163DF
	public static GStruct88 MidnightBlue
	{
		get
		{
			return new GStruct88(4279834992U);
		}
	}

	// Token: 0x170001AF RID: 431
	// (get) Token: 0x06001C8D RID: 7309 RVA: 0x000181EB File Offset: 0x000163EB
	public static GStruct88 MintCream
	{
		get
		{
			return new GStruct88(4294311930U);
		}
	}

	// Token: 0x170001B0 RID: 432
	// (get) Token: 0x06001C8E RID: 7310 RVA: 0x000181F7 File Offset: 0x000163F7
	public static GStruct88 MistyRose
	{
		get
		{
			return new GStruct88(4294960353U);
		}
	}

	// Token: 0x170001B1 RID: 433
	// (get) Token: 0x06001C8F RID: 7311 RVA: 0x00018203 File Offset: 0x00016403
	public static GStruct88 Moccasin
	{
		get
		{
			return new GStruct88(4294960309U);
		}
	}

	// Token: 0x170001B2 RID: 434
	// (get) Token: 0x06001C90 RID: 7312 RVA: 0x0001820F File Offset: 0x0001640F
	public static GStruct88 NavajoWhite
	{
		get
		{
			return new GStruct88(4294958765U);
		}
	}

	// Token: 0x170001B3 RID: 435
	// (get) Token: 0x06001C91 RID: 7313 RVA: 0x0001821B File Offset: 0x0001641B
	public static GStruct88 Navy
	{
		get
		{
			return new GStruct88(4278190208U);
		}
	}

	// Token: 0x170001B4 RID: 436
	// (get) Token: 0x06001C92 RID: 7314 RVA: 0x00018227 File Offset: 0x00016427
	public static GStruct88 OldLace
	{
		get
		{
			return new GStruct88(4294833638U);
		}
	}

	// Token: 0x170001B5 RID: 437
	// (get) Token: 0x06001C93 RID: 7315 RVA: 0x00018233 File Offset: 0x00016433
	public static GStruct88 Olive
	{
		get
		{
			return new GStruct88(4286611456U);
		}
	}

	// Token: 0x170001B6 RID: 438
	// (get) Token: 0x06001C94 RID: 7316 RVA: 0x0001823F File Offset: 0x0001643F
	public static GStruct88 OliveDrab
	{
		get
		{
			return new GStruct88(4285238819U);
		}
	}

	// Token: 0x170001B7 RID: 439
	// (get) Token: 0x06001C95 RID: 7317 RVA: 0x0001824B File Offset: 0x0001644B
	public static GStruct88 Orange
	{
		get
		{
			return new GStruct88(4294944000U);
		}
	}

	// Token: 0x170001B8 RID: 440
	// (get) Token: 0x06001C96 RID: 7318 RVA: 0x00018257 File Offset: 0x00016457
	public static GStruct88 OrangeRed
	{
		get
		{
			return new GStruct88(4294919424U);
		}
	}

	// Token: 0x170001B9 RID: 441
	// (get) Token: 0x06001C97 RID: 7319 RVA: 0x00018263 File Offset: 0x00016463
	public static GStruct88 Orchid
	{
		get
		{
			return new GStruct88(4292505814U);
		}
	}

	// Token: 0x170001BA RID: 442
	// (get) Token: 0x06001C98 RID: 7320 RVA: 0x0001826F File Offset: 0x0001646F
	public static GStruct88 PaleGoldenrod
	{
		get
		{
			return new GStruct88(4293847210U);
		}
	}

	// Token: 0x170001BB RID: 443
	// (get) Token: 0x06001C99 RID: 7321 RVA: 0x0001827B File Offset: 0x0001647B
	public static GStruct88 PaleGreen
	{
		get
		{
			return new GStruct88(4288215960U);
		}
	}

	// Token: 0x170001BC RID: 444
	// (get) Token: 0x06001C9A RID: 7322 RVA: 0x00018287 File Offset: 0x00016487
	public static GStruct88 PaleTurquoise
	{
		get
		{
			return new GStruct88(4289720046U);
		}
	}

	// Token: 0x170001BD RID: 445
	// (get) Token: 0x06001C9B RID: 7323 RVA: 0x00018293 File Offset: 0x00016493
	public static GStruct88 PaleVioletRed
	{
		get
		{
			return new GStruct88(4292571283U);
		}
	}

	// Token: 0x170001BE RID: 446
	// (get) Token: 0x06001C9C RID: 7324 RVA: 0x0001829F File Offset: 0x0001649F
	public static GStruct88 PapayaWhip
	{
		get
		{
			return new GStruct88(4294963157U);
		}
	}

	// Token: 0x170001BF RID: 447
	// (get) Token: 0x06001C9D RID: 7325 RVA: 0x000182AB File Offset: 0x000164AB
	public static GStruct88 PeachPuff
	{
		get
		{
			return new GStruct88(4294957753U);
		}
	}

	// Token: 0x170001C0 RID: 448
	// (get) Token: 0x06001C9E RID: 7326 RVA: 0x000182B7 File Offset: 0x000164B7
	public static GStruct88 Peru
	{
		get
		{
			return new GStruct88(4291659071U);
		}
	}

	// Token: 0x170001C1 RID: 449
	// (get) Token: 0x06001C9F RID: 7327 RVA: 0x000182C3 File Offset: 0x000164C3
	public static GStruct88 Pink
	{
		get
		{
			return new GStruct88(4294951115U);
		}
	}

	// Token: 0x170001C2 RID: 450
	// (get) Token: 0x06001CA0 RID: 7328 RVA: 0x000182CF File Offset: 0x000164CF
	public static GStruct88 Plum
	{
		get
		{
			return new GStruct88(4292714717U);
		}
	}

	// Token: 0x170001C3 RID: 451
	// (get) Token: 0x06001CA1 RID: 7329 RVA: 0x000182DB File Offset: 0x000164DB
	public static GStruct88 PowderBlue
	{
		get
		{
			return new GStruct88(4289781990U);
		}
	}

	// Token: 0x170001C4 RID: 452
	// (get) Token: 0x06001CA2 RID: 7330 RVA: 0x000182E7 File Offset: 0x000164E7
	public static GStruct88 Purple
	{
		get
		{
			return new GStruct88(4286578816U);
		}
	}

	// Token: 0x170001C5 RID: 453
	// (get) Token: 0x06001CA3 RID: 7331 RVA: 0x000182F3 File Offset: 0x000164F3
	public static GStruct88 Red
	{
		get
		{
			return new GStruct88(4294901760U);
		}
	}

	// Token: 0x170001C6 RID: 454
	// (get) Token: 0x06001CA4 RID: 7332 RVA: 0x000182FF File Offset: 0x000164FF
	public static GStruct88 RosyBrown
	{
		get
		{
			return new GStruct88(4290547599U);
		}
	}

	// Token: 0x170001C7 RID: 455
	// (get) Token: 0x06001CA5 RID: 7333 RVA: 0x0001830B File Offset: 0x0001650B
	public static GStruct88 RoyalBlue
	{
		get
		{
			return new GStruct88(4282477025U);
		}
	}

	// Token: 0x170001C8 RID: 456
	// (get) Token: 0x06001CA6 RID: 7334 RVA: 0x00018317 File Offset: 0x00016517
	public static GStruct88 SaddleBrown
	{
		get
		{
			return new GStruct88(4287317267U);
		}
	}

	// Token: 0x170001C9 RID: 457
	// (get) Token: 0x06001CA7 RID: 7335 RVA: 0x00018323 File Offset: 0x00016523
	public static GStruct88 Salmon
	{
		get
		{
			return new GStruct88(4294606962U);
		}
	}

	// Token: 0x170001CA RID: 458
	// (get) Token: 0x06001CA8 RID: 7336 RVA: 0x0001832F File Offset: 0x0001652F
	public static GStruct88 SandyBrown
	{
		get
		{
			return new GStruct88(4294222944U);
		}
	}

	// Token: 0x170001CB RID: 459
	// (get) Token: 0x06001CA9 RID: 7337 RVA: 0x0001833B File Offset: 0x0001653B
	public static GStruct88 SeaGreen
	{
		get
		{
			return new GStruct88(4281240407U);
		}
	}

	// Token: 0x170001CC RID: 460
	// (get) Token: 0x06001CAA RID: 7338 RVA: 0x00018347 File Offset: 0x00016547
	public static GStruct88 SeaShell
	{
		get
		{
			return new GStruct88(4294964718U);
		}
	}

	// Token: 0x170001CD RID: 461
	// (get) Token: 0x06001CAB RID: 7339 RVA: 0x00018353 File Offset: 0x00016553
	public static GStruct88 Sienna
	{
		get
		{
			return new GStruct88(4288696877U);
		}
	}

	// Token: 0x170001CE RID: 462
	// (get) Token: 0x06001CAC RID: 7340 RVA: 0x0001835F File Offset: 0x0001655F
	public static GStruct88 Silver
	{
		get
		{
			return new GStruct88(4290822336U);
		}
	}

	// Token: 0x170001CF RID: 463
	// (get) Token: 0x06001CAD RID: 7341 RVA: 0x0001836B File Offset: 0x0001656B
	public static GStruct88 SkyBlue
	{
		get
		{
			return new GStruct88(4287090411U);
		}
	}

	// Token: 0x170001D0 RID: 464
	// (get) Token: 0x06001CAE RID: 7342 RVA: 0x00018377 File Offset: 0x00016577
	public static GStruct88 SlateBlue
	{
		get
		{
			return new GStruct88(4285160141U);
		}
	}

	// Token: 0x170001D1 RID: 465
	// (get) Token: 0x06001CAF RID: 7343 RVA: 0x00018383 File Offset: 0x00016583
	public static GStruct88 SlateGray
	{
		get
		{
			return new GStruct88(4285563024U);
		}
	}

	// Token: 0x170001D2 RID: 466
	// (get) Token: 0x06001CB0 RID: 7344 RVA: 0x0001838F File Offset: 0x0001658F
	public static GStruct88 Snow
	{
		get
		{
			return new GStruct88(4294966010U);
		}
	}

	// Token: 0x170001D3 RID: 467
	// (get) Token: 0x06001CB1 RID: 7345 RVA: 0x0001839B File Offset: 0x0001659B
	public static GStruct88 SpringGreen
	{
		get
		{
			return new GStruct88(4278255487U);
		}
	}

	// Token: 0x170001D4 RID: 468
	// (get) Token: 0x06001CB2 RID: 7346 RVA: 0x000183A7 File Offset: 0x000165A7
	public static GStruct88 SteelBlue
	{
		get
		{
			return new GStruct88(4282811060U);
		}
	}

	// Token: 0x170001D5 RID: 469
	// (get) Token: 0x06001CB3 RID: 7347 RVA: 0x000183B3 File Offset: 0x000165B3
	public static GStruct88 Tan
	{
		get
		{
			return new GStruct88(4291998860U);
		}
	}

	// Token: 0x170001D6 RID: 470
	// (get) Token: 0x06001CB4 RID: 7348 RVA: 0x000183BF File Offset: 0x000165BF
	public static GStruct88 Teal
	{
		get
		{
			return new GStruct88(4278222976U);
		}
	}

	// Token: 0x170001D7 RID: 471
	// (get) Token: 0x06001CB5 RID: 7349 RVA: 0x000183CB File Offset: 0x000165CB
	public static GStruct88 Thistle
	{
		get
		{
			return new GStruct88(4292394968U);
		}
	}

	// Token: 0x170001D8 RID: 472
	// (get) Token: 0x06001CB6 RID: 7350 RVA: 0x000183D7 File Offset: 0x000165D7
	public static GStruct88 Tomato
	{
		get
		{
			return new GStruct88(4294927175U);
		}
	}

	// Token: 0x170001D9 RID: 473
	// (get) Token: 0x06001CB7 RID: 7351 RVA: 0x000183E3 File Offset: 0x000165E3
	public static GStruct88 Turquoise
	{
		get
		{
			return new GStruct88(4282441936U);
		}
	}

	// Token: 0x170001DA RID: 474
	// (get) Token: 0x06001CB8 RID: 7352 RVA: 0x000183EF File Offset: 0x000165EF
	public static GStruct88 Violet
	{
		get
		{
			return new GStruct88(4293821166U);
		}
	}

	// Token: 0x170001DB RID: 475
	// (get) Token: 0x06001CB9 RID: 7353 RVA: 0x000183FB File Offset: 0x000165FB
	public static GStruct88 Wheat
	{
		get
		{
			return new GStruct88(4294303411U);
		}
	}

	// Token: 0x170001DC RID: 476
	// (get) Token: 0x06001CBA RID: 7354 RVA: 0x00018407 File Offset: 0x00016607
	public static GStruct88 White
	{
		get
		{
			return new GStruct88(uint.MaxValue);
		}
	}

	// Token: 0x170001DD RID: 477
	// (get) Token: 0x06001CBB RID: 7355 RVA: 0x0001840F File Offset: 0x0001660F
	public static GStruct88 WhiteSmoke
	{
		get
		{
			return new GStruct88(4294309365U);
		}
	}

	// Token: 0x170001DE RID: 478
	// (get) Token: 0x06001CBC RID: 7356 RVA: 0x0001841B File Offset: 0x0001661B
	public static GStruct88 Yellow
	{
		get
		{
			return new GStruct88(4294967040U);
		}
	}

	// Token: 0x170001DF RID: 479
	// (get) Token: 0x06001CBD RID: 7357 RVA: 0x00018427 File Offset: 0x00016627
	public static GStruct88 YellowGreen
	{
		get
		{
			return new GStruct88(4288335154U);
		}
	}

	// Token: 0x06001CBE RID: 7358 RVA: 0x00018433 File Offset: 0x00016633
	private GStruct88(uint uint_0)
	{
		this.R = (byte)(uint_0 >> 16);
		this.G = (byte)(uint_0 >> 8);
		this.B = (byte)uint_0;
		this.A = (byte)(uint_0 >> 24);
	}

	// Token: 0x06001CBF RID: 7359 RVA: 0x0001845D File Offset: 0x0001665D
	public GStruct88(byte byte_0, byte byte_1, byte byte_2)
	{
		this.R = byte_0;
		this.G = byte_1;
		this.B = byte_2;
		this.A = byte.MaxValue;
	}

	// Token: 0x06001CC0 RID: 7360 RVA: 0x0001847F File Offset: 0x0001667F
	public GStruct88(byte byte_0, byte byte_1, byte byte_2, byte byte_3)
	{
		this.R = byte_0;
		this.G = byte_1;
		this.B = byte_2;
		this.A = byte_3;
	}

	// Token: 0x06001CC1 RID: 7361 RVA: 0x000996F0 File Offset: 0x000978F0
	public GStruct88(GStruct85 gstruct85_0)
	{
		this.R = (byte)(gstruct85_0.X * 255f);
		this.G = (byte)(gstruct85_0.Y * 255f);
		this.B = (byte)(gstruct85_0.Z * 255f);
		this.A = byte.MaxValue;
	}

	// Token: 0x06001CC2 RID: 7362 RVA: 0x00099744 File Offset: 0x00097944
	public GStruct88(GStruct86 gstruct86_0)
	{
		this.R = (byte)(gstruct86_0.X * 255f);
		this.G = (byte)(gstruct86_0.Y * 255f);
		this.B = (byte)(gstruct86_0.Z * 255f);
		this.A = (byte)(gstruct86_0.W * 255f);
	}

	// Token: 0x06001CC3 RID: 7363 RVA: 0x000997A0 File Offset: 0x000979A0
	public override string ToString()
	{
		return string.Format(CultureInfo.CurrentCulture, "{{R:{0} G:{1} B:{2} A:{3}}}", new object[]
		{
			this.R,
			this.G,
			this.B,
			this.A
		});
	}

	// Token: 0x06001CC4 RID: 7364 RVA: 0x0001849E File Offset: 0x0001669E
	public override bool Equals(object obj)
	{
		return obj is GStruct88 && this.Equals((GStruct88)obj);
	}

	// Token: 0x06001CC5 RID: 7365 RVA: 0x000184B6 File Offset: 0x000166B6
	public bool Equals(GStruct88 other)
	{
		return this.R == other.R && this.G == other.G && this.B == other.B && this.A == other.A;
	}

	// Token: 0x06001CC6 RID: 7366 RVA: 0x000184F2 File Offset: 0x000166F2
	public static bool operator ==(GStruct88 gstruct88_0, GStruct88 gstruct88_1)
	{
		return gstruct88_0.Equals(gstruct88_1);
	}

	// Token: 0x06001CC7 RID: 7367 RVA: 0x000184FC File Offset: 0x000166FC
	public static bool operator !=(GStruct88 gstruct88_0, GStruct88 gstruct88_1)
	{
		return !gstruct88_0.Equals(gstruct88_1);
	}

	// Token: 0x04000DB8 RID: 3512
	public byte R;

	// Token: 0x04000DB9 RID: 3513
	public byte G;

	// Token: 0x04000DBA RID: 3514
	public byte B;

	// Token: 0x04000DBB RID: 3515
	public byte A;
}
