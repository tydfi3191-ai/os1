using System;
using System.Collections.Generic;
using System.Threading;

// Token: 0x020007FD RID: 2045
[Attribute2]
public abstract class GClass1056 : GClass1055, IDisposable, IComparable<GClass1056>, IComparable<int>
{
	// Token: 0x170002A8 RID: 680
	// (get) Token: 0x06003B29 RID: 15145 RVA: 0x0018919C File Offset: 0x0018739C
	internal double DifficultyStartTime
	{
		get
		{
			double? num = this.nullable_0;
			if (num == null)
			{
				return (double)this.int_0;
			}
			return num.GetValueOrDefault();
		}
	}

	// Token: 0x06003B2A RID: 15146 RVA: 0x001891C8 File Offset: 0x001873C8
	protected GClass1056(GClass1095 gclass1095_1)
	{
		this.gclass1095_0 = gclass1095_1;
	}

	// Token: 0x06003B2B RID: 15147 RVA: 0x0002AB6E File Offset: 0x00028D6E
	public GStruct84 method_0()
	{
		return this.GetEndPosition() - (this.gstruct84_0 - this.gstruct84_1);
	}

	// Token: 0x06003B2C RID: 15148 RVA: 0x0002AB8C File Offset: 0x00028D8C
	internal GStruct84 method_1()
	{
		return this.GetCurrentPosition() - (this.gstruct84_0 - this.gstruct84_1);
	}

	// Token: 0x06003B2D RID: 15149 RVA: 0x00189218 File Offset: 0x00187418
	~GClass1056()
	{
		this.Dispose(false);
	}

	// Token: 0x06003B2E RID: 15150 RVA: 0x0002ABAA File Offset: 0x00028DAA
	internal bool method_2()
	{
		return this.bool_2;
	}

	// Token: 0x06003B2F RID: 15151 RVA: 0x0002ABB2 File Offset: 0x00028DB2
	internal void method_3(bool bool_8)
	{
		if (this.bool_2 != bool_8)
		{
			this.bool_2 = bool_8;
			if (this.bool_2)
			{
				this.OnSelected();
				return;
			}
			this.OnDeselected();
		}
	}

	// Token: 0x06003B30 RID: 15152 RVA: 0x00006E54 File Offset: 0x00005054
	internal virtual void SetComboColour(GStruct88 gstruct88_1)
	{
	}

	// Token: 0x06003B31 RID: 15153 RVA: 0x00189248 File Offset: 0x00187448
	internal virtual void ApplyComboColourFade()
	{
		if (GClass1187.genum113_1 == GEnum113.Edit)
		{
			return;
		}
		GStruct88 gstruct = new GStruct88((byte)Math.Max(0f, (float)this.gstruct88_0.R * 0.75f), (byte)Math.Max(0f, (float)this.gstruct88_0.G * 0.75f), (byte)Math.Max(0f, (float)this.gstruct88_0.B * 0.75f), byte.MaxValue);
		GStruct88 gstruct2 = new GStruct88(195, 195, 195, byte.MaxValue);
		GStruct88 white = GStruct88.White;
		foreach (GClass1360 gclass in this.list_0)
		{
			gclass.list_0.RemoveAll((GClass1413 gclass1413_0) => gclass1413_0.genum201_0 == GEnum201.Colour && gclass1413_0.byte_0 == 147);
			GClass1413 gclass2 = new GClass1413((gclass.int_0 == 0) ? gstruct2 : gstruct, (gclass.int_0 == 0) ? white : this.gstruct88_0, this.int_0 - 400, this.int_0 - 300);
			if (gclass2 != null)
			{
				gclass2.byte_0 = 147;
			}
			gclass.list_0.Add(gclass2);
		}
	}

	// Token: 0x06003B32 RID: 15154
	internal abstract GEnum162 GetOrCalculateJudgement();

	// Token: 0x06003B33 RID: 15155 RVA: 0x0002ABD9 File Offset: 0x00028DD9
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003B34 RID: 15156 RVA: 0x00006E54 File Offset: 0x00005054
	protected virtual void Dispose(bool bool_8)
	{
	}

	// Token: 0x06003B35 RID: 15157
	internal abstract GClass1056 Clone();

	// Token: 0x06003B36 RID: 15158
	internal abstract void OnSelected();

	// Token: 0x06003B37 RID: 15159
	internal abstract void OnDeselected();

	// Token: 0x06003B38 RID: 15160
	internal abstract void SetStartTime(int int_15);

	// Token: 0x06003B39 RID: 15161 RVA: 0x0002ABE8 File Offset: 0x00028DE8
	internal virtual void SetPosition(GStruct84 gstruct84_2, bool bool_8)
	{
		this.gstruct84_0 = gstruct84_2;
		if (!bool_8)
		{
			this.gstruct84_1 = gstruct84_2;
			this.int_3 = 0;
		}
	}

	// Token: 0x06003B3A RID: 15162 RVA: 0x0002AC02 File Offset: 0x00028E02
	internal void method_4()
	{
		this.SetPosition(this.gstruct84_1, true);
		this.int_3 = 0;
	}

	// Token: 0x06003B3B RID: 15163 RVA: 0x00006E54 File Offset: 0x00005054
	internal virtual void Update()
	{
	}

	// Token: 0x06003B3C RID: 15164 RVA: 0x0002AC18 File Offset: 0x00028E18
	internal virtual void ResetJudgementState()
	{
		this.list_1.ForEach(new Action<GClass1360>(GClass1056.GClass1054.Instance.method_0));
		this.bool_1 = false;
	}

	// Token: 0x06003B3D RID: 15165 RVA: 0x0002AC3C File Offset: 0x00028E3C
	internal virtual void ApplyJudgementAnimation(bool bool_8)
	{
		this.list_1.ForEach(new Action<GClass1360>(GClass1056.GClass1054.Instance.method_1));
	}

	// Token: 0x06003B3E RID: 15166 RVA: 0x00006E54 File Offset: 0x00005054
	internal virtual void PrepareRendering()
	{
	}

	// Token: 0x06003B3F RID: 15167
	internal abstract bool IsActive();

	// Token: 0x06003B40 RID: 15168 RVA: 0x00026CDD File Offset: 0x00024EDD
	internal virtual GStruct84 GetCurrentPosition()
	{
		return this.gstruct84_0;
	}

	// Token: 0x06003B41 RID: 15169 RVA: 0x00006E54 File Offset: 0x00005054
	internal virtual void SetCurrentPosition(GStruct84 gstruct84_2)
	{
	}

	// Token: 0x06003B42 RID: 15170 RVA: 0x001893B4 File Offset: 0x001875B4
	internal void method_5(string string_2)
	{
		if (this.gclass1095_0.gclass1405_0 != null && !string.IsNullOrEmpty(string_2) && !GClass1519.bool_1)
		{
			this.string_1 = string_2;
			bool bool_ = false;
			if (base.HasObjectType(GEnum165.Slider) && string_2.IndexOf("slider") > 0 && string_2.IndexOf("tick") == -1)
			{
				bool_ = true;
			}
			this.int_11 = GClass1519.smethod_48(string_2, bool_, false, false);
			return;
		}
		this.int_11 = -1;
	}

	// Token: 0x06003B43 RID: 15171 RVA: 0x00189424 File Offset: 0x00187624
	internal void method_6(GClass1539 gclass1539_0, GEnum223 genum223_1, GEnum225 genum225_2, GEnum225 genum225_3)
	{
		GEnum225 genum = (genum225_2 == GEnum225.None) ? gclass1539_0.genum225_0 : genum225_2;
		GEnum224 genum224_ = (this.genum224_0 == GEnum224.Default) ? gclass1539_0.genum224_0 : this.genum224_0;
		int num = (this.int_12 != 0) ? this.int_12 : gclass1539_0.int_0;
		GStruct146 gstruct146_ = GStruct146.smethod_0(genum223_1, genum, genum224_, num, (genum == GEnum225.None) ? genum : genum225_3);
		GClass1095.smethod_9(gstruct146_);
		if (this.int_11 != -1)
		{
			GClass1519.smethod_28(this.int_11, GClass1519.smethod_43(num), this.GetSamplePan(), true, 1f, true);
			return;
		}
		GClass1519.smethod_29(gstruct146_, this.GetSamplePan(), true);
	}

	// Token: 0x06003B44 RID: 15172 RVA: 0x001894BC File Offset: 0x001876BC
	internal virtual void PlayHitSound()
	{
		GClass1539 gclass = this.gclass1095_0.gclass1051_0.method_89((double)(this.int_0 + 5));
		if (gclass != null)
		{
			this.method_6(gclass, this.genum223_0, this.genum225_0, this.genum225_1);
		}
	}

	// Token: 0x06003B45 RID: 15173 RVA: 0x00189500 File Offset: 0x00187700
	internal virtual List<GClass1360> CreateLightingSprites()
	{
		List<GClass1360> list = this.list_2;
		if (list != null)
		{
			list.ForEach(new Action<GClass1360>(GClass1056.GClass1054.Instance.method_3));
		}
		List<GClass1360> list2;
		if (this.list_0.Count <= 0)
		{
			list2 = new List<GClass1360>();
		}
		else
		{
			(list2 = new List<GClass1360>()).Add(this.list_0[0].Clone());
		}
		return this.list_2 = list2;
	}

	// Token: 0x06003B46 RID: 15174 RVA: 0x0002AC59 File Offset: 0x00028E59
	protected virtual float GetSamplePan()
	{
		return (this.gstruct84_0.X / 512f - 0.5f) * 0.8f;
	}

	// Token: 0x06003B47 RID: 15175 RVA: 0x0002AC78 File Offset: 0x00028E78
	internal virtual int _0003_2002_200A_2007_2007_2004_200A_2006_200A_2005_2005_2007_2009_2008_2002_2001_2005_2003_2001_200B()
	{
		return this.int_1;
	}

	// Token: 0x06003B48 RID: 15176 RVA: 0x0002AC80 File Offset: 0x00028E80
	internal virtual int _0005_200B_2002_2000_2005_200A_2005_2008_2004_2007_2005_2007_2006_2008_2007_2004_2001_2002_2007_2007_2007_2004_2002_2003_2009_2009_2001()
	{
		if (this._0003_2002_200A_2007_2007_2004_200A_2006_200A_2005_2005_2007_2009_2008_2002_2001_2005_2003_2001_200B() != -2147483648)
		{
			return this._0003_2002_200A_2007_2007_2004_200A_2006_200A_2005_2005_2007_2009_2008_2002_2001_2005_2003_2001_200B();
		}
		return this._000F_2007_2000_2004_200A_2000_2007_200B_2005_2005_2003_200A_200B_2008_2002_200B_2007_2009_2009_2000();
	}

	// Token: 0x06003B49 RID: 15177 RVA: 0x0002AC9C File Offset: 0x00028E9C
	internal virtual int _000F_2007_2000_2004_200A_2000_2007_200B_2005_2005_2003_200A_200B_2008_2002_200B_2007_2009_2009_2000()
	{
		return this.int_0;
	}

	// Token: 0x06003B4A RID: 15178 RVA: 0x0002ACA4 File Offset: 0x00028EA4
	internal virtual void SetHitSound(GEnum223 genum223_1, bool bool_8, bool bool_9)
	{
		if (!bool_9 || this.method_2())
		{
			if (genum223_1 == GEnum223.Whistle)
			{
				base.SetWhistle(bool_8);
				return;
			}
			if (genum223_1 == GEnum223.Finish)
			{
				base.SetFinish(bool_8);
				return;
			}
			if (genum223_1 != GEnum223.Clap)
			{
				return;
			}
			base.SetClap(bool_8);
		}
	}

	// Token: 0x06003B4B RID: 15179 RVA: 0x00189568 File Offset: 0x00187768
	public int CompareTo(GClass1056 other)
	{
		if (this is GClass1082 || other is GClass1082)
		{
			return this.int_1.CompareTo(other.int_1);
		}
		if (this.int_0 == other.int_0)
		{
			return other.IsNewCombo().CompareTo(this.IsNewCombo());
		}
		return this.int_0.CompareTo(other.int_0);
	}

	// Token: 0x06003B4C RID: 15180
	internal abstract GEnum162 JudgeAtPosition(GStruct84 gstruct84_2);

	// Token: 0x06003B4D RID: 15181 RVA: 0x00006E54 File Offset: 0x00005054
	internal virtual void StopHitSounds()
	{
	}

	// Token: 0x06003B4E RID: 15182
	internal abstract void SetEndTime(int int_15);

	// Token: 0x06003B4F RID: 15183 RVA: 0x0002ACD5 File Offset: 0x00028ED5
	public int CompareTo(int other)
	{
		return this.int_1.CompareTo(other);
	}

	// Token: 0x06003B50 RID: 15184 RVA: 0x001895CC File Offset: 0x001877CC
	internal virtual bool HitTest(GStruct84 gstruct84_2, bool bool_8, float float_0)
	{
		return ((!bool_8 && this.IsActive()) || (this.int_0 - this.gclass1095_0.int_0 <= GClass1519.int_4 && this.int_0 + this.gclass1095_0.int_1 >= GClass1519.int_4 && !this.bool_1)) && (GStruct84.DistanceSquared(gstruct84_2, this.gstruct84_0) <= float_0 * float_0 || (!bool_8 && GStruct84.DistanceSquared(gstruct84_2, this.GetCurrentPosition()) <= float_0 * float_0));
	}

	// Token: 0x06003B51 RID: 15185 RVA: 0x0018964C File Offset: 0x0018784C
	internal virtual void Shake()
	{
		foreach (GClass1360 gclass in this.list_1)
		{
			gclass.list_0.RemoveAll(new Predicate<GClass1413>(this.method_7));
			GStruct84 currentPosition = this.GetCurrentPosition();
			gclass.list_0.Add(new GClass1413(currentPosition, currentPosition + new GStruct84(8f, 0f), GClass1519.int_4, GClass1519.int_4 + 20, (GEnum264)0)
			{
				byte_0 = 123
			});
			gclass.list_0.Add(new GClass1413(currentPosition + new GStruct84(8f, 0f), currentPosition - new GStruct84(8f, 0f), GClass1519.int_4 + 20, GClass1519.int_4 + 40, (GEnum264)0)
			{
				byte_0 = 123
			});
			gclass.list_0.Add(new GClass1413(currentPosition - new GStruct84(8f, 0f), currentPosition + new GStruct84(8f, 0f), GClass1519.int_4 + 40, GClass1519.int_4 + 60, (GEnum264)0)
			{
				byte_0 = 123
			});
			gclass.list_0.Add(new GClass1413(currentPosition + new GStruct84(8f, 0f), currentPosition - new GStruct84(8f, 0f), GClass1519.int_4 + 60, GClass1519.int_4 + 80, (GEnum264)0)
			{
				byte_0 = 123
			});
			gclass.list_0.Add(new GClass1413(currentPosition + new GStruct84(8f, 0f), currentPosition - new GStruct84(8f, 0f), GClass1519.int_4 + 80, GClass1519.int_4 + 100, (GEnum264)0)
			{
				byte_0 = 123
			});
			gclass.list_0.Add(new GClass1413(currentPosition + new GStruct84(8f, 0f), currentPosition, GClass1519.int_4 + 100, GClass1519.int_4 + 120, (GEnum264)0)
			{
				byte_0 = 123
			});
		}
	}

	// Token: 0x06003B52 RID: 15186 RVA: 0x0002ACE3 File Offset: 0x00028EE3
	protected virtual int GetPreemptTime()
	{
		return this.gclass1095_0.int_0;
	}

	// Token: 0x06003B53 RID: 15187 RVA: 0x0002ACF0 File Offset: 0x00028EF0
	private bool method_7(GClass1413 gclass1413_0)
	{
		return gclass1413_0.genum201_0 == GEnum201.Movement && this.int_13 == 123;
	}

	// Token: 0x04002BC4 RID: 11204
	internal bool bool_1;

	// Token: 0x04002BC5 RID: 11205
	private bool bool_2;

	// Token: 0x04002BC6 RID: 11206
	internal double double_1;

	// Token: 0x04002BC7 RID: 11207
	internal GEnum162 genum162_0;

	// Token: 0x04002BC8 RID: 11208
	internal bool bool_3;

	// Token: 0x04002BC9 RID: 11209
	internal int int_4;

	// Token: 0x04002BCA RID: 11210
	internal int int_5;

	// Token: 0x04002BCB RID: 11211
	public GStruct84 gstruct84_1;

	// Token: 0x04002BCC RID: 11212
	internal int int_6;

	// Token: 0x04002BCD RID: 11213
	internal bool bool_4;

	// Token: 0x04002BCE RID: 11214
	internal string string_0;

	// Token: 0x04002BCF RID: 11215
	internal int int_7;

	// Token: 0x04002BD0 RID: 11216
	internal int int_8;

	// Token: 0x04002BD1 RID: 11217
	internal double double_2;

	// Token: 0x04002BD2 RID: 11218
	internal double? nullable_0;

	// Token: 0x04002BD3 RID: 11219
	private static int int_9;

	// Token: 0x04002BD4 RID: 11220
	internal readonly int int_10 = Interlocked.Increment(ref GClass1056.int_9);

	// Token: 0x04002BD5 RID: 11221
	internal GClass1095 gclass1095_0;

	// Token: 0x04002BD6 RID: 11222
	protected internal List<GClass1360> list_0 = new List<GClass1360>();

	// Token: 0x04002BD7 RID: 11223
	internal List<GClass1360> list_1 = new List<GClass1360>();

	// Token: 0x04002BD8 RID: 11224
	internal bool bool_5;

	// Token: 0x04002BD9 RID: 11225
	internal int int_11 = -1;

	// Token: 0x04002BDA RID: 11226
	internal string string_1;

	// Token: 0x04002BDB RID: 11227
	internal int int_12;

	// Token: 0x04002BDC RID: 11228
	internal GEnum225 genum225_0;

	// Token: 0x04002BDD RID: 11229
	internal GEnum225 genum225_1;

	// Token: 0x04002BDE RID: 11230
	internal GEnum224 genum224_0;

	// Token: 0x04002BDF RID: 11231
	internal bool bool_6;

	// Token: 0x04002BE0 RID: 11232
	public bool bool_7 = true;

	// Token: 0x04002BE1 RID: 11233
	public int int_13;

	// Token: 0x04002BE2 RID: 11234
	public int int_14;

	// Token: 0x04002BE3 RID: 11235
	protected List<GClass1360> list_2;

	// Token: 0x020007FE RID: 2046
	[Attribute2]
	[Serializable]
	public sealed class GClass1054
	{
		// Token: 0x06003B54 RID: 15188 RVA: 0x0002AD07 File Offset: 0x00028F07
		internal void method_0(GClass1360 gclass1360_0)
		{
			gclass1360_0.list_0.RemoveAll((GClass1413 gclass1413_0) => gclass1413_0.byte_0 == 148);
		}

		// Token: 0x06003B55 RID: 15189 RVA: 0x0002AD34 File Offset: 0x00028F34
		internal void method_1(GClass1360 gclass1360_0)
		{
			gclass1360_0.list_0.RemoveAll(new Predicate<GClass1413>(GClass1056.GClass1054.Instance.method_2));
		}

		// Token: 0x06003B56 RID: 15190 RVA: 0x00019E8A File Offset: 0x0001808A
		internal bool method_2(GClass1413 gclass1413_0)
		{
			return gclass1413_0.byte_0 == 148;
		}

		// Token: 0x06003B57 RID: 15191 RVA: 0x00026DAA File Offset: 0x00024FAA
		internal void method_3(GClass1360 gclass1360_0)
		{
			gclass1360_0.method_12();
		}

		// Token: 0x04002BE4 RID: 11236
		public static readonly GClass1056.GClass1054 Instance = new GClass1056.GClass1054();

		// Token: 0x04002BE5 RID: 11237
		public static Predicate<GClass1413> predicate;

		// Token: 0x04002BE6 RID: 11238
		public static Predicate<GClass1413> predicate2;

		// Token: 0x04002BE7 RID: 11239
		public static Action<GClass1360> action;

		// Token: 0x04002BE8 RID: 11240
		public static Predicate<GClass1413> predicate3;

		// Token: 0x04002BE9 RID: 11241
		public static Action<GClass1360> action2;

		// Token: 0x04002BEA RID: 11242
		public static Action<GClass1360> action3;
	}
}
