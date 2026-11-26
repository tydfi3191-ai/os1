using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;

// Token: 0x020006B9 RID: 1721
[Attribute2]
public class GClass934 : ICloneable, IComparable<GClass934>, GInterface53
{
	// Token: 0x0600333B RID: 13115 RVA: 0x00151C60 File Offset: 0x0014FE60
	internal GClass934()
	{
		this.list_1 = new List<GClass1183>();
		this.dateTime_0 = DateTime.UtcNow;
	}

	// Token: 0x0600333C RID: 13116 RVA: 0x00151CEC File Offset: 0x0014FEEC
	internal GClass934(GClass1051 gclass1051_1, string string_4)
	{
		if (gclass1051_1 != null)
		{
			this.string_0 = gclass1051_1.string_8;
		}
		this.gclass1051_0 = gclass1051_1;
		this.string_1 = (string_4 ?? string.Empty);
		this.dateTime_0 = DateTime.UtcNow;
		this.bool_1 = false;
		this.bool_3 = false;
		this.list_1 = new List<GClass1183>();
	}

	// Token: 0x0600333D RID: 13117 RVA: 0x00151DAC File Offset: 0x0014FFAC
	internal GClass934(string string_4, GClass1051 gclass1051_1)
	{
		this.gclass1279_0 = new GClass1279();
		this.bool_0 = true;
		if (gclass1051_1 != null)
		{
			this.gclass1051_0 = gclass1051_1;
			this.string_0 = gclass1051_1.string_8;
		}
		this.bool_3 = false;
		this.list_1 = new List<GClass1183>();
		string[] array = string_4.Split(new char[]
		{
			'|'
		});
		int num = 0;
		this.bool_1 = true;
		string[] array2 = array;
		int num2 = 0;
		num = 1;
		this.long_0 = Convert.ToInt64(array2[num2]);
		string[] array3 = array;
		int num3 = 1;
		num = 2;
		this.string_1 = array3[num3];
		this.gclass1279_0.method_1(this.string_1);
		string[] array4 = array;
		int num4 = 2;
		num = 3;
		this.SetRawScore(Convert.ToInt32(array4[num4]));
		string[] array5 = array;
		int num5 = 3;
		num = 4;
		this.int_0 = (int)Convert.ToUInt16(array5[num5]);
		string[] array6 = array;
		int num6 = 4;
		num = 5;
		this.ushort_2 = Convert.ToUInt16(array6[num6]);
		string[] array7 = array;
		int num7 = 5;
		num = 6;
		this.ushort_0 = Convert.ToUInt16(array7[num7]);
		string[] array8 = array;
		int num8 = 6;
		num = 7;
		this.ushort_1 = Convert.ToUInt16(array8[num8]);
		string[] array9 = array;
		int num9 = 7;
		num = 8;
		this.ushort_5 = Convert.ToUInt16(array9[num9]);
		string[] array10 = array;
		int num10 = 8;
		num = 9;
		this.ushort_4 = Convert.ToUInt16(array10[num10]);
		string[] array11 = array;
		int num11 = 9;
		num = 10;
		this.ushort_3 = Convert.ToUInt16(array11[num11]);
		string[] array12 = array;
		int num12 = 10;
		num = 11;
		this.bool_3 = (array12[num12] == "1");
		string[] array13 = array;
		int num13 = 11;
		num = 12;
		this.gclass615_0 = (GEnum148)Convert.ToInt32(array13[num13]);
		GClass1279 gclass = this.gclass1279_0;
		string[] array14 = array;
		int num14 = 12;
		num = 13;
		gclass.int_1 = Convert.ToInt32(array14[num14]);
		if (array[13].Length > 0)
		{
			this.int_3 = Convert.ToInt32(array[num]);
		}
		num++;
		try
		{
			this.dateTime_0 = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc).AddSeconds((double)int.Parse(array[num++]));
			if (this.dateTime_0 < new DateTime(1990, 5, 31))
			{
				this.dateTime_0 = DateTime.UtcNow;
			}
		}
		catch
		{
			this.dateTime_0 = DateTime.UtcNow;
		}
		this.method_11(array[num++] == "1");
	}

	// Token: 0x0600333E RID: 13118 RVA: 0x00152010 File Offset: 0x00150210
	internal GClass934(GStruct116 gstruct116_0, string string_4)
	{
		this.bool_1 = gstruct116_0.bool_0;
		this.string_1 = string_4;
		this.ushort_1 = gstruct116_0.ushort_1;
		this.ushort_0 = gstruct116_0.ushort_0;
		this.ushort_2 = gstruct116_0.ushort_2;
		this.ushort_3 = gstruct116_0.ushort_3;
		this.ushort_4 = gstruct116_0.ushort_4;
		this.ushort_5 = gstruct116_0.ushort_5;
		this.SetRawScore(gstruct116_0.int_2);
		this.int_0 = (int)gstruct116_0.ushort_7;
		this.bool_3 = gstruct116_0.bool_1;
		this.double_1 = (double)gstruct116_0.int_0;
		this.ushort_6 = gstruct116_0.ushort_6;
		this.gclass615_0 = GClass942.genum148_0;
		this.dateTime_0 = DateTime.UtcNow;
	}

	// Token: 0x0600333F RID: 13119 RVA: 0x00152138 File Offset: 0x00150338
	internal string method_0()
	{
		string text = GClass942.smethod_14(this.gclass615_0, false, false);
		if (this.gclass1123_0 != null)
		{
			text = text + " " + this.gclass1123_0.method_0();
		}
		if (this.gclass1118_0 != null)
		{
			text = (string.IsNullOrEmpty(text) ? "DA" : (text + ",DA"));
		}
		if (this.bool_6)
		{
			text = (string.IsNullOrEmpty(text) ? "NL" : (text + ",NL"));
		}
		if (this.bool_8)
		{
			text = (string.IsNullOrEmpty(text) ? "PR" : (text + ",PR"));
		}
		if (this.gclass1116_0 != null)
		{
			foreach (string text2 in this.gclass1116_0.method_0())
			{
				text = (string.IsNullOrEmpty(text) ? text2 : (text + "," + text2));
			}
		}
		return text;
	}

	// Token: 0x06003340 RID: 13120 RVA: 0x00152240 File Offset: 0x00150440
	internal string method_1()
	{
		string text = this.method_2();
		if (this.bool_7)
		{
			int num = text.IndexOf("Hidden", StringComparison.Ordinal);
			if (num >= 0)
			{
				text = text.Insert(num + "Hidden".Length, " (approach circles only)");
			}
		}
		return text;
	}

	// Token: 0x06003341 RID: 13121 RVA: 0x00152288 File Offset: 0x00150488
	private string method_2()
	{
		string str = (this.gclass1123_0 != null) ? (" (" + this.gclass1123_0.method_0() + ")") : string.Empty;
		if (this.gclass1118_0 == null && !this.bool_6 && !this.bool_8 && this.gclass1116_0 == null)
		{
			return GClass942.smethod_13(this.gclass615_0, true) + str;
		}
		string text = GClass942.smethod_13(this.gclass615_0, false) + str;
		if (this.gclass1118_0 != null)
		{
			string text2 = this.gclass1118_0.IsEmpty ? "DifficultyAdjust" : ("DifficultyAdjust (" + this.gclass1118_0.method_0() + ")");
			text = (string.IsNullOrEmpty(text) ? text2 : (text + "," + text2));
		}
		if (this.bool_6)
		{
			text = (string.IsNullOrEmpty(text) ? "NoNotelock" : (text + ",NoNotelock"));
		}
		if (this.bool_8)
		{
			text = (string.IsNullOrEmpty(text) ? "Practice" : (text + ",Practice"));
		}
		if (this.gclass1116_0 != null)
		{
			foreach (string text3 in this.gclass1116_0.method_1())
			{
				text = (string.IsNullOrEmpty(text) ? text3 : (text + "," + text3));
			}
		}
		return text;
	}

	// Token: 0x06003342 RID: 13122 RVA: 0x00009E06 File Offset: 0x00008006
	internal virtual bool CanSkipUnchangedReplayFrames()
	{
		return true;
	}

	// Token: 0x06003343 RID: 13123 RVA: 0x000263D0 File Offset: 0x000245D0
	internal virtual float CalculateAccuracy()
	{
		if (this.GetJudgementCount() <= 0)
		{
			return 1f;
		}
		return (float)(this.ushort_2 * 50 + this.ushort_0 * 100 + this.ushort_1 * 300) / (float)(this.GetJudgementCount() * 300);
	}

	// Token: 0x06003344 RID: 13124 RVA: 0x00152408 File Offset: 0x00150608
	internal string method_3()
	{
		string s = string.Concat(new string[]
		{
			this.int_0.ToString(),
			"osu",
			this.string_1,
			this.string_0,
			this.GetScore().ToString(),
			this.CalculateGrade().ToString(),
			this.dateTime_0.ToString()
		});
		byte[] array = GClass1547.utf8Encoding_0.GetBytes(s);
		MD5 md5_ = GClass1547.md5_0;
		string result;
		lock (md5_)
		{
			try
			{
				array = GClass1547.md5_0.ComputeHash(array);
				goto IL_B3;
			}
			catch (Exception)
			{
				result = "fail";
			}
		}
		return result;
		IL_B3:
		char[] array2 = new char[array.Length * 2];
		for (int i = 0; i < array.Length; i++)
		{
			array[i].ToString("x2", GClass1547.numberFormatInfo_0).CopyTo(0, array2, i * 2, 2);
		}
		return new string(array2);
	}

	// Token: 0x06003345 RID: 13125 RVA: 0x00026410 File Offset: 0x00024610
	internal virtual int GetJudgementCount()
	{
		return (int)(this.ushort_2 + this.ushort_0 + this.ushort_1 + this.ushort_5);
	}

	// Token: 0x06003346 RID: 13126 RVA: 0x0002642D File Offset: 0x0002462D
	internal virtual int GetSuccessfulJudgementCount()
	{
		return (int)(this.ushort_2 + this.ushort_0 + this.ushort_1);
	}

	// Token: 0x06003347 RID: 13127 RVA: 0x00152530 File Offset: 0x00150730
	internal string method_4()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (this.list_1 != null)
		{
			GClass1183 gclass = new GClass1183(0, 0f, 0f, GEnum186.None);
			foreach (GClass1183 gclass2 in this.list_1)
			{
				stringBuilder.AppendFormat("{0}|{1}|{2}|{3},", new object[]
				{
					gclass2.int_0 - gclass.int_0,
					gclass2.float_0.ToString(GClass1187.numberFormatInfo_0),
					gclass2.float_1.ToString(GClass1187.numberFormatInfo_0),
					(int)gclass2.genum186_0
				});
				gclass = gclass2;
			}
		}
		stringBuilder.AppendFormat("{0}|{1}|{2}|{3},", new object[]
		{
			-12345,
			0,
			0,
			this.int_8
		});
		return stringBuilder.ToString();
	}

	// Token: 0x06003348 RID: 13128 RVA: 0x00152644 File Offset: 0x00150844
	internal virtual GEnum146 CalculateGrade()
	{
		float num = (float)this.ushort_1 / (float)this.GetJudgementCount();
		float num2 = (float)this.ushort_2 / (float)this.GetJudgementCount();
		if (!this.bool_1)
		{
			return GEnum146.F;
		}
		if (num == 1f)
		{
			if ((this.gclass615_0 & GEnum148.Hidden) <= GEnum148.None && (this.gclass615_0 & GEnum148.Flashlight) <= GEnum148.None)
			{
				return GEnum146.X;
			}
			return GEnum146.XH;
		}
		else if ((double)num > 0.9 && (double)num2 <= 0.01 && this.ushort_5 == 0)
		{
			if ((this.gclass615_0 & GEnum148.Hidden) <= GEnum148.None && (this.gclass615_0 & GEnum148.Flashlight) <= GEnum148.None)
			{
				return GEnum146.S;
			}
			return GEnum146.SH;
		}
		else
		{
			if (((double)num > 0.8 && this.ushort_5 == 0) || (double)num > 0.9)
			{
				return GEnum146.A;
			}
			if (((double)num > 0.7 && this.ushort_5 == 0) || (double)num > 0.8)
			{
				return GEnum146.B;
			}
			if ((double)num > 0.6)
			{
				return GEnum146.C;
			}
			return GEnum146.D;
		}
	}

	// Token: 0x06003349 RID: 13129 RVA: 0x00026443 File Offset: 0x00024643
	internal string method_5()
	{
		return this.method_6().Replace(".osr", ".osg");
	}

	// Token: 0x0600334A RID: 13130 RVA: 0x00152750 File Offset: 0x00150950
	internal string method_6()
	{
		long num;
		try
		{
			num = this.dateTime_0.ToFileTimeUtc();
		}
		catch
		{
			num = DateTime.Now.ToFileTimeUtc();
		}
		return Path.Combine(GClass928.smethod_1(), string.Format("{0}-{1}.osr", this.string_0, num));
	}

	// Token: 0x0600334B RID: 13131 RVA: 0x0002645A File Offset: 0x0002465A
	internal bool method_7()
	{
		return File.Exists(this.method_6());
	}

	// Token: 0x0600334C RID: 13132 RVA: 0x00026467 File Offset: 0x00024667
	internal virtual int GetScore()
	{
		GClass1040 gclass = this.gclass1040_0;
		if (gclass == null)
		{
			return this.int_6;
		}
		return gclass.GetScore();
	}

	// Token: 0x0600334D RID: 13133 RVA: 0x0002647F File Offset: 0x0002467F
	internal virtual void SetRawScore(int int_9)
	{
		this.int_6 = int_9;
	}

	// Token: 0x0600334E RID: 13134 RVA: 0x00026488 File Offset: 0x00024688
	internal GEnum98 method_8()
	{
		return this.genum98_0;
	}

	// Token: 0x0600334F RID: 13135 RVA: 0x00026490 File Offset: 0x00024690
	private void method_9(GEnum98 genum98_1)
	{
		this.genum98_0 = genum98_1;
	}

	// Token: 0x06003350 RID: 13136 RVA: 0x00026499 File Offset: 0x00024699
	internal bool method_10()
	{
		return this.bool_10;
	}

	// Token: 0x06003351 RID: 13137 RVA: 0x000264A1 File Offset: 0x000246A1
	private void method_11(bool bool_11)
	{
		this.bool_10 = bool_11;
	}

	// Token: 0x06003352 RID: 13138 RVA: 0x001527AC File Offset: 0x001509AC
	private string method_12()
	{
		return string.Format("{0}:{1}:{2}:{3}:{4}:{5}", new object[]
		{
			this.gclass1051_0.nullable_0,
			this.gclass1051_0.bool_23,
			this.gclass1051_0.bool_24,
			this.gclass1051_0.bool_25,
			this.gclass1051_0.object_0,
			this.bool_5
		});
	}

	// Token: 0x06003353 RID: 13139 RVA: 0x00152834 File Offset: 0x00150A34
	private string method_13()
	{
		string s = string.Format("chickenmcnuggets{0}o15{1}{2}smustard{3}{4}uu{5}{6}{7}{8}{9}{10}{11}Q{12}{13}{15}{14:yyMMddHHmmss}{16}{17}", new object[]
		{
			(int)(this.ushort_0 + this.ushort_1),
			this.ushort_2,
			this.ushort_3,
			this.ushort_4,
			this.ushort_5,
			this.string_0,
			this.int_0,
			this.bool_3,
			this.string_1,
			this.GetScore(),
			this.CalculateGrade(),
			(int)this.gclass615_0,
			this.bool_1,
			(int)this.genum149_0,
			this.dateTime_0.ToUniversalTime(),
			GClass526.int_1,
			GClass1187.string_0,
			this.gclass1051_0.string_9
		});
		byte[] array = GClass1547.utf8Encoding_0.GetBytes(s);
		MD5 md5_ = GClass1547.md5_0;
		string text;
		lock (md5_)
		{
			try
			{
				array = GClass1547.md5_0.ComputeHash(array);
				goto IL_15E;
			}
			catch (Exception)
			{
				text = "fail";
			}
		}
		string text2 = text;
		goto IL_1A6;
		IL_15E:
		char[] array2 = new char[array.Length * 2];
		for (int i = 0; i < array.Length; i++)
		{
			array[i].ToString("x2", GClass1547.numberFormatInfo_0).CopyTo(0, array2, i * 2, 2);
		}
		text2 = new string(array2);
		IL_1A6:
		if (text2.Length != 32)
		{
			throw new Exception("checksum failure");
		}
		return text2;
	}

	// Token: 0x06003354 RID: 13140 RVA: 0x000264AA File Offset: 0x000246AA
	public void ReadFrom(GClass1288 gclass1288_0)
	{
		this.method_14(gclass1288_0, false);
	}

	// Token: 0x06003355 RID: 13141 RVA: 0x00152A1C File Offset: 0x00150C1C
	public void method_14(GClass1288 gclass1288_0, bool bool_11)
	{
		if (gclass1288_0.BaseStream.Position == 1L)
		{
			this.method_15(gclass1288_0);
		}
		this.byte_0 = gclass1288_0.method_0();
		if (!bool_11 && this.int_7 < 20140721)
		{
			if (this.int_7 >= GClass526.int_0)
			{
				this.long_0 = (long)gclass1288_0.ReadInt32();
			}
		}
		else
		{
			this.long_0 = gclass1288_0.ReadInt64();
		}
		this.ReadExtraReplayData(gclass1288_0);
		if (this.int_7 >= 30000001 && gclass1288_0.BaseStream.Position < gclass1288_0.BaseStream.Length)
		{
			GClass927.smethod_1(gclass1288_0.method_0(), this);
		}
	}

	// Token: 0x06003356 RID: 13142 RVA: 0x00152AC4 File Offset: 0x00150CC4
	public void method_15(GClass1288 gclass1288_0)
	{
		this.bool_1 = true;
		this.int_7 = gclass1288_0.ReadInt32();
		this.string_0 = gclass1288_0.ReadString();
		this.string_1 = gclass1288_0.ReadString();
		gclass1288_0.ReadString();
		this.ushort_1 = gclass1288_0.ReadUInt16();
		this.ushort_0 = gclass1288_0.ReadUInt16();
		this.ushort_2 = gclass1288_0.ReadUInt16();
		this.ushort_3 = gclass1288_0.ReadUInt16();
		this.ushort_4 = gclass1288_0.ReadUInt16();
		this.ushort_5 = gclass1288_0.ReadUInt16();
		this.SetRawScore(gclass1288_0.ReadInt32());
		this.int_0 = (int)gclass1288_0.ReadUInt16();
		this.bool_3 = gclass1288_0.ReadBoolean();
		this.gclass615_0 = (GEnum148)gclass1288_0.ReadInt32();
		this.string_2 = gclass1288_0.ReadString();
		this.dateTime_0 = gclass1288_0.method_2();
	}

	// Token: 0x06003357 RID: 13143 RVA: 0x000264B4 File Offset: 0x000246B4
	public void WriteTo(GClass1289 gclass1289_0)
	{
		this.method_16(gclass1289_0, true);
	}

	// Token: 0x06003358 RID: 13144 RVA: 0x00152B98 File Offset: 0x00150D98
	internal void method_16(GClass1289 gclass1289_0, bool bool_11)
	{
		if (this.int_7 == 0 || this.int_7 >= 30000000)
		{
			this.int_7 = GClass526.int_1;
		}
		bool flag = this.gclass1118_0 != null || this.gclass1123_0 != null || this.bool_6 || this.gclass1116_0 != null || this.bool_8 || this.float_0 != 0f || this.bool_7;
		gclass1289_0.Write((byte)this.genum149_0);
		gclass1289_0.Write(flag ? 30000001 : this.int_7);
		gclass1289_0.Write(this.string_0);
		gclass1289_0.Write(this.string_1);
		gclass1289_0.Write(this.method_3());
		gclass1289_0.Write(this.ushort_1);
		gclass1289_0.Write(this.ushort_0);
		gclass1289_0.Write(this.ushort_2);
		gclass1289_0.Write(this.ushort_3);
		gclass1289_0.Write(this.ushort_4);
		gclass1289_0.Write(this.ushort_5);
		gclass1289_0.Write(this.GetScore());
		gclass1289_0.Write((ushort)this.int_0);
		gclass1289_0.Write(this.bool_3);
		gclass1289_0.Write((int)this.gclass615_0);
		gclass1289_0.Write(bool_11 ? this.method_18() : null);
		gclass1289_0.method_0(this.dateTime_0);
		gclass1289_0.method_5(bool_11 ? this.byte_0 : null);
		gclass1289_0.Write(this.long_0);
		this.WriteExtraReplayData(gclass1289_0);
		if (flag)
		{
			gclass1289_0.method_5(GClass927.smethod_0(this));
		}
	}

	// Token: 0x06003359 RID: 13145 RVA: 0x00152D1C File Offset: 0x00150F1C
	public int CompareTo(GClass934 other)
	{
		int num = other.GetScore().CompareTo(this.GetScore());
		if (num != 0)
		{
			return num;
		}
		return this.dateTime_0.CompareTo(other.dateTime_0);
	}

	// Token: 0x0600335A RID: 13146 RVA: 0x000264BE File Offset: 0x000246BE
	public object Clone()
	{
		return base.MemberwiseClone();
	}

	// Token: 0x0600335B RID: 13147 RVA: 0x000264C6 File Offset: 0x000246C6
	internal void method_17()
	{
		this.bool_4 = false;
	}

	// Token: 0x0600335C RID: 13148 RVA: 0x00152D54 File Offset: 0x00150F54
	internal string method_18()
	{
		if (!string.IsNullOrEmpty(this.string_2))
		{
			return this.string_2;
		}
		StringBuilder stringBuilder = new StringBuilder();
		float num = 0f;
		if (this.list_0 == null)
		{
			return null;
		}
		for (int i = 0; i < this.list_0.Count; i++)
		{
			GStruct84 gstruct = this.list_0[i];
			if (gstruct.X - num > 2000f || i == this.list_0.Count - 1 || i == 0)
			{
				num = gstruct.X;
				stringBuilder.AppendFormat("{0}|{1},", Math.Round((double)gstruct.X, 2).ToString(GClass1187.numberFormatInfo_0), Math.Round((double)gstruct.Y, 2).ToString(GClass1187.numberFormatInfo_0));
			}
		}
		this.list_0.Clear();
		this.list_0 = null;
		this.string_2 = stringBuilder.ToString();
		return this.string_2;
	}

	// Token: 0x0600335D RID: 13149 RVA: 0x000264CF File Offset: 0x000246CF
	internal void method_19()
	{
		if (this.method_8() > (GEnum98)0)
		{
			return;
		}
		if (this.gclass1040_0 != null)
		{
			this.gclass615_0 |= GEnum148.ScoreV2;
		}
		Class80.smethod_0(this);
	}

	// Token: 0x0600335E RID: 13150 RVA: 0x00152E40 File Offset: 0x00151040
	internal void method_20()
	{
		if (GClass516.FullyOffline)
		{
			return;
		}
		if (GClass1187.smethod_6())
		{
			GClass1298 gclass = new GClass1298(string.Format(GClass526.string_2 + "/web/osu-getreplay.php?c={0}&m={1}&u={2}&h={3}", new object[]
			{
				this.long_0,
				(int)this.genum149_0,
				GClass1486.gclass1494_23,
				GClass1486.gclass1276_0.method_0(GEnum180.Hashed)
			}), Array.Empty<object>());
			gclass.method_8(new GClass1298.GDelegate105(this.method_29));
			gclass.Start();
			return;
		}
		string text = (this.genum149_0 == GEnum149.Taiko) ? "taiko" : ((this.genum149_0 == GEnum149.CatchTheBeat) ? "fruits" : ((this.genum149_0 == GEnum149.OsuMania) ? "mania" : "osu"));
		string text2 = null;
		foreach (GInterface52 ginterface in GClass1290.smethod_0())
		{
			text2 = ((this.long_0 > 0L) ? ginterface.GetReplayUrl(text, this.long_0) : null);
			if (text2 != null)
			{
				break;
			}
		}
		if (text2 == null)
		{
			GClass1187.gclass621_0.Schedule(delegate()
			{
				GDelegate85 gdelegate = this.gdelegate85_0;
				if (gdelegate == null)
				{
					return;
				}
				gdelegate(this);
			}, false);
			return;
		}
		GClass1298 gclass2 = new GClass1298(text2, Array.Empty<object>());
		gclass2.method_8(new GClass1298.GDelegate105(this.method_28));
		gclass2.Start();
	}

	// Token: 0x0600335F RID: 13151 RVA: 0x00152FA4 File Offset: 0x001511A4
	internal void method_21()
	{
		if (this.byte_0 != null && this.byte_0.Length != 0)
		{
			if (this.list_1 == null)
			{
				this.list_1 = new List<GClass1183>();
			}
			else
			{
				this.list_1.Clear();
			}
			try
			{
				this.method_22(new ASCIIEncoding().GetString(GClass286.Decompress(this.byte_0)));
			}
			catch (Exception)
			{
				this.list_1.Clear();
			}
			return;
		}
	}

	// Token: 0x06003360 RID: 13152 RVA: 0x00153020 File Offset: 0x00151220
	internal void method_22(string string_4)
	{
		if (string_4.Length <= 0)
		{
			return;
		}
		string[] array = string_4.Split(new char[]
		{
			','
		});
		GClass1183 gclass = (this.list_1.Count <= 0) ? new GClass1183(0, 0f, 0f, GEnum186.None) : this.list_1[this.list_1.Count - 1];
		foreach (string text in array)
		{
			if (text.Length != 0)
			{
				string[] array3 = text.Split(new char[]
				{
					'|'
				});
				if (array3.Length >= 4)
				{
					if (array3[0] == "-12345")
					{
						this.int_8 = int.Parse(array3[3]);
					}
					else
					{
						GEnum186 genum186_ = (GEnum186)Enum.Parse(typeof(GEnum186), array3[3]);
						GClass1183 gclass2 = new GClass1183(int.Parse(array3[0]) + gclass.int_0, float.Parse(array3[1], GClass1187.numberFormatInfo_0), float.Parse(array3[2], GClass1187.numberFormatInfo_0), genum186_);
						this.list_1.Add(gclass2);
						gclass = gclass2;
					}
				}
			}
		}
	}

	// Token: 0x06003361 RID: 13153 RVA: 0x00153144 File Offset: 0x00151344
	internal void method_23(string string_4)
	{
		this.list_0 = new List<GStruct84>();
		if (string_4.Length <= 0)
		{
			return;
		}
		foreach (string text in string_4.Split(new char[]
		{
			','
		}))
		{
			if (text.Length != 0)
			{
				string[] array2 = text.Split(new char[]
				{
					'|'
				});
				this.list_0.Add(new GStruct84((float)decimal.Parse(array2[0], GClass1187.numberFormatInfo_0), (float)decimal.Parse(array2[1], GClass1187.numberFormatInfo_0)));
			}
		}
	}

	// Token: 0x06003362 RID: 13154 RVA: 0x00026505 File Offset: 0x00024705
	internal void method_24()
	{
		this.method_18();
		if (this.list_0 != null)
		{
			this.list_0.Clear();
			this.list_0 = null;
		}
	}

	// Token: 0x06003363 RID: 13155 RVA: 0x001531DC File Offset: 0x001513DC
	internal virtual void ResetJudgements(bool bool_11)
	{
		if (this.gclass1040_0 != null)
		{
			this.gclass1040_0.Reset(bool_11);
		}
		else
		{
			this.SetRawScore(0);
			this.double_0 = 0.0;
		}
		this.ushort_6 = 0;
		this.int_0 = 0;
		this.ushort_5 = 0;
		this.ushort_2 = 0;
		this.ushort_0 = 0;
		this.ushort_1 = 0;
		this.ushort_3 = 0;
		this.ushort_5 = 0;
		this.ushort_4 = 0;
	}

	// Token: 0x06003364 RID: 13156 RVA: 0x00026528 File Offset: 0x00024728
	internal void method_25()
	{
		this.list_1 = null;
		this.byte_0 = null;
		this.string_2 = null;
	}

	// Token: 0x06003365 RID: 13157 RVA: 0x00153254 File Offset: 0x00151454
	internal void method_26()
	{
		if (this.method_7())
		{
			try
			{
				using (Stream stream = File.Open(this.method_6(), FileMode.Open, FileAccess.Read, FileShare.Read))
				{
					GClass1288 gclass = new GClass1288(stream);
					GClass934 gclass2 = GClass941.Create((GEnum149)gclass.ReadByte(), null, null, false);
					gclass2.method_15(gclass);
					if ((gclass2.gclass615_0 & GEnum148.Target) > GEnum148.None)
					{
						gclass2 = new GClass936(gclass2);
					}
					gclass2.method_14(gclass, false);
					this.byte_0 = gclass2.byte_0;
					this.string_2 = gclass2.string_2;
				}
			}
			catch (Exception exception_)
			{
				GClass1479.smethod_3(exception_, "reading a replay file", GEnum206.Runtime);
			}
		}
	}

	// Token: 0x06003366 RID: 13158 RVA: 0x0002653F File Offset: 0x0002473F
	internal void method_27()
	{
		if (GClass515.SharesStableInstall)
		{
			return;
		}
		File.Delete(this.method_6());
		File.Delete(this.method_5());
	}

	// Token: 0x06003367 RID: 13159 RVA: 0x00006E54 File Offset: 0x00005054
	protected virtual void ReadExtraReplayData(GClass1288 gclass1288_0)
	{
	}

	// Token: 0x06003368 RID: 13160 RVA: 0x00006E54 File Offset: 0x00005054
	protected virtual void WriteExtraReplayData(GClass1289 gclass1289_0)
	{
	}

	// Token: 0x06003369 RID: 13161 RVA: 0x0015330C File Offset: 0x0015150C
	private void method_28(GClass1298 gclass1298_0, Exception exception_0)
	{
		byte[] frames = null;
		string mismatch = null;
		if (exception_0 == null)
		{
			try
			{
				using (MemoryStream memoryStream = new MemoryStream(gclass1298_0.method_12()))
				{
					GClass1288 gclass = new GClass1288(memoryStream);
					GClass934 gclass2 = GClass941.Create((GEnum149)gclass.ReadByte(), null, null, false);
					gclass2.method_15(gclass);
					gclass2.ReadFrom(gclass);
					if (string.Equals(gclass2.string_0, this.string_0, StringComparison.OrdinalIgnoreCase) && gclass2.ushort_1 == this.ushort_1 && gclass2.ushort_0 == this.ushort_0 && gclass2.ushort_2 == this.ushort_2 && gclass2.ushort_5 == this.ushort_5)
					{
						if (gclass2.int_0 == this.int_0)
						{
							frames = gclass2.byte_0;
							goto IL_128;
						}
					}
					mismatch = string.Concat(new string[]
					{
						"the mirror sent ",
						gclass2.string_1,
						"'s replay on beatmap ",
						gclass2.string_0,
						" for ",
						this.string_1,
						"'s score ",
						this.long_0.ToString(),
						" on ",
						this.string_0
					});
					IL_128:;
				}
			}
			catch (Exception)
			{
			}
		}
		GClass1187.gclass621_0.Schedule(delegate()
		{
			if (frames != null)
			{
				this.byte_0 = frames;
				this.method_21();
			}
			else if (mismatch != null)
			{
				GClass1479.smethod_4("Replay: " + mismatch + "; not used.", GEnum206.Runtime, (GEnum245)2);
				GClass1233.smethod_4("This play's replay is not available: the beatmap mirror has another play's replay under its id.", GStruct88.Orange, 5000, null);
			}
			GDelegate85 gdelegate = this.gdelegate85_0;
			if (gdelegate == null)
			{
				return;
			}
			gdelegate(this);
		}, false);
	}

	// Token: 0x0600336A RID: 13162 RVA: 0x0002655F File Offset: 0x0002475F
	private void method_29(GClass1298 gclass1298_0, Exception exception_0)
	{
		this.byte_0 = gclass1298_0.method_12();
		this.method_21();
		if (this.gdelegate85_0 != null)
		{
			this.gdelegate85_0(this);
		}
	}

	// Token: 0x0600336B RID: 13163
	[DllImport("kernel32.dll")]
	private static extern bool Wow64EnableWow64FsRedirection(bool bool_11);

	// Token: 0x0600336C RID: 13164 RVA: 0x001534A0 File Offset: 0x001516A0
	private bool method_30()
	{
		bool result;
		try
		{
			GClass934.Wow64EnableWow64FsRedirection(false);
			string fileName = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "System32\\cmd.exe");
			ProcessStartInfo startInfo = new ProcessStartInfo
			{
				FileName = fileName,
				Arguments = "/c bcdedit.exe -set TESTSIGNING OFF",
				UseShellExecute = true,
				Verb = "runas"
			};
			Process process = new Process();
			process.StartInfo = startInfo;
			GClass516.smethod_15(process);
			process.WaitForExit();
			result = (process.ExitCode == 0);
		}
		catch
		{
			result = false;
		}
		finally
		{
			try
			{
				GClass934.Wow64EnableWow64FsRedirection(true);
			}
			catch
			{
			}
		}
		return result;
	}

	// Token: 0x0600336D RID: 13165 RVA: 0x00026587 File Offset: 0x00024787
	private void method_31()
	{
		GClass1233.smethod_4("Score submission is disabled. You might have test signing mode enabled. Click on this message to disable test signing mode.", GStruct88.DarkRed, 60000, new GDelegate130(this.method_36));
	}

	// Token: 0x0600336E RID: 13166 RVA: 0x00153550 File Offset: 0x00151750
	internal void method_32(GDelegate85 gdelegate85_2)
	{
		GDelegate85 gdelegate = this.gdelegate85_0;
		GDelegate85 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate85 value = (GDelegate85)Delegate.Combine(gdelegate2, gdelegate85_2);
			gdelegate = Interlocked.CompareExchange<GDelegate85>(ref this.gdelegate85_0, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x0600336F RID: 13167 RVA: 0x00153588 File Offset: 0x00151788
	internal void method_33(GDelegate85 gdelegate85_2)
	{
		GDelegate85 gdelegate = this.gdelegate85_0;
		GDelegate85 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate85 value = (GDelegate85)Delegate.Remove(gdelegate2, gdelegate85_2);
			gdelegate = Interlocked.CompareExchange<GDelegate85>(ref this.gdelegate85_0, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06003370 RID: 13168 RVA: 0x001535C0 File Offset: 0x001517C0
	internal void method_34(GDelegate85 gdelegate85_2)
	{
		GDelegate85 gdelegate = this.gdelegate85_1;
		GDelegate85 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate85 value = (GDelegate85)Delegate.Combine(gdelegate2, gdelegate85_2);
			gdelegate = Interlocked.CompareExchange<GDelegate85>(ref this.gdelegate85_1, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06003371 RID: 13169 RVA: 0x001535F8 File Offset: 0x001517F8
	internal void method_35(GDelegate85 gdelegate85_2)
	{
		GDelegate85 gdelegate = this.gdelegate85_1;
		GDelegate85 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate85 value = (GDelegate85)Delegate.Remove(gdelegate2, gdelegate85_2);
			gdelegate = Interlocked.CompareExchange<GDelegate85>(ref this.gdelegate85_1, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06003372 RID: 13170 RVA: 0x00153630 File Offset: 0x00151830
	private void method_36()
	{
		GClass539 gclass = new GClass539("Proceed with disabling test mode?\nNote that you will need to restart your PC to apply changes.", false);
		gclass.method_6("Yes", GStruct88.LimeGreen, new EventHandler(this.method_37), true, false, true);
		gclass.method_6("Cancel", GStruct88.OrangeRed, delegate(object sender, EventArgs e)
		{
		}, true, false, true);
		GClass1187.smethod_10(gclass);
	}

	// Token: 0x06003373 RID: 13171 RVA: 0x000265A9 File Offset: 0x000247A9
	private void method_37(object sender, EventArgs e)
	{
		if (this.method_30())
		{
			GClass1233.smethod_1("Test signing mode has been turned off. Please restart your computer to play online.", 7500, (GEnum197)0);
			return;
		}
		GClass1233.smethod_1("Could not turn test signing off. Try disabling it manually.", 5000, (GEnum197)0);
	}

	// Token: 0x04002604 RID: 9732
	internal ushort ushort_0;

	// Token: 0x04002605 RID: 9733
	internal ushort ushort_1;

	// Token: 0x04002606 RID: 9734
	internal ushort ushort_2;

	// Token: 0x04002607 RID: 9735
	internal ushort ushort_3;

	// Token: 0x04002608 RID: 9736
	internal ushort ushort_4;

	// Token: 0x04002609 RID: 9737
	internal ushort ushort_5;

	// Token: 0x0400260A RID: 9738
	internal DateTime dateTime_0;

	// Token: 0x0400260B RID: 9739
	internal GClass615<GEnum148> gclass615_0 = GEnum148.None;

	// Token: 0x0400260C RID: 9740
	internal GEnum149 genum149_0;

	// Token: 0x0400260D RID: 9741
	internal string string_0 = string.Empty;

	// Token: 0x0400260E RID: 9742
	internal List<GStruct84> list_0 = new List<GStruct84>();

	// Token: 0x0400260F RID: 9743
	internal bool bool_0;

	// Token: 0x04002610 RID: 9744
	internal int int_0;

	// Token: 0x04002611 RID: 9745
	internal int int_1;

	// Token: 0x04002612 RID: 9746
	internal int int_2;

	// Token: 0x04002613 RID: 9747
	internal long long_0;

	// Token: 0x04002614 RID: 9748
	internal int int_3;

	// Token: 0x04002615 RID: 9749
	internal bool bool_1;

	// Token: 0x04002616 RID: 9750
	internal bool bool_2;

	// Token: 0x04002617 RID: 9751
	internal int int_4;

	// Token: 0x04002618 RID: 9752
	internal int int_5;

	// Token: 0x04002619 RID: 9753
	internal bool bool_3;

	// Token: 0x0400261A RID: 9754
	internal string string_1;

	// Token: 0x0400261B RID: 9755
	internal string string_2;

	// Token: 0x0400261C RID: 9756
	internal byte[] byte_0;

	// Token: 0x0400261D RID: 9757
	internal List<GClass1183> list_1;

	// Token: 0x0400261E RID: 9758
	internal List<int> list_2 = new List<int>();

	// Token: 0x0400261F RID: 9759
	internal List<int> list_3 = new List<int>();

	// Token: 0x04002620 RID: 9760
	internal List<bool> list_4 = new List<bool>();

	// Token: 0x04002621 RID: 9761
	internal List<GStruct116> list_5 = new List<GStruct116>();

	// Token: 0x04002622 RID: 9762
	private int int_6;

	// Token: 0x04002623 RID: 9763
	internal double double_0;

	// Token: 0x04002624 RID: 9764
	internal GClass1279 gclass1279_0;

	// Token: 0x04002625 RID: 9765
	internal int int_7 = GClass526.int_1;

	// Token: 0x04002626 RID: 9766
	internal double double_1;

	// Token: 0x04002627 RID: 9767
	internal ushort ushort_6;

	// Token: 0x04002628 RID: 9768
	internal string string_3;

	// Token: 0x04002629 RID: 9769
	internal int int_8;

	// Token: 0x0400262A RID: 9770
	internal GClass1040 gclass1040_0;

	// Token: 0x0400262B RID: 9771
	internal GClass1051 gclass1051_0;

	// Token: 0x0400262C RID: 9772
	internal bool bool_4 = true;

	// Token: 0x0400262D RID: 9773
	internal bool bool_5;

	// Token: 0x0400262E RID: 9774
	internal GClass1118 gclass1118_0;

	// Token: 0x0400262F RID: 9775
	internal GClass1123 gclass1123_0;

	// Token: 0x04002630 RID: 9776
	internal bool bool_6;

	// Token: 0x04002631 RID: 9777
	internal bool bool_7;

	// Token: 0x04002632 RID: 9778
	internal bool bool_8;

	// Token: 0x04002633 RID: 9779
	internal int? nullable_0;

	// Token: 0x04002634 RID: 9780
	internal int? nullable_1;

	// Token: 0x04002635 RID: 9781
	internal float float_0;

	// Token: 0x04002636 RID: 9782
	internal bool bool_9;

	// Token: 0x04002637 RID: 9783
	internal GClass1116 gclass1116_0;

	// Token: 0x04002638 RID: 9784
	private GEnum98 genum98_0;

	// Token: 0x04002639 RID: 9785
	private bool bool_10;

	// Token: 0x0400263A RID: 9786
	private GDelegate85 gdelegate85_0;

	// Token: 0x0400263B RID: 9787
	private GDelegate85 gdelegate85_1;

	// Token: 0x0400263C RID: 9788
	internal static GClass934.GStruct115 gstruct115_0;

	// Token: 0x0400263D RID: 9789
	internal static GClass934.GStruct115 gstruct115_1;

	// Token: 0x0400263E RID: 9790
	internal static GClass934.GStruct115 gstruct115_2;

	// Token: 0x0400263F RID: 9791
	internal static GClass934.GStruct115 gstruct115_3;

	// Token: 0x04002640 RID: 9792
	internal static GClass934.GStruct115 gstruct115_4;

	// Token: 0x04002641 RID: 9793
	internal static GClass934.GStruct115 gstruct115_5;

	// Token: 0x04002642 RID: 9794
	internal static GClass934.GStruct115 gstruct115_6;

	// Token: 0x04002643 RID: 9795
	internal static GClass934.GStruct115 gstruct115_7;

	// Token: 0x04002644 RID: 9796
	internal static GClass934.GStruct115 gstruct115_8;

	// Token: 0x04002645 RID: 9797
	internal static GClass934.GStruct115 gstruct115_9;

	// Token: 0x04002646 RID: 9798
	internal static GClass934.GStruct115 gstruct115_10;

	// Token: 0x020006BA RID: 1722
	[Attribute2]
	public sealed class GClass939
	{
		// Token: 0x06003375 RID: 13173 RVA: 0x000265E7 File Offset: 0x000247E7
		internal void method_0()
		{
			GClass1187.gclass1279_0.gclass1367_0.SetText(this.string_0);
		}

		// Token: 0x06003376 RID: 13174 RVA: 0x000265FE File Offset: 0x000247FE
		internal void method_1()
		{
			if (GClass1187.gclass1279_0.gclass1367_0.GetText() == this.string_0)
			{
				GClass1187.gclass1279_0.gclass1367_0.SetText("Submission complete!");
			}
		}

		// Token: 0x04002647 RID: 9799
		public string string_0;
	}

	// Token: 0x020006BB RID: 1723
	[Attribute2]
	[Serializable]
	public sealed class GClass940
	{
		// Token: 0x06003378 RID: 13176 RVA: 0x00026630 File Offset: 0x00024830
		internal void method_0(HttpWebRequest httpWebRequest_0)
		{
			if (httpWebRequest_0.Headers.Get("Token") == null)
			{
				throw new GClass934.GException19();
			}
		}

		// Token: 0x04002648 RID: 9800
		public static readonly GClass934.GClass940 Instance = new GClass934.GClass940();

		// Token: 0x04002649 RID: 9801
		public static EventHandler eventHandler;

		// Token: 0x0400264A RID: 9802
		public static Action<HttpWebRequest> action;
	}

	// Token: 0x020006BC RID: 1724
	[Attribute2]
	public sealed class GException19 : Exception
	{
	}

	// Token: 0x020006BD RID: 1725
	[Attribute2]
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 256)]
	public struct GStruct115
	{
	}
}
