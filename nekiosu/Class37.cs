using System;
using System.Collections.Generic;
using System.Globalization;

// Token: 0x0200051C RID: 1308
[Attribute2]
internal sealed class Class37 : IDisposable
{
	// Token: 0x1700025C RID: 604
	// (get) Token: 0x06002830 RID: 10288 RVA: 0x0001F109 File Offset: 0x0001D309
	internal static bool IsOpen
	{
		get
		{
			return Class37.class37_0 != null && !Class37.class37_0.bool_2 && GClass1187.genum113_1 == GEnum113.Play;
		}
	}

	// Token: 0x1700025D RID: 605
	// (get) Token: 0x06002831 RID: 10289 RVA: 0x0001F128 File Offset: 0x0001D328
	internal static bool IsPending
	{
		get
		{
			return Class37.bool_0 || Class37.IsOpen;
		}
	}

	// Token: 0x06002832 RID: 10290 RVA: 0x0001F138 File Offset: 0x0001D338
	internal static void smethod_0(bool bool_20)
	{
		Class37.bool_0 = true;
		Class37.bool_1 = bool_20;
		GClass651.bool_1 = true;
	}

	// Token: 0x06002833 RID: 10291 RVA: 0x0001F14C File Offset: 0x0001D34C
	internal static bool smethod_1()
	{
		bool result = Class37.bool_0;
		Class37.bool_0 = false;
		return result;
	}

	// Token: 0x06002834 RID: 10292 RVA: 0x0001F159 File Offset: 0x0001D359
	internal static void smethod_2()
	{
		GClass651.bool_1 = false;
	}

	// Token: 0x06002835 RID: 10293 RVA: 0x000EB878 File Offset: 0x000E9A78
	internal Class37(GClass567 gclass567_1, Action action_1)
	{
		this.gclass567_0 = gclass567_1;
		this.action_0 = action_1;
		Class37.class37_0 = this;
		this.method_6();
		Class49.bool_0 = false;
		this.gclass1405_0 = new GClass1405(true);
		this.gclass1405_0.bool_1 = false;
		GClass1328.smethod_39((GEnum249)1, new GDelegate134(this.method_72), GEnum192.Dialog, (GEnum193)0);
		GClass1328.smethod_39((GEnum249)0, new GDelegate134(this.method_73), GEnum192.Dialog, (GEnum193)0);
	}

	// Token: 0x06002836 RID: 10294 RVA: 0x000EB9F0 File Offset: 0x000E9BF0
	internal void method_0()
	{
		if (this.bool_2)
		{
			return;
		}
		if (this.dictionary_0 == null)
		{
			this.dictionary_0 = Class37.smethod_3();
		}
		this.method_2();
		this.list_1.RemoveAll((Class49 class49_0) => !class49_0.bool_1 || !Class45.list_0.Contains(class49_0));
		this.method_62();
		this.method_84();
		this.method_81();
		this.method_75();
		this.method_13();
		this.method_27();
		this.method_87();
		this.method_89();
		this.method_63();
	}

	// Token: 0x06002837 RID: 10295 RVA: 0x0001F161 File Offset: 0x0001D361
	internal void method_1()
	{
		if (!this.bool_2)
		{
			this.gclass1405_0.method_21();
		}
	}

	// Token: 0x06002838 RID: 10296 RVA: 0x000EBA80 File Offset: 0x000E9C80
	private void method_2()
	{
		if (this.gclass567_0.CanControlReplay && this.gclass567_0.ReplayEndTime > 0 && GClass1519.int_4 > this.gclass567_0.ReplayEndTime - 1500)
		{
			this.gclass567_0.method_114(0);
		}
	}

	// Token: 0x1700025E RID: 606
	// (get) Token: 0x06002839 RID: 10297 RVA: 0x0001F177 File Offset: 0x0001D377
	private static float WindowWidth
	{
		get
		{
			return Class49.WindowWidth;
		}
	}

	// Token: 0x1700025F RID: 607
	// (get) Token: 0x0600283A RID: 10298 RVA: 0x0001F17E File Offset: 0x0001D37E
	private Class34 Components
	{
		get
		{
			return Class34.Current;
		}
	}

	// Token: 0x0600283B RID: 10299 RVA: 0x000EBACC File Offset: 0x000E9CCC
	internal bool method_3(GEnum104 genum104_0)
	{
		if (this.bool_2)
		{
			return false;
		}
		if (this.method_93())
		{
			if (genum104_0 == GEnum104.Escape || genum104_0 == GEnum104.Enter)
			{
				this.method_94();
			}
			return true;
		}
		bool flag = GClass1595.bool_0;
		bool flag2 = GClass1595.bool_2;
		if (genum104_0 <= GEnum104.Down)
		{
			if (genum104_0 <= GEnum104.Enter)
			{
				if (genum104_0 != GEnum104.Back)
				{
					if (genum104_0 == GEnum104.Tab)
					{
						this.bool_4 = !this.bool_4;
						return true;
					}
					if (genum104_0 != GEnum104.Enter)
					{
						return true;
					}
					if (this.class43_0 != null)
					{
						Action action = this.class43_0.action_0;
						if (action != null)
						{
							action();
						}
						this.class43_0 = null;
						return true;
					}
					return true;
				}
			}
			else
			{
				if (genum104_0 == GEnum104.Escape)
				{
					if (this.class43_0 != null)
					{
						this.class43_0 = null;
					}
					else if (this.list_9.Count > 0)
					{
						this.list_9.Clear();
					}
					else if (flag2)
					{
						this.method_8();
					}
					else if (this.list_1.Count > 0)
					{
						this.list_1.Clear();
					}
					else
					{
						this.method_7();
					}
					return true;
				}
				if (genum104_0 == GEnum104.Space)
				{
					return false;
				}
				if (genum104_0 - GEnum104.Left <= 3)
				{
					float num = flag2 ? 10f : 1f;
					this.method_51((genum104_0 == GEnum104.Left) ? new GStruct84(-num, 0f) : ((genum104_0 == GEnum104.Right) ? new GStruct84(num, 0f) : ((genum104_0 == GEnum104.Up) ? new GStruct84(0f, -num) : new GStruct84(0f, num))));
					return true;
				}
				return true;
			}
		}
		else
		{
			if (genum104_0 > GEnum104.Z)
			{
				if (genum104_0 != GEnum104.Add)
				{
					if (genum104_0 != GEnum104.Subtract)
					{
						switch (genum104_0)
						{
						case GEnum104.OemPlus:
							goto IL_2C8;
						case GEnum104.OemComma:
							if (flag)
							{
								this.RotateBy(-90f);
								return true;
							}
							return true;
						case GEnum104.OemMinus:
							break;
						case GEnum104.OemPeriod:
							if (flag)
							{
								this.RotateBy(90f);
								return true;
							}
							return true;
						default:
							return true;
						}
					}
					this.method_50(0.952381f, "keys");
					return true;
				}
				IL_2C8:
				this.method_50(1.05f, "keys");
				return true;
			}
			if (genum104_0 != GEnum104.Delete)
			{
				switch (genum104_0)
				{
				case GEnum104.A:
					if (flag)
					{
						this.method_53();
						return true;
					}
					return true;
				case GEnum104.B:
				case GEnum104.E:
				case GEnum104.F:
				case GEnum104.G:
					return true;
				case GEnum104.C:
					if (flag)
					{
						this.Copy();
						return true;
					}
					return true;
				case GEnum104.D:
					if (flag)
					{
						this.Clone();
						return true;
					}
					return true;
				case GEnum104.H:
					if (flag)
					{
						this.method_49(true, true);
						return true;
					}
					return true;
				case GEnum104.I:
					this.method_54();
					return true;
				case GEnum104.J:
					if (flag)
					{
						this.method_49(false, true);
						return true;
					}
					return true;
				default:
					switch (genum104_0)
					{
					case GEnum104.S:
						if (flag)
						{
							this.Save();
							return true;
						}
						return true;
					case GEnum104.T:
					case GEnum104.U:
					case GEnum104.W:
						return true;
					case GEnum104.V:
						if (flag)
						{
							this.Paste();
							return true;
						}
						return true;
					case GEnum104.X:
						if (flag)
						{
							this.Cut();
							return true;
						}
						return true;
					case GEnum104.Y:
						if (flag)
						{
							this.Redo();
							return true;
						}
						return true;
					case GEnum104.Z:
						if (flag)
						{
							if (flag2)
							{
								this.Redo();
							}
							else
							{
								this.Undo();
							}
							return true;
						}
						return true;
					default:
						return true;
					}
					break;
				}
			}
		}
		this.method_52();
		return true;
	}

	// Token: 0x0600283C RID: 10300 RVA: 0x000EBDB4 File Offset: 0x000E9FB4
	private static Dictionary<string, Class37.Class38> smethod_3()
	{
		Dictionary<string, Class37.Class38> dictionary = new Dictionary<string, Class37.Class38>(StringComparer.OrdinalIgnoreCase);
		foreach (Class49 @class in Class45.list_0)
		{
			dictionary[@class.string_0] = Class37.Class38.smethod_0(@class);
		}
		return dictionary;
	}

	// Token: 0x0600283D RID: 10301 RVA: 0x000EBE20 File Offset: 0x000EA020
	private void method_4(Dictionary<string, Class37.Class38> dictionary_10)
	{
		Class34 components = this.Components;
		foreach (Class49 @class in Class45.list_0.ToArray())
		{
			if (!dictionary_10.ContainsKey(@class.string_0))
			{
				if (@class.IsExtraInstance && components != null && components.method_5(@class))
				{
					components.method_4(@class);
					this.hashSet_0.Add(@class.string_0);
				}
				else
				{
					@class.bool_1 = false;
				}
			}
		}
		foreach (Class37.Class38 class2 in dictionary_10.Values)
		{
			Class49 class3 = Class45.smethod_4(class2.string_0);
			if (class3 == null && components != null)
			{
				class3 = components.method_3(class2.string_0, class2.string_1);
				this.hashSet_0.Remove(class2.string_0);
			}
			if (class3 != null)
			{
				class3.method_11(class2.dictionary_0);
				class2.method_0(class3);
			}
		}
		Class45.smethod_14();
		this.list_1.RemoveAll((Class49 class49_0) => !Class45.list_0.Contains(class49_0) || !class49_0.bool_1);
	}

	// Token: 0x0600283E RID: 10302 RVA: 0x000EBF60 File Offset: 0x000EA160
	private void method_5(string string_6 = null)
	{
		if (string_6 != null && string_6 == this.string_0 && GClass1187.int_2 - this.int_0 < 700)
		{
			this.int_0 = GClass1187.int_2;
			return;
		}
		this.string_0 = string_6;
		this.int_0 = GClass1187.int_2;
		this.list_2.Add(Class37.smethod_3());
		if (this.list_2.Count > 200)
		{
			this.list_2.RemoveAt(0);
		}
		this.list_3.Clear();
	}

	// Token: 0x0600283F RID: 10303 RVA: 0x000EBFE8 File Offset: 0x000EA1E8
	private void Undo()
	{
		if (this.list_2.Count == 0)
		{
			return;
		}
		this.string_0 = null;
		this.list_3.Add(Class37.smethod_3());
		this.method_4(this.list_2[this.list_2.Count - 1]);
		this.list_2.RemoveAt(this.list_2.Count - 1);
	}

	// Token: 0x06002840 RID: 10304 RVA: 0x000EC050 File Offset: 0x000EA250
	private void Redo()
	{
		if (this.list_3.Count == 0)
		{
			return;
		}
		this.string_0 = null;
		this.list_2.Add(Class37.smethod_3());
		this.method_4(this.list_3[this.list_3.Count - 1]);
		this.list_3.RemoveAt(this.list_3.Count - 1);
	}

	// Token: 0x17000260 RID: 608
	// (get) Token: 0x06002841 RID: 10305 RVA: 0x000EC0B8 File Offset: 0x000EA2B8
	private bool HasUnsavedChanges
	{
		get
		{
			if (this.dictionary_0 == null)
			{
				return false;
			}
			Dictionary<string, Class37.Class38> dictionary = Class37.smethod_3();
			if (dictionary.Count != this.dictionary_0.Count)
			{
				return true;
			}
			foreach (KeyValuePair<string, Class37.Class38> keyValuePair in dictionary)
			{
				Class37.Class38 class38_;
				if (!this.dictionary_0.TryGetValue(keyValuePair.Key, out class38_) || !keyValuePair.Value.method_1(class38_))
				{
					return true;
				}
			}
			return false;
		}
	}

	// Token: 0x06002842 RID: 10306 RVA: 0x000EC154 File Offset: 0x000EA354
	private void Copy()
	{
		if (this.list_1.Count == 0)
		{
			return;
		}
		Class37.list_0.Clear();
		foreach (Class49 @class in this.list_1)
		{
			Class37.list_0.Add(Class37.Class38.smethod_0(@class));
		}
		this.method_88((this.list_1.Count == 1) ? ("Copied " + this.list_1[0].string_2) : ("Copied " + this.list_1.Count.ToString() + " elements"));
	}

	// Token: 0x06002843 RID: 10307 RVA: 0x0001F185 File Offset: 0x0001D385
	private void Cut()
	{
		if (this.list_1.Count == 0)
		{
			return;
		}
		this.Copy();
		this.method_52();
	}

	// Token: 0x06002844 RID: 10308 RVA: 0x000EC21C File Offset: 0x000EA41C
	private void Paste()
	{
		Class34 components = this.Components;
		if (Class37.list_0.Count != 0 && components != null)
		{
			this.method_5(null);
			List<Class49> list = new List<Class49>();
			int num = 0;
			foreach (Class37.Class38 @class in Class37.list_0)
			{
				if (components.method_1(@class.string_1) == null)
				{
					num++;
				}
				else
				{
					Class49 class2 = components.method_2(@class.string_1);
					if (class2 != null)
					{
						class2.method_11(@class.dictionary_0);
						@class.method_0(class2);
						class2.bool_1 = true;
						class2.int_0 = Class37.smethod_23() + 1;
						list.Add(class2);
						this.hashSet_0.Remove(class2.string_0);
					}
				}
			}
			Class45.smethod_14();
			if (list.Count > 0)
			{
				this.list_1.Clear();
				this.list_1.AddRange(list);
			}
			if (num > 0)
			{
				this.method_88("osu!'s own elements can only be on screen once");
			}
			return;
		}
	}

	// Token: 0x06002845 RID: 10309 RVA: 0x0001F1A1 File Offset: 0x0001D3A1
	private void Clone()
	{
		if (this.list_1.Count == 0)
		{
			return;
		}
		this.Copy();
		this.Paste();
	}

	// Token: 0x06002846 RID: 10310 RVA: 0x000EC33C File Offset: 0x000EA53C
	private void Save()
	{
		foreach (string text in this.hashSet_0)
		{
			Class47.Remove(text);
		}
		this.hashSet_0.Clear();
		foreach (Class49 @class in Class45.list_0)
		{
			Class47.smethod_1(@class);
		}
		Class47.Save();
		this.dictionary_0 = Class37.smethod_3();
		this.method_6();
		this.method_88("HUD layout saved");
	}

	// Token: 0x06002847 RID: 10311 RVA: 0x0001F1BD File Offset: 0x0001D3BD
	private void method_6()
	{
		this.genum163_0 = GClass1486.gclass1494_13.GetValue();
		this.genum198_0 = GClass1486.gclass1494_0.GetValue();
	}

	// Token: 0x06002848 RID: 10312 RVA: 0x0001F1DF File Offset: 0x0001D3DF
	internal void method_7()
	{
		if (this.HasUnsavedChanges || this.hashSet_0.Count > 0)
		{
			this.Save();
		}
		this.Close();
	}

	// Token: 0x06002849 RID: 10313 RVA: 0x0001F203 File Offset: 0x0001D403
	internal void method_8()
	{
		Class47.smethod_4();
		GClass1486.gclass1494_13.SetValue(this.genum163_0);
		GClass1486.gclass1494_0.SetValue(this.genum198_0);
		this.Close();
	}

	// Token: 0x0600284A RID: 10314 RVA: 0x000EC3F8 File Offset: 0x000EA5F8
	private void method_9()
	{
		this.method_5(null);
		Class34 components = this.Components;
		foreach (Class49 @class in Class45.list_0.ToArray())
		{
			if (@class.IsExtraInstance && components != null && components.method_5(@class))
			{
				components.method_4(@class);
				this.hashSet_0.Add(@class.string_0);
			}
			else
			{
				@class.method_1();
			}
		}
		Class45.smethod_14();
		this.list_1.Clear();
	}

	// Token: 0x0600284B RID: 10315 RVA: 0x0001F230 File Offset: 0x0001D430
	private void Close()
	{
		if (this.bool_2)
		{
			return;
		}
		this.bool_2 = true;
		this.method_94();
		Class49.bool_0 = false;
		GClass651.bool_1 = false;
		this.method_10();
		this.action_0();
	}

	// Token: 0x0600284C RID: 10316 RVA: 0x0001F265 File Offset: 0x0001D465
	private void method_10()
	{
		if (!this.bool_3 && !Class37.bool_1)
		{
			GClass942.genum148_0 &= ~GEnum148.Autoplay;
		}
		this.bool_3 = true;
	}

	// Token: 0x0600284D RID: 10317 RVA: 0x000EC478 File Offset: 0x000EA678
	public void Dispose()
	{
		Class49.bool_0 = false;
		GClass651.bool_1 = false;
		this.method_10();
		this.method_95();
		GClass1328.smethod_40((GEnum249)1, new GDelegate134(this.method_72), GEnum192.Dialog);
		GClass1328.smethod_40((GEnum249)0, new GDelegate134(this.method_73), GEnum192.Dialog);
		this.gclass1405_0.Dispose();
		if (Class37.class37_0 == this)
		{
			Class37.class37_0 = null;
		}
	}

	// Token: 0x0600284E RID: 10318 RVA: 0x000EC4DC File Offset: 0x000EA6DC
	internal static bool smethod_4(string[] string_6)
	{
		Class37 @class = Class37.class37_0;
		if (@class != null && !@class.bool_2 && Class37.IsOpen && string_6 != null)
		{
			bool flag = false;
			foreach (string string_7 in string_6)
			{
				if (Class28.smethod_2(string_7))
				{
					@class.method_11(string_7);
					flag = true;
				}
			}
			if (!flag)
			{
				@class.method_88("Only pictures can be added here");
			}
			return true;
		}
		return false;
	}

	// Token: 0x0600284F RID: 10319 RVA: 0x000EC540 File Offset: 0x000EA740
	private void method_11(string string_6)
	{
		Class34 components = this.Components;
		if (components == null)
		{
			return;
		}
		string str;
		try
		{
			str = Class28.Import(string_6);
		}
		catch (Exception exception_)
		{
			GClass1479.smethod_3(exception_, "importing a HUD image", GEnum206.Runtime);
			this.method_88("The picture could not be copied");
			return;
		}
		this.method_5(null);
		Class49 @class = components.method_2("image");
		if (@class == null)
		{
			return;
		}
		@class.method_9("image", str);
		@class.bool_1 = true;
		this.hashSet_0.Remove(@class.string_0);
		Class37.smethod_20(@class, this.gstruct84_1);
		this.list_1.Clear();
		this.list_1.Add(@class);
		this.method_88("Added " + str);
	}

	// Token: 0x06002850 RID: 10320 RVA: 0x0001F28D File Offset: 0x0001D48D
	private GStruct88 method_12(GStruct88 gstruct88_10)
	{
		if (this.float_6 < 1f)
		{
			return new GStruct88(gstruct88_10.R, gstruct88_10.G, gstruct88_10.B, (byte)((float)gstruct88_10.A * this.float_6));
		}
		return gstruct88_10;
	}

	// Token: 0x06002851 RID: 10321 RVA: 0x000EC5FC File Offset: 0x000EA7FC
	private void method_13()
	{
		this.float_6 = ((this.enum3_0 == Class37.Enum3.Move || this.enum3_0 == Class37.Enum3.Scale || this.enum3_0 == Class37.Enum3.Resize || this.enum3_0 == Class37.Enum3.Rotate || this.enum3_0 == Class37.Enum3.Place) ? 0.25f : 1f);
		this.gstruct182_0 = new GStruct182(0f, 0f, 0f, 0f);
		this.gstruct182_1 = new GStruct182(0f, 0f, 0f, 0f);
		if (!this.bool_4)
		{
			return;
		}
		bool flag = false;
		if (this.list_1.Count > 0)
		{
			GStruct182 gstruct = this.method_29();
			flag = (gstruct.X + gstruct.Width / 2f > Class37.WindowWidth / 2f);
		}
		float num = 16f;
		if (this.list_1.Count <= 0 || !flag)
		{
			this.gstruct182_0 = new GStruct182(0f, num, 160f, 480f - num);
			this.method_15();
		}
		if (this.list_1.Count > 0)
		{
			this.gstruct182_1 = (flag ? new GStruct182(0f, num, 178f, 480f - num) : new GStruct182(Class37.WindowWidth - 178f, 0f, 178f, 480f));
			this.method_18();
		}
	}

	// Token: 0x06002852 RID: 10322 RVA: 0x000EC760 File Offset: 0x000EA960
	private List<Class37.Class39> method_14()
	{
		List<Class37.Class39> list = new List<Class37.Class39>();
		Class34 components = this.Components;
		foreach (Class49 @class in Class45.list_0)
		{
			if (components == null || !components.method_5(@class))
			{
				Class49 captured = @class;
				list.Add(new Class37.Class39
				{
					string_0 = @class.string_0,
					string_1 = @class.string_2,
					string_2 = Class37.smethod_5(@class.string_0),
					string_3 = (@class.bool_1 ? "on screen" : "hidden"),
					bool_0 = this.list_1.Contains(@class),
					bool_1 = !@class.IsDefault,
					func_0 = delegate()
					{
						if (!captured.bool_1)
						{
							this.method_5(null);
							captured.bool_1 = true;
						}
						return captured;
					}
				});
			}
		}
		foreach (Class45.Class46 class2 in Class45.list_1)
		{
			if (Class45.smethod_4(class2.string_0) == null)
			{
				Class45.Class46 captured = class2;
				list.Add(new Class37.Class39
				{
					string_0 = class2.string_0,
					string_1 = class2.string_1,
					string_2 = class2.string_2,
					string_3 = "off in the options",
					func_0 = delegate()
					{
						this.method_5(null);
						Class49 class6 = captured.func_0();
						if (class6 != null)
						{
							class6.bool_1 = true;
						}
						return class6;
					}
				});
			}
		}
		if (components == null)
		{
			return list;
		}
		foreach (Class34.Class35 class3 in components.list_0)
		{
			int num = 0;
			bool flag = false;
			bool flag2 = false;
			Class49 class4 = null;
			foreach (Class49 class5 in Class45.list_0)
			{
				if (string.Equals(class5.string_1, class3.string_0, StringComparison.OrdinalIgnoreCase) && components.method_5(class5) && class5.bool_1)
				{
					num++;
					flag |= this.list_1.Contains(class5);
					flag2 |= !class5.IsDefault;
					class4 = (class4 ?? class5);
				}
			}
			if (!class3.bool_0 || num != 0 || GClass567.smethod_0() == GEnum149.Osu)
			{
				Class34.Class35 captured = class3;
				list.Add(new Class37.Class39
				{
					string_0 = "kind:" + class3.string_0,
					string_1 = class3.string_1 + ((num > 1) ? (" x" + num.ToString()) : string.Empty),
					string_2 = class3.string_2 + ((num > 0) ? " (drag onto the screen, or Ctrl+D, for another)" : string.Empty),
					string_3 = ((num == 0) ? "hidden" : "on screen"),
					bool_0 = flag,
					bool_1 = flag2,
					class49_0 = class4,
					func_0 = delegate()
					{
						this.method_5(null);
						Class49 class6 = Class45.smethod_4(captured.string_0);
						bool flag3 = class6 != null && class6.bool_1;
						Class49 class7 = components.method_2(captured.string_0);
						if (class7 == null)
						{
							return null;
						}
						class7.bool_1 = true;
						this.hashSet_0.Remove(class7.string_0);
						if (flag3)
						{
							class7.int_0 = Class37.smethod_23() + 1;
							Class45.smethod_14();
							Class37.smethod_20(class7, new GStruct84(Class37.WindowWidth / 2f, 240f));
							if (!class7.bool_2)
							{
								Class37.smethod_21(class7);
							}
						}
						return class7;
					}
				});
			}
		}
		return list;
	}

	// Token: 0x06002853 RID: 10323 RVA: 0x000ECB5C File Offset: 0x000EAD5C
	private static string smethod_5(string string_6)
	{
		if (string_6 != null)
		{
			switch (string_6.Length)
			{
			case 4:
			{
				char c = string_6[0];
				if (c != 'k')
				{
					if (c == 'm')
					{
						if (string_6 == "mods")
						{
							return "Icons of the mods in use";
						}
					}
				}
				else if (string_6 == "keys")
				{
					return "Key overlay";
				}
				break;
			}
			case 5:
			{
				char c = string_6[0];
				if (c != 'c')
				{
					if (c != 'f')
					{
						if (c == 's')
						{
							if (string_6 == "score")
							{
								return "Total score";
							}
						}
					}
					else if (string_6 == "frame")
					{
						return "The skin's frame around the playfield";
					}
				}
				else if (string_6 == "combo")
				{
					return "Current combo";
				}
				break;
			}
			case 6:
				if (string_6 == "health")
				{
					return "Health bar";
				}
				break;
			case 8:
			{
				char c = string_6[0];
				if (c != 'a')
				{
					if (c != 'h')
					{
						if (c == 'p')
						{
							if (string_6 == "progress")
							{
								return "Song progress: a pie or a bar";
							}
						}
					}
					else if (string_6 == "hiterror")
					{
						return "Hit timings on a bar, or in colours";
					}
				}
				else if (string_6 == "accuracy")
				{
					return "Accuracy (so far, best or worst)";
				}
				break;
			}
			}
		}
		return string.Empty;
	}

	// Token: 0x06002854 RID: 10324 RVA: 0x000ECC9C File Offset: 0x000EAE9C
	private void method_15()
	{
		GStruct182 gstruct = this.gstruct182_0;
		this.Box("components.back", new GStruct84(gstruct.X, gstruct.Y), Class37.smethod_26(gstruct), this.method_12(Class37.gstruct88_1), 0.88f, GEnum275.TopLeft, 0f, null);
		this.method_66(gstruct, 1);
		GStruct182 gstruct2 = new GStruct182(gstruct.X, gstruct.Y + 2f, gstruct.Width, gstruct.Height - 2f);
		if (this.int_8 != 0 && Class37.smethod_25(gstruct2, this.gstruct84_1))
		{
			this.float_3 -= (float)this.int_8 * 13f * 3f;
			this.int_8 = 0;
		}
		float num = gstruct2.Y + 8f - this.float_3;
		float num2 = num;
		GStruct182 gstruct182_ = new GStruct182(gstruct.X, num - 6f, gstruct.Width, 12f);
		this.Text("components.title", (this.bool_6 ? "+ " : "- ") + "Elements", 10f, new GStruct84(gstruct.X + 6f, num), this.method_12(Class37.gstruct88_7), 0.884f, GEnum275.CentreLeft, new GStruct182?(gstruct2), false, 0f);
		if (this.method_70("components.header", gstruct182_, 1) && Class37.smethod_25(gstruct2, this.gstruct84_1))
		{
			this.bool_6 = !this.bool_6;
		}
		num += 13f;
		if (!this.bool_6)
		{
			foreach (Class37.Class39 class39_ in this.method_14())
			{
				num = this.method_17(class39_, gstruct, gstruct2, num, 0.88f);
			}
			num += 4f;
			string string_ = "Click to select or show, drag onto the screen for another. Right-click the screen for more. Tab hides the panels.";
			GClass1367 gclass = this.Text("components.hint", string_, 8f, new GStruct84(gstruct.X + 6f, num), this.method_12(Class37.gstruct88_8), 0.884f, GEnum275.TopLeft, new GStruct182?(gstruct2), false, gstruct.Width - 12f);
			num += gclass.GetTextSize().Y + 4f;
		}
		float num3 = num - num2 + 8f;
		this.float_3 = Math.Max(0f, Math.Min(this.float_3, Math.Max(0f, num3 - gstruct2.Height)));
	}

	// Token: 0x06002855 RID: 10325 RVA: 0x000ECF30 File Offset: 0x000EB130
	private void method_16(Class49 class49_3)
	{
		GStruct182 gstruct = class49_3.method_25();
		bool flag = gstruct.X < this.gstruct182_0.X + this.gstruct182_0.Width && gstruct.X + gstruct.Width > this.gstruct182_0.X && gstruct.Y < this.gstruct182_0.Y + this.gstruct182_0.Height && gstruct.Y + gstruct.Height > this.gstruct182_0.Y;
		Class34 components = this.Components;
		if (!flag && (components == null || !components.method_5(class49_3)))
		{
			return;
		}
		Class37.smethod_20(class49_3, new GStruct84(Class37.WindowWidth / 2f, 240f));
		if (!class49_3.bool_2)
		{
			Class37.smethod_21(class49_3);
		}
	}

	// Token: 0x06002856 RID: 10326 RVA: 0x000ECFF8 File Offset: 0x000EB1F8
	private float method_17(Class37.Class39 class39_0, GStruct182 gstruct182_3, GStruct182 gstruct182_4, float float_14, float float_15)
	{
		GStruct182 gstruct182_5 = new GStruct182(gstruct182_3.X, float_14 - 6.5f, gstruct182_3.Width, 13f);
		string b = "component:" + class39_0.string_0;
		if (float_14 + 13f > gstruct182_4.Y && float_14 - 13f < gstruct182_4.Y + gstruct182_4.Height)
		{
			bool flag = this.method_69(gstruct182_5, 1) && Class37.smethod_25(gstruct182_4, this.gstruct84_1);
			bool flag2 = class39_0.string_3 == "on screen";
			GStruct88 gstruct88_ = class39_0.bool_0 ? Class37.gstruct88_6 : ((flag || flag2) ? GStruct88.White : Class37.gstruct88_8);
			string string_ = (class39_0.bool_0 ? "> " : "   ") + class39_0.string_1 + (flag2 ? string.Empty : ("  (" + class39_0.string_3 + ")")) + (class39_0.bool_1 ? "  *" : string.Empty);
			this.Text("components.row." + class39_0.string_0, string_, 10.5f, new GStruct84(gstruct182_3.X + 6f, float_14), this.method_12(gstruct88_), float_15 + 0.002f, GEnum275.CentreLeft, new GStruct182?(gstruct182_4), false, 0f);
			if (flag)
			{
				this.method_86(class39_0.string_2);
			}
			if (flag && this.bool_11 && !this.bool_18)
			{
				this.bool_18 = true;
				this.string_3 = b;
				this.string_1 = class39_0.string_0;
				this.gstruct84_0 = this.gstruct84_1;
			}
		}
		if (this.string_3 == b)
		{
			if (this.bool_10 && !Class37.smethod_25(gstruct182_3, this.gstruct84_1) && GStruct84.Distance(this.gstruct84_1, this.gstruct84_0) > 4f)
			{
				this.string_3 = null;
				Class49 @class = class39_0.func_0();
				if (@class != null)
				{
					this.method_47(@class);
				}
			}
			else if (this.bool_12 && Class37.smethod_25(gstruct182_5, this.gstruct84_1))
			{
				Class49 class2 = class39_0.class49_0 ?? class39_0.func_0();
				if (class2 != null)
				{
					if (class39_0.class49_0 == null)
					{
						this.method_16(class2);
					}
					this.list_1.Clear();
					this.list_1.Add(class2);
				}
			}
		}
		return float_14 + 13f;
	}

	// Token: 0x06002857 RID: 10327 RVA: 0x000ED260 File Offset: 0x000EB460
	private void method_18()
	{
		GStruct182 gstruct = this.gstruct182_1;
		this.Box("settings.back", new GStruct84(gstruct.X, gstruct.Y), Class37.smethod_26(gstruct), this.method_12(Class37.gstruct88_1), 0.89f, GEnum275.TopLeft, 0f, null);
		this.method_66(gstruct, 1);
		GStruct182 gstruct2 = new GStruct182(gstruct.X, gstruct.Y + 4f, gstruct.Width, gstruct.Height - 8f);
		if (this.int_8 != 0 && Class37.smethod_25(gstruct, this.gstruct84_1))
		{
			this.float_4 -= (float)this.int_8 * 30f;
			this.int_8 = 0;
		}
		this.float_4 = Math.Max(0f, Math.Min(this.float_4, Math.Max(0f, this.float_5 - gstruct2.Height)));
		float num = gstruct2.Y - this.float_4;
		float float_ = gstruct.X + 8f;
		float float_2 = gstruct.Width - 16f;
		foreach (Class49 class49_ in this.list_1.ToArray())
		{
			num = this.method_19(class49_, float_, num, float_2, gstruct2);
			num += 8f;
		}
		this.float_5 = num + this.float_4 - gstruct2.Y;
		if (this.float_5 > gstruct2.Height)
		{
			float num2 = gstruct2.Height * gstruct2.Height / this.float_5;
			float num3 = gstruct2.Y + (gstruct2.Height - num2) * this.float_4 / Math.Max(1f, this.float_5 - gstruct2.Height);
			this.Box("settings.scrollbar", new GStruct84(gstruct.X + gstruct.Width - 3f, num3), new GStruct84(2f, num2), this.method_12(new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 60)), 0.894f, GEnum275.TopLeft, 0f, null);
		}
	}

	// Token: 0x06002858 RID: 10328 RVA: 0x000ED48C File Offset: 0x000EB68C
	private float method_19(Class49 class49_3, float float_14, float float_15, float float_16, GStruct182 gstruct182_3)
	{
		string text = "settings." + class49_3.string_0 + ".";
		this.Text(text + "title", class49_3.string_2, 10.5f, new GStruct84(float_14 - 2f, float_15 + 7f), this.method_12(Class37.gstruct88_6), 0.9f, GEnum275.CentreLeft, new GStruct182?(gstruct182_3), false, 0f);
		float_15 += 16f;
		foreach (Class50 class50_ in Class37.smethod_6(class49_3))
		{
			float_15 += this.method_22(class49_3, class50_, text, float_14, float_15, float_16, gstruct182_3);
		}
		bool flag = false;
		foreach (Class50 @class in class49_3.list_0)
		{
			if (@class.func_2 == null || @class.func_2())
			{
				if (!flag)
				{
					float_15 += 6f;
					flag = true;
				}
				float_15 += this.method_22(class49_3, @class, text, float_14, float_15, float_16, gstruct182_3);
			}
		}
		return float_15;
	}

	// Token: 0x06002859 RID: 10329 RVA: 0x000ED5D4 File Offset: 0x000EB7D4
	private static List<Class50> smethod_6(Class49 class49_3)
	{
		List<Class50> list = new List<Class50>();
		string[] string_ = new string[]
		{
			"closest",
			"TopLeft",
			"TopCentre",
			"TopRight",
			"CentreLeft",
			"Centre",
			"CentreRight",
			"BottomLeft",
			"BottomCentre",
			"BottomRight"
		};
		string[] array = new string[10];
		array[0] = "Closest";
		Array.Copy(Class37.string_2, 0, array, 1, 9);
		Class50 @class = Class50.smethod_2("@anchor", "Anchor", "The point of the window the element is placed from. Closest: the nearest one, as it is moved.", "closest", string_, array);
		@class.func_3 = delegate()
		{
			if (!class49_3.bool_2)
			{
				return "closest";
			}
			return class49_3.enum4_1.ToString();
		};
		@class.action_0 = delegate(string string_0)
		{
			if (string_0 == "closest")
			{
				class49_3.bool_2 = false;
				Class37.smethod_21(class49_3);
				return;
			}
			Enum4 enum4_;
			if (Enum.TryParse<Enum4>(string_0, out enum4_))
			{
				class49_3.bool_2 = true;
				class49_3.method_27(enum4_);
			}
		};
		list.Add(@class);
		string[] string_2 = new string[]
		{
			"Default",
			"TopLeft",
			"TopCentre",
			"TopRight",
			"CentreLeft",
			"Centre",
			"CentreRight",
			"BottomLeft",
			"BottomCentre",
			"BottomRight"
		};
		string[] array2 = new string[10];
		array2[0] = "osu!'s own point";
		Array.Copy(Class37.string_2, 0, array2, 1, 9);
		Class50 class2 = Class50.smethod_2("@origin", "Origin", "The point of the element placed at its position, that it turns and scales around and grows away from.", "Default", string_2, array2);
		class2.func_3 = (() => class49_3.enum5_0.ToString());
		class2.action_0 = delegate(string string_0)
		{
			Enum5 enum5_;
			if (Enum.TryParse<Enum5>(string_0, out enum5_))
			{
				class49_3.method_26(enum5_);
			}
		};
		list.Add(class2);
		Class50 class3 = Class50.smethod_1("@scale", "Scale", "How big the element is.", 1f, 0.1f, 4f, 0.01f, "0.00");
		class3.func_3 = (() => Class50.smethod_3(class49_3.float_0));
		class3.action_0 = delegate(string string_0)
		{
			class49_3.float_0 = Class37.smethod_19(Class37.smethod_7(string_0, 1f));
		};
		list.Add(class3);
		Class50 class4 = Class50.smethod_1("@rotation", "Rotation", "Degrees, clockwise.", 0f, -180f, 180f, 1f, "0");
		class4.func_3 = (() => Class50.smethod_3(class49_3.float_1));
		class4.action_0 = delegate(string string_0)
		{
			class49_3.float_1 = Class49.smethod_15(Class37.smethod_7(string_0, 0f));
		};
		list.Add(class4);
		Class50 class5 = Class50.smethod_1("@opacity", "Opacity", "How visible the element is.", 1f, 0f, 1f, 0.01f, "0.##");
		class5.bool_0 = true;
		class5.func_3 = (() => Class50.smethod_3(class49_3.float_2));
		class5.action_0 = delegate(string string_0)
		{
			class49_3.float_2 = Math.Max(0f, Math.Min(1f, Class37.smethod_7(string_0, 1f)));
		};
		list.Add(class5);
		Class50 class6 = Class50.Colour("@colour", "Colour", "A colour the element is tinted with (white keeps its own).", GStruct88.White);
		class6.func_3 = (() => Class50.smethod_4(class49_3.gstruct88_0));
		class6.action_0 = delegate(string string_0)
		{
			GStruct88 gstruct;
			if (Class50.smethod_5(string_0, out gstruct))
			{
				class49_3.gstruct88_0 = gstruct;
			}
		};
		list.Add(class6);
		Class50 class7 = Class50.smethod_2("@interface", "Without the interface", "What the element does when the in-game interface is turned off (Shift+Tab).", "Follow", new string[]
		{
			"Follow",
			"Show",
			"Hide"
		}, new string[]
		{
			"As osu! does it",
			"Always shown",
			"Hidden with it"
		});
		class7.func_3 = (() => class49_3.enum6_0.ToString());
		class7.action_0 = delegate(string string_0)
		{
			Enum6 enum6_;
			if (Enum.TryParse<Enum6>(string_0, out enum6_))
			{
				class49_3.enum6_0 = enum6_;
			}
		};
		list.Add(class7);
		return list;
	}

	// Token: 0x0600285A RID: 10330 RVA: 0x000ED970 File Offset: 0x000EBB70
	private static float smethod_7(string string_6, float float_14)
	{
		float result;
		if (!float.TryParse(string_6, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
		{
			return float_14;
		}
		return result;
	}

	// Token: 0x0600285B RID: 10331 RVA: 0x0001F2C4 File Offset: 0x0001D4C4
	private string method_20(Class49 class49_3, Class50 class50_0)
	{
		if (class49_3.method_3(class50_0.string_0) != class50_0)
		{
			return class50_0.func_3();
		}
		return class49_3.method_4(class50_0.string_0);
	}

	// Token: 0x0600285C RID: 10332 RVA: 0x000ED994 File Offset: 0x000EBB94
	private void method_21(Class49 class49_3, Class50 class50_0, string string_6, string string_7)
	{
		if (this.method_20(class49_3, class50_0) == class50_0.method_3(string_6))
		{
			return;
		}
		this.method_5(string_7);
		if (class49_3.method_3(class50_0.string_0) == class50_0)
		{
			class49_3.method_9(class50_0.string_0, string_6);
			return;
		}
		class50_0.action_0(class50_0.method_3(string_6));
	}

	// Token: 0x0600285D RID: 10333 RVA: 0x000ED9F0 File Offset: 0x000EBBF0
	private float method_22(Class49 class49_3, Class50 class50_0, string string_6, float float_14, float float_15, float float_16, GStruct182 gstruct182_3)
	{
		string key = string_6 + class50_0.string_0;
		string text = this.method_20(class49_3, class50_0);
		bool flag = class50_0.method_3(text) != class50_0.string_3;
		float num;
		switch (class50_0.enum7_0)
		{
		case Enum7.Toggle:
			num = 15f;
			goto IL_A6;
		case Enum7.Number:
			num = 25f;
			goto IL_A6;
		case Enum7.Colour:
			num = 40f;
			goto IL_A6;
		}
		num = 28f;
		IL_A6:
		GStruct182 gstruct = new GStruct182(float_14 - 2f, float_15, float_16 + 4f, num);
		bool flag2;
		if ((flag2 = (float_15 + num > gstruct182_3.Y && float_15 < gstruct182_3.Y + gstruct182_3.Height)) && this.method_69(gstruct, 1) && Class37.smethod_25(gstruct182_3, this.gstruct84_1))
		{
			this.method_86(class50_0.string_2);
		}
		float num2 = float_14;
		if (flag)
		{
			GStruct182 gstruct182_4 = new GStruct182(float_14 - 1f, float_15 + 1f, 9f, 10f);
			bool flag3 = Class37.smethod_25(gstruct182_4, this.gstruct84_1);
			this.method_64(key + ".revert", GEnum265.undo, 6f, new GStruct84(float_14 + 3.5f, float_15 + 6f), this.method_12(flag3 ? GStruct88.White : Class37.gstruct88_5), 0.90199995f, new GStruct182?(gstruct182_3));
			if (flag2 && this.method_70(key + ".revert", gstruct182_4, 1) && Class37.smethod_25(gstruct182_3, this.gstruct84_1))
			{
				this.method_21(class49_3, class50_0, class50_0.string_3, null);
				return num;
			}
			num2 += 10f;
		}
		this.Text(key + ".label", class50_0.string_1, 9.5f, new GStruct84(num2, float_15 + 6f), this.method_12(Class37.gstruct88_7), 0.90199995f, GEnum275.CentreLeft, new GStruct182?(gstruct182_3), false, 0f);
		if (!flag2)
		{
			return num;
		}
		switch (class50_0.enum7_0)
		{
		case Enum7.Toggle:
			this.method_23(class49_3, class50_0, key, text == "1", float_14, float_15, float_16, gstruct182_3, gstruct);
			break;
		case Enum7.Number:
			this.method_24(class49_3, class50_0, key, Class37.smethod_7(text, 0f), float_14, float_15, float_16, gstruct182_3);
			break;
		case Enum7.Choice:
			this.method_25(class49_3, class50_0, key, text, float_14, float_15, float_16, gstruct182_3);
			break;
		case Enum7.Colour:
			this.method_26(class49_3, class50_0, key, text, float_14, float_15, float_16, gstruct182_3);
			break;
		default:
			this.method_90(key + ".text", text, new GStruct84(float_14, float_15 + 13f), float_16, new GStruct182?(gstruct182_3), delegate(string string_0)
			{
				this.method_21(class49_3, class50_0, string_0, key);
			}, class50_0.int_0);
			break;
		}
		return num;
	}

	// Token: 0x0600285E RID: 10334 RVA: 0x000EDD68 File Offset: 0x000EBF68
	private void method_23(Class49 class49_3, Class50 class50_0, string string_6, bool bool_20, float float_14, float float_15, float float_16, GStruct182 gstruct182_3, GStruct182 gstruct182_4)
	{
		GStruct84 gstruct84_ = new GStruct84(float_14 + float_16 - 10f, float_15 + 1.5f);
		this.Box(string_6 + ".box", gstruct84_, new GStruct84(10f, 10f), this.method_12(bool_20 ? Class37.gstruct88_5 : Class37.gstruct88_3), 0.902f, GEnum275.TopLeft, 0f, new GStruct182?(gstruct182_3));
		if (bool_20)
		{
			this.method_64(string_6 + ".tick", GEnum265.check, 6.5f, gstruct84_ + new GStruct84(5f, 5f), this.method_12(new GStruct88(20, 20, 20)), 0.903f, new GStruct182?(gstruct182_3));
		}
		if (this.method_70(string_6 + ".toggle", gstruct182_4, 1) && Class37.smethod_25(gstruct182_3, this.gstruct84_1))
		{
			this.method_21(class49_3, class50_0, bool_20 ? "0" : "1", null);
		}
	}

	// Token: 0x0600285F RID: 10335 RVA: 0x000EDE6C File Offset: 0x000EC06C
	private void method_24(Class49 class49_3, Class50 class50_0, string string_6, float float_14, float float_15, float float_16, float float_17, GStruct182 gstruct182_3)
	{
		string string_7 = class50_0.Display(float_14) + ((class50_0.string_0 == "@scale") ? "x" : ((class50_0.string_0 == "@rotation") ? "°" : string.Empty));
		this.Text(string_6 + ".value", string_7, 8f, new GStruct84(float_15 + float_17, float_16 + 6f), this.method_12(Class37.gstruct88_5), 0.902f, GEnum275.CentreRight, new GStruct182?(gstruct182_3), false, 0f);
		GStruct182 gstruct182_4 = new GStruct182(float_15, float_16 + 14f, float_17, 8f);
		float num = Math.Max(0.0001f, class50_0.float_1 - class50_0.float_0);
		float num2 = Math.Max(0f, Math.Min(1f, (float_14 - class50_0.float_0) / num));
		this.Box(string_6 + ".track", new GStruct84(float_15, float_16 + 17f), new GStruct84(float_17, 2f), this.method_12(Class37.gstruct88_3), 0.902f, GEnum275.TopLeft, 0f, new GStruct182?(gstruct182_3));
		this.Box(string_6 + ".fill", new GStruct84(float_15, float_16 + 17f), new GStruct84(float_17 * num2, 2f), this.method_12(Class37.gstruct88_5), 0.903f, GEnum275.TopLeft, 0f, new GStruct182?(gstruct182_3));
		bool flag = this.method_71(string_6 + ".slider");
		this.Box(string_6 + ".knob", new GStruct84(float_15 + float_17 * num2, float_16 + 18f), new GStruct84(flag ? 5f : 4f, 8f), this.method_12((flag || Class37.smethod_25(gstruct182_4, this.gstruct84_1)) ? GStruct88.White : Class37.gstruct88_5), 0.904f, GEnum275.Centre, 0f, new GStruct182?(gstruct182_3));
		this.method_70(string_6 + ".slider", gstruct182_4, 1);
		if (this.method_71(string_6 + ".slider"))
		{
			float num3 = class50_0.float_0 + Math.Max(0f, Math.Min(1f, (this.gstruct84_1.X - float_15) / float_17)) * num;
			this.method_21(class49_3, class50_0, Class50.smethod_3(num3), string_6);
		}
	}

	// Token: 0x06002860 RID: 10336 RVA: 0x000EE0DC File Offset: 0x000EC2DC
	private void method_25(Class49 class49_3, Class50 class50_0, string string_6, string string_7, float float_14, float float_15, float float_16, GStruct182 gstruct182_3)
	{
		GStruct182 gstruct = new GStruct182(float_14, float_15 + 13f, float_16, 12f);
		string text = "choice:" + string_6;
		bool flag = this.list_9.Count > 0 && this.list_9[0].string_0 == text;
		bool flag2 = Class37.smethod_25(gstruct, this.gstruct84_1) && !this.method_67(this.gstruct84_1, 1);
		this.Box(string_6 + ".choice", new GStruct84(gstruct.X, gstruct.Y), Class37.smethod_26(gstruct), this.method_12((flag || flag2) ? Class37.gstruct88_4 : Class37.gstruct88_3), 0.902f, GEnum275.TopLeft, 0f, new GStruct182?(gstruct182_3));
		this.Text(string_6 + ".current", class50_0.method_2(string_7), 8f, new GStruct84(gstruct.X + 4f, gstruct.Y + 6f), this.method_12(GStruct88.White), 0.903f, GEnum275.CentreLeft, new GStruct182?(gstruct182_3), false, 0f);
		this.method_64(string_6 + ".caret", GEnum265.caret_down, 7f, new GStruct84(gstruct.X + gstruct.Width - 6f, gstruct.Y + 6f), this.method_12(Class37.gstruct88_8), 0.903f, new GStruct182?(gstruct182_3));
		if (this.method_70(string_6 + ".open", gstruct, 1) && Class37.smethod_25(gstruct182_3, this.gstruct84_1))
		{
			if (flag)
			{
				this.list_9.Clear();
				return;
			}
			this.method_80(text, new GStruct84(gstruct.X, gstruct.Y + gstruct.Height + 1f), delegate
			{
				List<Class37.Class41> list = new List<Class37.Class41>();
				string[] array = class50_0.method_0();
				string[] array2 = class50_0.method_1();
				string b = this.method_20(class49_3, class50_0);
				if (array.Length == 0)
				{
					list.Add(new Class37.Class41
					{
						string_0 = ((class50_0.string_0 == "image") ? "No pictures yet: drop one on the window" : "Nothing to choose"),
						bool_0 = false
					});
				}
				for (int i = 0; i < array.Length; i++)
				{
					string chosen = array[i];
					list.Add(new Class37.Class41
					{
						string_0 = ((i < array2.Length) ? array2[i] : chosen),
						int_0 = ((string.Equals(chosen, b, StringComparison.OrdinalIgnoreCase) > false) ? 1 : 0),
						action_0 = delegate()
						{
							this.method_21(class49_3, class50_0, chosen, null);
						}
					});
				}
				return list;
			}, gstruct.Width);
		}
	}

	// Token: 0x06002861 RID: 10337 RVA: 0x000EE2E8 File Offset: 0x000EC4E8
	private void method_26(Class49 class49_3, Class50 class50_0, string string_6, string string_7, float float_14, float float_15, float float_16, GStruct182 gstruct182_3)
	{
		GStruct88 gstruct88_;
		Class50.smethod_5(string_7, out gstruct88_);
		this.Box(string_6 + ".preview", new GStruct84(float_14 + float_16 - 10f, float_15 + 1.5f), new GStruct84(10f, 10f), this.method_12(gstruct88_), 0.902f, GEnum275.TopLeft, 0f, new GStruct182?(gstruct182_3));
		for (int i = 0; i < Class37.gstruct88_0.Length; i++)
		{
			GStruct84 gstruct = new GStruct84(float_14 + (float)(i % 8) * 11f, float_15 + 14f + (float)(i / 8) * 11f);
			GStruct182 gstruct182_4 = new GStruct182(gstruct.X, gstruct.Y, 9f, 9f);
			if (Class37.gstruct88_0[i] == gstruct88_)
			{
				this.Box(string_6 + ".chosen", gstruct - new GStruct84(1f, 1f), new GStruct84(11f, 11f), this.method_12(Class37.gstruct88_5), 0.902f, GEnum275.TopLeft, 0f, new GStruct182?(gstruct182_3));
			}
			this.Box(string_6 + ".swatch" + i.ToString(), gstruct, new GStruct84(9f, 9f), this.method_12(Class37.gstruct88_0[i]), 0.903f, GEnum275.TopLeft, 0f, new GStruct182?(gstruct182_3));
			if (this.method_70(string_6 + ".swatch" + i.ToString(), gstruct182_4, 1) && Class37.smethod_25(gstruct182_3, this.gstruct84_1))
			{
				this.method_21(class49_3, class50_0, Class50.smethod_4(Class37.gstruct88_0[i]), null);
			}
		}
		float num = float_14 + 88f + 4f;
		this.method_90(string_6 + ".hex", string_7, new GStruct84(num, float_15 + 16f), Math.Max(30f, float_14 + float_16 - num), new GStruct182?(gstruct182_3), delegate(string string_0)
		{
			GStruct88 gstruct2;
			if (Class50.smethod_5(string_0, out gstruct2))
			{
				this.method_21(class49_3, class50_0, Class50.smethod_4(gstruct2), string_6);
			}
		}, 7);
	}

	// Token: 0x06002862 RID: 10338 RVA: 0x000EE544 File Offset: 0x000EC744
	private void method_27()
	{
		bool flag = !this.method_67(this.gstruct84_1, 0);
		this.class49_0 = ((this.enum3_0 != Class37.Enum3.None || !flag || this.class43_0 != null) ? null : this.method_28(this.gstruct84_1, null));
		this.method_30();
		bool flag2 = this.list_1.Count > 0;
		GStruct182 gstruct182_ = flag2 ? this.method_29() : new GStruct182(0f, 0f, 0f, 0f);
		bool bool_ = flag2 && (this.enum3_0 == Class37.Enum3.None || this.enum3_0 == Class37.Enum3.Pending || this.enum3_0 == Class37.Enum3.Scale || this.enum3_0 == Class37.Enum3.Resize || this.enum3_0 == Class37.Enum3.Rotate);
		if (flag2)
		{
			this.method_31(gstruct182_, bool_);
			this.method_32();
		}
		switch (this.enum3_0)
		{
		case Class37.Enum3.None:
			if (flag && this.class43_0 == null)
			{
				this.method_34(gstruct182_, bool_);
			}
			break;
		case Class37.Enum3.Pending:
			if (!this.bool_10)
			{
				this.method_35();
			}
			else if (GStruct84.Distance(this.gstruct84_1, this.gstruct84_0) > 3f)
			{
				this.method_38();
			}
			break;
		case Class37.Enum3.Move:
			this.method_39();
			break;
		case Class37.Enum3.Box:
			this.method_41();
			break;
		case Class37.Enum3.Scale:
			this.method_43();
			break;
		case Class37.Enum3.Resize:
			this.method_44();
			break;
		case Class37.Enum3.Rotate:
			this.method_45();
			break;
		case Class37.Enum3.Place:
			this.method_48();
			break;
		}
		this.method_33();
	}

	// Token: 0x06002863 RID: 10339 RVA: 0x0001F2ED File Offset: 0x0001D4ED
	private static bool smethod_8(Class49 class49_3)
	{
		return class49_3.bool_1;
	}

	// Token: 0x06002864 RID: 10340 RVA: 0x000EE6B4 File Offset: 0x000EC8B4
	private static bool smethod_9(Class49 class49_3, GStruct84 gstruct84_2, out float float_14)
	{
		GStruct182 naturalBounds = class49_3.NaturalBounds;
		float num = Math.Max(0.01f, class49_3.float_0);
		float_14 = naturalBounds.Width * naturalBounds.Height * num * num;
		GStruct84 gstruct = Class37.smethod_10(class49_3, gstruct84_2);
		float num2 = 2f / num;
		if (gstruct.X < naturalBounds.X - num2 || gstruct.X > naturalBounds.X + naturalBounds.Width + num2 || gstruct.Y < naturalBounds.Y - num2 || gstruct.Y > naturalBounds.Y + naturalBounds.Height + num2)
		{
			return false;
		}
		if (class49_3.string_0 == "frame")
		{
			float num3 = 10f / num;
			return gstruct.X <= naturalBounds.X + num3 || gstruct.X >= naturalBounds.X + naturalBounds.Width - num3 || gstruct.Y <= naturalBounds.Y + num3 || gstruct.Y >= naturalBounds.Y + naturalBounds.Height - num3;
		}
		return true;
	}

	// Token: 0x06002865 RID: 10341 RVA: 0x000EE7CC File Offset: 0x000EC9CC
	private static GStruct84 smethod_10(Class49 class49_3, GStruct84 gstruct84_2)
	{
		float windowWidth = Class37.WindowWidth;
		GStruct84 gstruct = gstruct84_2 - class49_3.method_20(windowWidth, 480f);
		if (class49_3.float_1 != 0f)
		{
			double num = (double)(-(double)class49_3.float_1) * 3.141592653589793 / 180.0;
			float num2 = (float)Math.Cos(num);
			float num3 = (float)Math.Sin(num);
			gstruct = new GStruct84(gstruct.X * num2 - gstruct.Y * num3, gstruct.X * num3 + gstruct.Y * num2);
		}
		float num4 = Math.Max(0.01f, class49_3.float_0);
		gstruct.X /= (class49_3.bool_3 ? (-num4) : num4);
		gstruct.Y /= (class49_3.bool_4 ? (-num4) : num4);
		return class49_3.method_19(windowWidth, 480f) + gstruct;
	}

	// Token: 0x06002866 RID: 10342 RVA: 0x000EE8AC File Offset: 0x000ECAAC
	private Class49 method_28(GStruct84 gstruct84_2, Class49 class49_3 = null)
	{
		List<KeyValuePair<Class49, float>> list = Class37.smethod_11(gstruct84_2);
		if (list.Count == 0)
		{
			return null;
		}
		if (class49_3 != null)
		{
			int num = list.FindIndex((KeyValuePair<Class49, float> keyValuePair_0) => keyValuePair_0.Key == class49_3);
			return list[(num + 1) % list.Count].Key;
		}
		foreach (KeyValuePair<Class49, float> keyValuePair in list)
		{
			if (this.list_1.Contains(keyValuePair.Key))
			{
				return keyValuePair.Key;
			}
		}
		return list[0].Key;
	}

	// Token: 0x06002867 RID: 10343 RVA: 0x000EE97C File Offset: 0x000ECB7C
	private static List<KeyValuePair<Class49, float>> smethod_11(GStruct84 gstruct84_2)
	{
		List<KeyValuePair<Class49, float>> list = new List<KeyValuePair<Class49, float>>();
		foreach (Class49 @class in Class45.list_0)
		{
			float value;
			if (Class37.smethod_8(@class) && Class37.smethod_9(@class, gstruct84_2, out value))
			{
				list.Add(new KeyValuePair<Class49, float>(@class, value));
			}
		}
		list.Sort((KeyValuePair<Class49, float> keyValuePair_0, KeyValuePair<Class49, float> keyValuePair_1) => keyValuePair_0.Value.CompareTo(keyValuePair_1.Value));
		return list;
	}

	// Token: 0x06002868 RID: 10344 RVA: 0x0001F2F5 File Offset: 0x0001D4F5
	private GStruct182 method_29()
	{
		return Class37.smethod_12(this.list_1);
	}

	// Token: 0x06002869 RID: 10345 RVA: 0x000EEA14 File Offset: 0x000ECC14
	private static GStruct182 smethod_12(List<Class49> list_10)
	{
		bool flag = false;
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		foreach (Class49 @class in list_10)
		{
			GStruct182 gstruct = @class.method_25();
			num = (flag ? Math.Min(num, gstruct.X) : gstruct.X);
			num2 = (flag ? Math.Min(num2, gstruct.Y) : gstruct.Y);
			num3 = (flag ? Math.Max(num3, gstruct.X + gstruct.Width) : (gstruct.X + gstruct.Width));
			num4 = (flag ? Math.Max(num4, gstruct.Y + gstruct.Height) : (gstruct.Y + gstruct.Height));
			flag = true;
		}
		return new GStruct182(num, num2, num3 - num, num4 - num2);
	}

	// Token: 0x0600286A RID: 10346 RVA: 0x0001F302 File Offset: 0x0001D502
	private static GStruct84 Centre(GStruct182 gstruct182_3)
	{
		return new GStruct84(gstruct182_3.X + gstruct182_3.Width / 2f, gstruct182_3.Y + gstruct182_3.Height / 2f);
	}

	// Token: 0x0600286B RID: 10347 RVA: 0x000EEB20 File Offset: 0x000ECD20
	private void method_30()
	{
		int num = 0;
		foreach (Class49 @class in Class45.list_0)
		{
			if (Class37.smethod_8(@class))
			{
				bool flag = this.list_1.Contains(@class);
				bool flag2 = @class == this.class49_0;
				GStruct84[] array = @class.method_24();
				GStruct88 gstruct88_ = flag ? Class37.gstruct88_5 : (flag2 ? GStruct88.White : new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 110));
				float float_ = flag ? 1.2f : 0.7f;
				string str = "outline." + @class.string_0 + ".";
				for (int i = 0; i < 4; i++)
				{
					this.Line(str + i.ToString(), array[i], array[(i + 1) % 4], float_, gstruct88_, 0.8f);
				}
				if (flag || flag2)
				{
					GStruct84 gstruct84_ = (array[0] + array[2]) / 2f;
					GStruct84 gstruct = array[1] - array[0];
					GStruct84 gstruct2 = array[3] - array[0];
					this.Box(str + "fill", gstruct84_, new GStruct84(gstruct.Length(), gstruct2.Length()), flag ? new GStruct88(byte.MaxValue, 204, 51, 40) : new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, flag2 ? 36 : 14), 0.795f, GEnum275.Centre, (float)Math.Atan2((double)gstruct.Y, (double)gstruct.X), null);
					GStruct182 gstruct3 = @class.method_25();
					string string_ = @class.string_2 + (Class45.smethod_11(@class) ? " - placeholder, applies to skins that draw one" : string.Empty);
					this.Text(str + "label", string_, 9f, new GStruct84(gstruct3.X, Math.Max(10f, gstruct3.Y - 1f)), GStruct88.White, 0.811f, GEnum275.BottomLeft, null, false, 0f);
				}
				num++;
			}
		}
	}

	// Token: 0x0600286C RID: 10348 RVA: 0x000EEDA8 File Offset: 0x000ECFA8
	private void method_31(GStruct182 gstruct182_3, bool bool_20)
	{
		GStruct182 gstruct = new GStruct182(gstruct182_3.X - 3f, gstruct182_3.Y - 3f, gstruct182_3.Width + 6f, gstruct182_3.Height + 6f);
		GStruct84[] array = new GStruct84[]
		{
			new GStruct84(gstruct.X, gstruct.Y),
			new GStruct84(gstruct.X + gstruct.Width, gstruct.Y),
			new GStruct84(gstruct.X + gstruct.Width, gstruct.Y + gstruct.Height),
			new GStruct84(gstruct.X, gstruct.Y + gstruct.Height)
		};
		for (int i = 0; i < 4; i++)
		{
			this.Line("selection.edge" + i.ToString(), array[i], array[(i + 1) % 4], 1.5f, Class37.gstruct88_5, 0.82f);
		}
		string text = this.list_1.Count.ToString(GClass1187.numberFormatInfo_0);
		GStruct84 gstruct2 = this.method_65(text, 7.5f, false) + new GStruct84(4f, 1f);
		this.Box("selection.count", new GStruct84(gstruct.X, gstruct.Y - gstruct2.Y), gstruct2, Class37.gstruct88_5, 0.821f, GEnum275.TopLeft, 0f, null);
		this.Text("selection.countText", text, 7.5f, new GStruct84(gstruct.X + 2f, gstruct.Y - gstruct2.Y / 2f), new GStruct88(20, 20, 20), 0.822f, GEnum275.CentreLeft, null, false, 0f);
		if (!bool_20)
		{
			return;
		}
		bool flag = this.list_1.TrueForAll((Class49 class49_0) => class49_0.bool_5);
		bool flag2 = this.list_1.TrueForAll((Class49 class49_0) => class49_0.bool_6);
		for (int j = 0; j < 8; j++)
		{
			bool flag3 = j % 2 == 0;
			bool flag4 = j == 1 || j == 5;
			if (flag3 || !(flag4 ? (!flag2) : (!flag)))
			{
				GStruct84 gstruct84_ = Class37.smethod_13(gstruct, j);
				bool flag5 = GStruct84.Distance(gstruct84_, this.gstruct84_1) <= 5f;
				this.Box("handle" + j.ToString(), gstruct84_, new GStruct84(5f, 5f), flag5 ? GStruct88.White : Class37.gstruct88_5, 0.83f, GEnum275.Centre, 0f, null);
				if (flag3)
				{
					GStruct84 gstruct84_2 = Class37.smethod_14(gstruct, j);
					bool flag6 = GStruct84.Distance(gstruct84_2, this.gstruct84_1) <= 5f;
					this.method_64("rotate" + j.ToString(), GEnum265.repeat, 6f, gstruct84_2, flag6 ? GStruct88.White : Class37.gstruct88_5, 0.83f, null);
				}
			}
		}
		GStruct84 gstruct3 = Class37.smethod_15(gstruct);
		GEnum265[] array2 = new GEnum265[]
		{
			GEnum265.undo,
			GEnum265.repeat,
			GEnum265.arrows_h,
			GEnum265.arrows_v
		};
		string[] array3 = new string[]
		{
			"Turn 90 degrees anticlockwise (Ctrl+,)",
			"Turn 90 degrees clockwise (Ctrl+.)",
			"Flip horizontally (Ctrl+H flips across the screen)",
			"Flip vertically (Ctrl+J flips across the screen)"
		};
		for (int k = 0; k < 4; k++)
		{
			GStruct182 gstruct4 = new GStruct182(gstruct3.X + (float)k * 14f, gstruct3.Y, 12f, 12f);
			bool flag7 = Class37.smethod_25(gstruct4, this.gstruct84_1) && !this.method_67(this.gstruct84_1, 0);
			this.Box("button" + k.ToString(), new GStruct84(gstruct4.X, gstruct4.Y), new GStruct84(12f, 12f), flag7 ? Class37.smethod_27(Class37.gstruct88_5) : Class37.gstruct88_5, 0.83f, GEnum275.TopLeft, 0f, null);
			this.method_64("buttonIcon" + k.ToString(), array2[k], 6.5f, new GStruct84(gstruct4.X + 6f, gstruct4.Y + 6f), new GStruct88(20, 20, 20), 0.831f, null);
			if (flag7)
			{
				this.method_86(array3[k]);
			}
		}
	}

	// Token: 0x0600286D RID: 10349 RVA: 0x000EF280 File Offset: 0x000ED480
	private static GStruct84 smethod_13(GStruct182 gstruct182_3, int int_10)
	{
		float[] array = new float[]
		{
			0f,
			0.5f,
			1f,
			1f,
			1f,
			0.5f,
			0f,
			0f
		};
		float[] array2 = new float[]
		{
			0f,
			0f,
			0f,
			0.5f,
			1f,
			1f,
			1f,
			0.5f
		};
		return new GStruct84(gstruct182_3.X + array[int_10] * gstruct182_3.Width, gstruct182_3.Y + array2[int_10] * gstruct182_3.Height);
	}

	// Token: 0x0600286E RID: 10350 RVA: 0x000EF2D8 File Offset: 0x000ED4D8
	private static GStruct84 smethod_14(GStruct182 gstruct182_3, int int_10)
	{
		GStruct84 gstruct = Class37.smethod_13(gstruct182_3, int_10);
		GStruct84 gstruct2 = gstruct - Class37.Centre(gstruct182_3);
		gstruct2 = new GStruct84((float)Math.Sign(gstruct2.X), (float)Math.Sign(gstruct2.Y));
		return gstruct + gstruct2 * 7f;
	}

	// Token: 0x0600286F RID: 10351 RVA: 0x000EF328 File Offset: 0x000ED528
	private static GStruct84 smethod_15(GStruct182 gstruct182_3)
	{
		float num = gstruct182_3.Y - 26f;
		if (num < 16f)
		{
			num = gstruct182_3.Y + gstruct182_3.Height + 12f;
		}
		if (num > 466f)
		{
			num = Math.Max(16f, gstruct182_3.Y + 2f);
		}
		return new GStruct84(Math.Max(2f, Math.Min(Class37.WindowWidth - 58f, gstruct182_3.X + gstruct182_3.Width / 2f - 27f)), num);
	}

	// Token: 0x06002870 RID: 10352 RVA: 0x000EF3B8 File Offset: 0x000ED5B8
	private void method_32()
	{
		float windowWidth = Class37.WindowWidth;
		for (int i = 0; i < this.list_1.Count; i++)
		{
			Class49 @class = this.list_1[i];
			GStruct84 gstruct = Class49.smethod_9(@class.enum4_1, windowWidth, 480f);
			gstruct = new GStruct84(Math.Max(3f, Math.Min(windowWidth - 3f, gstruct.X)), Math.Max(3f, Math.Min(477f, gstruct.Y)));
			GStruct84 gstruct2 = @class.method_20(windowWidth, 480f);
			this.Line("anchor.line" + i.ToString(), gstruct, gstruct2, 1f, new GStruct88(238, 90, 90, 150), 0.84f);
			this.Box("anchor.dot" + i.ToString(), gstruct, new GStruct84(5f, 5f), new GStruct88(238, 68, 68), 0.841f, GEnum275.Centre, 0.7853982f, null);
			this.Box("anchor.origin" + i.ToString(), gstruct2, new GStruct84(3.5f, 3.5f), new GStruct88(byte.MaxValue, 150, 150), 0.842f, GEnum275.Centre, 0.7853982f, null);
		}
	}

	// Token: 0x06002871 RID: 10353 RVA: 0x000EF520 File Offset: 0x000ED720
	private void method_33()
	{
		for (int i = 0; i < this.list_5.Count; i++)
		{
			this.Box("guide.x" + i.ToString(), new GStruct84(this.list_5[i], 0f), new GStruct84(0.8f, 480f), new GStruct88(byte.MaxValue, 204, 51, 160), 0.815f, GEnum275.TopCentre, 0f, null);
		}
		for (int j = 0; j < this.list_6.Count; j++)
		{
			this.Box("guide.y" + j.ToString(), new GStruct84(0f, this.list_6[j]), new GStruct84(Class37.WindowWidth, 0.8f), new GStruct88(byte.MaxValue, 204, 51, 160), 0.815f, GEnum275.CentreLeft, 0f, null);
		}
	}

	// Token: 0x06002872 RID: 10354 RVA: 0x000EF628 File Offset: 0x000ED828
	private void method_34(GStruct182 gstruct182_3, bool bool_20)
	{
		if (this.int_8 != 0 && (this.class49_0 != null || this.list_1.Count > 0))
		{
			if (this.class49_0 != null && !this.list_1.Contains(this.class49_0))
			{
				this.list_1.Clear();
				this.list_1.Add(this.class49_0);
			}
			this.method_50((this.int_8 > 0) ? 1.05f : 0.952381f, "wheel");
			this.int_8 = 0;
		}
		if (this.bool_14 && this.class49_0 != null)
		{
			this.method_37(this.class49_0);
			return;
		}
		if (this.bool_13)
		{
			this.method_36();
			return;
		}
		if (!this.bool_11 || this.bool_18)
		{
			return;
		}
		if (bool_20)
		{
			GStruct182 gstruct182_4 = new GStruct182(gstruct182_3.X - 3f, gstruct182_3.Y - 3f, gstruct182_3.Width + 6f, gstruct182_3.Height + 6f);
			GStruct84 gstruct = Class37.smethod_15(gstruct182_4);
			int i = 0;
			while (i < 4)
			{
				if (!Class37.smethod_25(new GStruct182(gstruct.X + (float)i * 14f, gstruct.Y, 12f, 12f), this.gstruct84_1))
				{
					i++;
				}
				else
				{
					this.bool_18 = true;
					switch (i)
					{
					case 0:
						this.RotateBy(-90f);
						return;
					case 1:
						this.RotateBy(90f);
						return;
					case 2:
						this.method_49(true, false);
						return;
					default:
						this.method_49(false, false);
						return;
					}
				}
			}
			bool flag = this.list_1.TrueForAll((Class49 class49_0) => class49_0.bool_5);
			bool flag2 = this.list_1.TrueForAll((Class49 class49_0) => class49_0.bool_6);
			for (int j = 0; j < 8; j += 2)
			{
				if (GStruct84.Distance(Class37.smethod_14(gstruct182_4, j), this.gstruct84_1) <= 5f && GStruct84.Distance(Class37.smethod_13(gstruct182_4, j), this.gstruct84_1) > 5f)
				{
					this.bool_18 = true;
					this.method_42(Class37.Enum3.Rotate, j, gstruct182_4);
					return;
				}
			}
			for (int k = 0; k < 8; k++)
			{
				bool flag3 = k % 2 == 0;
				bool flag4 = k == 1 || k == 5;
				if ((flag3 || !(flag4 ? (!flag2) : (!flag))) && GStruct84.Distance(Class37.smethod_13(gstruct182_4, k), this.gstruct84_1) <= 5f)
				{
					this.bool_18 = true;
					this.method_42(flag3 ? Class37.Enum3.Scale : Class37.Enum3.Resize, k, gstruct182_4);
					return;
				}
			}
		}
		this.bool_18 = true;
		this.gstruct84_0 = this.gstruct84_1;
		this.class49_1 = this.class49_0;
		this.bool_8 = GClass1595.bool_0;
		if (this.class49_1 == null)
		{
			this.enum3_0 = Class37.Enum3.Box;
			this.list_4.Clear();
			if (this.bool_8)
			{
				this.list_4.AddRange(this.list_1);
			}
			return;
		}
		this.bool_7 = this.list_1.Contains(this.class49_1);
		if (this.bool_8)
		{
			if (!this.bool_7)
			{
				this.list_1.Add(this.class49_1);
			}
		}
		else if (!this.bool_7)
		{
			this.list_1.Clear();
			this.list_1.Add(this.class49_1);
		}
		this.enum3_0 = Class37.Enum3.Pending;
	}

	// Token: 0x06002873 RID: 10355 RVA: 0x000EF9A4 File Offset: 0x000EDBA4
	private void method_35()
	{
		this.enum3_0 = Class37.Enum3.None;
		if (this.class49_1 == null)
		{
			return;
		}
		if (this.bool_8)
		{
			if (this.bool_7)
			{
				this.list_1.Remove(this.class49_1);
			}
		}
		else if (this.bool_7 && this.list_1.Count == 1)
		{
			Class49 @class = this.method_28(this.gstruct84_1, this.class49_1);
			if (@class != null && @class != this.class49_1)
			{
				this.list_1.Clear();
				this.list_1.Add(@class);
			}
		}
		this.class49_1 = null;
	}

	// Token: 0x06002874 RID: 10356 RVA: 0x000EFA38 File Offset: 0x000EDC38
	private void method_36()
	{
		Class49 @class = this.class49_0;
		if (@class == null)
		{
			this.list_9.Clear();
			return;
		}
		if (GClass1595.bool_2)
		{
			this.method_37(@class);
			return;
		}
		if (!this.list_1.Contains(@class))
		{
			this.list_1.Clear();
			this.list_1.Add(@class);
		}
		this.method_80("context", this.gstruct84_1, new Func<List<Class37.Class41>>(this.method_57), 0f);
	}

	// Token: 0x06002875 RID: 10357 RVA: 0x0001F32F File Offset: 0x0001D52F
	private void method_37(Class49 class49_3)
	{
		if (!this.list_1.Contains(class49_3))
		{
			this.list_1.Clear();
			this.list_1.Add(class49_3);
		}
		this.method_52();
	}

	// Token: 0x06002876 RID: 10358 RVA: 0x000EFAB4 File Offset: 0x000EDCB4
	private void method_38()
	{
		this.method_5(null);
		this.enum3_0 = Class37.Enum3.Move;
		this.gstruct182_2 = this.method_29();
		this.dictionary_1.Clear();
		foreach (Class49 @class in this.list_1)
		{
			this.dictionary_1[@class] = @class.method_20(Class37.WindowWidth, 480f);
		}
	}

	// Token: 0x06002877 RID: 10359 RVA: 0x000EFB44 File Offset: 0x000EDD44
	private void method_39()
	{
		GStruct84 gstruct84_ = this.gstruct84_1 - this.gstruct84_0;
		this.list_5.Clear();
		this.list_6.Clear();
		if (this.bool_5 && !GClass1595.bool_1)
		{
			gstruct84_ = this.method_40(this.gstruct182_2, gstruct84_);
		}
		float windowWidth = Class37.WindowWidth;
		foreach (KeyValuePair<Class49, GStruct84> keyValuePair in this.dictionary_1)
		{
			keyValuePair.Key.gstruct84_1 = keyValuePair.Value + gstruct84_ - Class49.smethod_9(keyValuePair.Key.enum4_1, windowWidth, 480f);
		}
		if (!this.bool_10)
		{
			this.enum3_0 = Class37.Enum3.None;
			this.list_5.Clear();
			this.list_6.Clear();
			foreach (Class49 @class in this.list_1)
			{
				if (!@class.bool_2)
				{
					Class37.smethod_21(@class);
				}
			}
		}
	}

	// Token: 0x06002878 RID: 10360 RVA: 0x000EFC84 File Offset: 0x000EDE84
	private GStruct84 method_40(GStruct182 gstruct182_3, GStruct84 gstruct84_2)
	{
		List<float> list = new List<float>
		{
			0f,
			Class37.WindowWidth / 2f,
			Class37.WindowWidth
		};
		List<float> list2 = new List<float>
		{
			0f,
			240f,
			480f
		};
		foreach (Class49 @class in Class45.list_0)
		{
			if (Class37.smethod_8(@class) && !this.list_1.Contains(@class) && !(@class.string_0 == "frame"))
			{
				GStruct182 gstruct = @class.method_25();
				list.Add(gstruct.X);
				list.Add(gstruct.X + gstruct.Width / 2f);
				list.Add(gstruct.X + gstruct.Width);
				list2.Add(gstruct.Y);
				list2.Add(gstruct.Y + gstruct.Height / 2f);
				list2.Add(gstruct.Y + gstruct.Height);
			}
		}
		float[] float_ = new float[]
		{
			gstruct182_3.X + gstruct84_2.X,
			gstruct182_3.X + gstruct182_3.Width / 2f + gstruct84_2.X,
			gstruct182_3.X + gstruct182_3.Width + gstruct84_2.X
		};
		float[] float_2 = new float[]
		{
			gstruct182_3.Y + gstruct84_2.Y,
			gstruct182_3.Y + gstruct182_3.Height / 2f + gstruct84_2.Y,
			gstruct182_3.Y + gstruct182_3.Height + gstruct84_2.Y
		};
		float item;
		float? num = Class37.smethod_16(float_, list, out item);
		float item2;
		float? num2 = Class37.smethod_16(float_2, list2, out item2);
		if (num != null)
		{
			gstruct84_2.X += num.Value;
			this.list_5.Add(item);
		}
		if (num2 != null)
		{
			gstruct84_2.Y += num2.Value;
			this.list_6.Add(item2);
		}
		return gstruct84_2;
	}

	// Token: 0x06002879 RID: 10361 RVA: 0x000EFEE0 File Offset: 0x000EE0E0
	private static float? smethod_16(float[] float_14, List<float> list_10, out float float_15)
	{
		float? result = null;
		float_15 = 0f;
		foreach (float num in float_14)
		{
			foreach (float num2 in list_10)
			{
				float value = num2 - num;
				if (Math.Abs(value) <= 5f && (result == null || Math.Abs(value) < Math.Abs(result.Value)))
				{
					result = new float?(value);
					float_15 = num2;
				}
			}
		}
		return result;
	}

	// Token: 0x0600287A RID: 10362 RVA: 0x000EFF8C File Offset: 0x000EE18C
	private void method_41()
	{
		GStruct182 gstruct = new GStruct182(Math.Min(this.gstruct84_0.X, this.gstruct84_1.X), Math.Min(this.gstruct84_0.Y, this.gstruct84_1.Y), Math.Abs(this.gstruct84_1.X - this.gstruct84_0.X), Math.Abs(this.gstruct84_1.Y - this.gstruct84_0.Y));
		if (gstruct.Width > 2f || gstruct.Height > 2f)
		{
			this.Box("dragbox.fill", new GStruct84(gstruct.X, gstruct.Y), Class37.smethod_26(gstruct), new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 20), 0.85f, GEnum275.TopLeft, 0f, null);
			GStruct84[] array = new GStruct84[]
			{
				new GStruct84(gstruct.X, gstruct.Y),
				new GStruct84(gstruct.X + gstruct.Width, gstruct.Y),
				new GStruct84(gstruct.X + gstruct.Width, gstruct.Y + gstruct.Height),
				new GStruct84(gstruct.X, gstruct.Y + gstruct.Height)
			};
			for (int i = 0; i < 4; i++)
			{
				this.Line("dragbox.edge" + i.ToString(), array[i], array[(i + 1) % 4], 1f, GStruct88.White, 0.851f);
			}
			this.list_1.Clear();
			this.list_1.AddRange(this.list_4);
			foreach (Class49 @class in Class45.list_0)
			{
				if (Class37.smethod_8(@class) && !this.list_1.Contains(@class) && Class37.smethod_25(gstruct, Class37.Centre(@class.method_25())))
				{
					this.list_1.Add(@class);
				}
			}
		}
		if (!this.bool_10)
		{
			this.enum3_0 = Class37.Enum3.None;
			if (gstruct.Width <= 2f && gstruct.Height <= 2f && !this.bool_8)
			{
				this.list_1.Clear();
			}
		}
	}

	// Token: 0x0600287B RID: 10363 RVA: 0x000F0214 File Offset: 0x000EE414
	private void method_42(Class37.Enum3 enum3_1, int int_10, GStruct182 gstruct182_3)
	{
		this.method_5(null);
		this.enum3_0 = enum3_1;
		this.int_1 = int_10;
		this.gstruct84_0 = this.gstruct84_1;
		this.gstruct182_2 = this.method_29();
		this.float_11 = 0f;
		this.dictionary_1.Clear();
		this.dictionary_2.Clear();
		this.dictionary_3.Clear();
		this.dictionary_4.Clear();
		this.dictionary_5.Clear();
		float windowWidth = Class37.WindowWidth;
		foreach (Class49 @class in this.list_1)
		{
			this.dictionary_1[@class] = @class.method_20(windowWidth, 480f);
			this.dictionary_2[@class] = @class.float_0;
			this.dictionary_3[@class] = @class.float_1;
			if (enum3_1 == Class37.Enum3.Resize)
			{
				this.dictionary_4[@class] = new GStruct84(@class.method_6("width"), @class.method_6("height"));
				this.dictionary_5[@class] = @class.method_22(Class49.smethod_10(Class37.smethod_17(int_10), @class.NaturalBounds), windowWidth, 480f);
			}
		}
	}

	// Token: 0x0600287C RID: 10364 RVA: 0x0001F35C File Offset: 0x0001D55C
	private static int smethod_17(int int_10)
	{
		switch (int_10)
		{
		case 1:
			return 13;
		case 3:
			return 9;
		case 5:
			return 7;
		}
		return 11;
	}

	// Token: 0x0600287D RID: 10365 RVA: 0x000F036C File Offset: 0x000EE56C
	private void method_43()
	{
		GStruct84 gstruct = this.gstruct84_1 - this.gstruct84_0;
		int[] array = new int[]
		{
			-1,
			0,
			1,
			1,
			1,
			0,
			-1,
			-1
		};
		int[] array2 = new int[]
		{
			-1,
			-1,
			-1,
			0,
			1,
			1,
			1,
			0
		};
		float num = 1f + (float)array[this.int_1] * gstruct.X / Math.Max(1f, this.gstruct182_2.Width);
		float num2 = 1f + (float)array2[this.int_1] * gstruct.Y / Math.Max(1f, this.gstruct182_2.Height);
		float num3 = Math.Max(0.02f, (num + num2) / 2f);
		GStruct84 gstruct2 = GClass1595.bool_1 ? Class37.Centre(this.gstruct182_2) : Class37.smethod_13(this.gstruct182_2, (this.int_1 + 4) % 8);
		float windowWidth = Class37.WindowWidth;
		foreach (Class49 @class in this.list_1)
		{
			if (this.dictionary_1.ContainsKey(@class))
			{
				float num4 = Class37.smethod_19(this.dictionary_2[@class] * num3);
				float num5 = num4 / this.dictionary_2[@class];
				GStruct84 gstruct3 = gstruct2 + (this.dictionary_1[@class] - gstruct2) * num5;
				@class.float_0 = num4;
				@class.gstruct84_1 = gstruct3 - Class49.smethod_9(@class.enum4_1, windowWidth, 480f);
			}
		}
		if (!this.bool_10)
		{
			this.enum3_0 = Class37.Enum3.None;
		}
	}

	// Token: 0x0600287E RID: 10366 RVA: 0x000F0530 File Offset: 0x000EE730
	private void method_44()
	{
		GStruct84 gstruct = this.gstruct84_1 - this.gstruct84_0;
		bool flag = this.int_1 == 3 || this.int_1 == 7;
		float num = (this.int_1 == 3 || this.int_1 == 5) ? 1f : -1f;
		float windowWidth = Class37.WindowWidth;
		foreach (Class49 @class in this.list_1)
		{
			if (this.dictionary_4.ContainsKey(@class))
			{
				float num2 = Math.Max(0.01f, @class.float_0);
				GStruct84 gstruct2 = this.dictionary_4[@class];
				if (flag)
				{
					@class.method_9("width", Class50.smethod_3((float)Math.Round((double)Math.Max(1f, gstruct2.X + num * gstruct.X / num2))));
				}
				else
				{
					@class.method_9("height", Class50.smethod_3((float)Math.Round((double)Math.Max(1f, gstruct2.Y + num * gstruct.Y / num2))));
				}
				@class.method_17();
				GStruct84 gstruct3 = @class.method_22(Class49.smethod_10(Class37.smethod_17(this.int_1), @class.NaturalBounds), windowWidth, 480f);
				@class.gstruct84_1 += this.dictionary_5[@class] - gstruct3;
			}
		}
		if (!this.bool_10)
		{
			this.enum3_0 = Class37.Enum3.None;
		}
	}

	// Token: 0x0600287F RID: 10367 RVA: 0x000F06E4 File Offset: 0x000EE8E4
	private void method_45()
	{
		GStruct84 gstruct = Class37.Centre(this.gstruct182_2);
		double num = Math.Atan2((double)(this.gstruct84_0.Y - gstruct.Y), (double)(this.gstruct84_0.X - gstruct.X));
		float num2 = (float)((Math.Atan2((double)(this.gstruct84_1.Y - gstruct.Y), (double)(this.gstruct84_1.X - gstruct.X)) - num) * 180.0 / 3.141592653589793);
		num2 = Class49.smethod_15(num2);
		num2 = (GClass1595.bool_2 ? ((float)Math.Round((double)(num2 / 15f)) * 15f) : ((float)Math.Round((double)num2)));
		this.float_11 = num2;
		this.method_46(num2, gstruct);
		string text = num2.ToString("0", GClass1187.numberFormatInfo_0) + "°" + (GClass1595.bool_2 ? " (snapped)" : string.Empty);
		GStruct84 gstruct2 = this.method_65(text, 8f, false);
		this.Box("rotation.back", this.gstruct84_1 + new GStruct84(10f, 10f), gstruct2 + new GStruct84(6f, 3f), new GStruct88(12, 13, 18, 230), 0.86f, GEnum275.TopLeft, 0f, null);
		this.Text("rotation.text", text, 8f, this.gstruct84_1 + new GStruct84(13f, 11.5f + gstruct2.Y / 2f), GStruct88.White, 0.861f, GEnum275.CentreLeft, null, false, 0f);
		if (!this.bool_10)
		{
			this.enum3_0 = Class37.Enum3.None;
		}
	}

	// Token: 0x06002880 RID: 10368 RVA: 0x000F08AC File Offset: 0x000EEAAC
	private void method_46(float float_14, GStruct84 gstruct84_2)
	{
		float windowWidth = Class37.WindowWidth;
		bool flag = this.list_1.Count == 1;
		foreach (Class49 @class in this.list_1)
		{
			if (this.dictionary_3.ContainsKey(@class))
			{
				@class.float_1 = Class49.smethod_15(this.dictionary_3[@class] + float_14);
				if (!flag)
				{
					GStruct84 gstruct = gstruct84_2 + Class37.smethod_18(this.dictionary_1[@class] - gstruct84_2, float_14);
					@class.gstruct84_1 = gstruct - Class49.smethod_9(@class.enum4_1, windowWidth, 480f);
				}
			}
		}
	}

	// Token: 0x06002881 RID: 10369 RVA: 0x000E2DD8 File Offset: 0x000E0FD8
	private static GStruct84 smethod_18(GStruct84 gstruct84_2, float float_14)
	{
		double num = (double)float_14 * 3.141592653589793 / 180.0;
		float num2 = (float)Math.Cos(num);
		float num3 = (float)Math.Sin(num);
		return new GStruct84(gstruct84_2.X * num2 - gstruct84_2.Y * num3, gstruct84_2.X * num3 + gstruct84_2.Y * num2);
	}

	// Token: 0x06002882 RID: 10370 RVA: 0x0001F386 File Offset: 0x0001D586
	private static float smethod_19(float float_14)
	{
		return Math.Max(0.05f, Math.Min(10f, (float)Math.Round((double)float_14, 3)));
	}

	// Token: 0x06002883 RID: 10371 RVA: 0x0001F3A5 File Offset: 0x0001D5A5
	private void method_47(Class49 class49_3)
	{
		this.class49_2 = class49_3;
		this.enum3_0 = Class37.Enum3.Place;
		this.list_1.Clear();
		this.list_1.Add(class49_3);
	}

	// Token: 0x06002884 RID: 10372 RVA: 0x000F0978 File Offset: 0x000EEB78
	private void method_48()
	{
		if (this.class49_2 == null)
		{
			this.enum3_0 = Class37.Enum3.None;
			return;
		}
		Class37.smethod_20(this.class49_2, this.gstruct84_1);
		if (this.bool_10)
		{
			return;
		}
		this.enum3_0 = Class37.Enum3.None;
		if (Class37.smethod_25(this.gstruct182_0, this.gstruct84_1) && this.bool_4)
		{
			this.Undo();
			this.list_3.Clear();
			this.list_1.Clear();
		}
		else if (!this.class49_2.bool_2)
		{
			Class37.smethod_21(this.class49_2);
		}
		this.class49_2 = null;
	}

	// Token: 0x06002885 RID: 10373 RVA: 0x0001F3CC File Offset: 0x0001D5CC
	private static void smethod_20(Class49 class49_3, GStruct84 gstruct84_2)
	{
		class49_3.enum5_0 = Enum5.Centre;
		class49_3.gstruct84_1 = gstruct84_2 - Class49.smethod_9(class49_3.enum4_1, Class37.WindowWidth, 480f);
	}

	// Token: 0x06002886 RID: 10374 RVA: 0x000F0A10 File Offset: 0x000EEC10
	private static void smethod_21(Class49 class49_3)
	{
		float windowWidth = Class37.WindowWidth;
		GStruct84 gstruct = class49_3.method_20(windowWidth, 480f);
		int num = (gstruct.X < windowWidth / 3f) ? 0 : ((gstruct.X < windowWidth * 2f / 3f) ? 1 : 2);
		int num2 = (gstruct.Y < 160f) ? 0 : ((gstruct.Y < 320f) ? 1 : 2);
		int num3 = 6 + num2 * 3 + num;
		class49_3.method_27((Enum4)num3);
		GStruct84 gstruct2 = Class49.smethod_10(num3, class49_3.method_25());
		GStruct182 naturalBounds = class49_3.NaturalBounds;
		int enum5_ = num3;
		float num4 = float.MaxValue;
		for (int i = 6; i <= 14; i++)
		{
			float num5 = GStruct84.Distance(class49_3.method_22(Class49.smethod_10(i, naturalBounds), windowWidth, 480f), gstruct2);
			if (num5 < num4 - 0.01f)
			{
				num4 = num5;
				enum5_ = i;
			}
		}
		class49_3.method_26((Enum5)enum5_);
	}

	// Token: 0x06002887 RID: 10375 RVA: 0x000F0AFC File Offset: 0x000EECFC
	private void RotateBy(float float_14)
	{
		if (this.list_1.Count == 0)
		{
			return;
		}
		this.method_5(null);
		GStruct182 gstruct182_ = this.method_29();
		this.dictionary_3.Clear();
		this.dictionary_1.Clear();
		foreach (Class49 @class in this.list_1)
		{
			this.dictionary_3[@class] = @class.float_1;
			this.dictionary_1[@class] = @class.method_20(Class37.WindowWidth, 480f);
		}
		this.method_46(float_14, Class37.Centre(gstruct182_));
	}

	// Token: 0x06002888 RID: 10376 RVA: 0x000F0BB8 File Offset: 0x000EEDB8
	private void method_49(bool bool_20, bool bool_21)
	{
		if (this.list_1.Count == 0)
		{
			return;
		}
		this.method_5(null);
		float windowWidth = Class37.WindowWidth;
		GStruct84 gstruct = bool_21 ? new GStruct84(windowWidth / 2f, 240f) : Class37.Centre(this.method_29());
		foreach (Class49 @class in this.list_1)
		{
			GStruct84 gstruct2 = @class.method_20(windowWidth, 480f);
			gstruct2 = (bool_20 ? new GStruct84(2f * gstruct.X - gstruct2.X, gstruct2.Y) : new GStruct84(gstruct2.X, 2f * gstruct.Y - gstruct2.Y));
			if (bool_20)
			{
				@class.bool_3 = !@class.bool_3;
			}
			else
			{
				@class.bool_4 = !@class.bool_4;
			}
			@class.float_1 = Class49.smethod_15(-@class.float_1);
			@class.gstruct84_1 = gstruct2 - Class49.smethod_9(@class.enum4_1, windowWidth, 480f);
			if (bool_21 && !@class.bool_2)
			{
				Class37.smethod_21(@class);
			}
		}
	}

	// Token: 0x06002889 RID: 10377 RVA: 0x000F0D04 File Offset: 0x000EEF04
	private void method_50(float float_14, string string_6)
	{
		if (this.list_1.Count == 0)
		{
			return;
		}
		this.method_5(string_6);
		float windowWidth = Class37.WindowWidth;
		GStruct84 gstruct = Class37.Centre(this.method_29());
		bool flag = this.list_1.Count == 1;
		foreach (Class49 @class in this.list_1)
		{
			float num = Class37.smethod_19(@class.float_0 * float_14);
			float num2 = num / @class.float_0;
			@class.float_0 = num;
			if (!flag)
			{
				GStruct84 gstruct2 = gstruct + (@class.method_20(windowWidth, 480f) - gstruct) * num2;
				@class.gstruct84_1 = gstruct2 - Class49.smethod_9(@class.enum4_1, windowWidth, 480f);
			}
		}
	}

	// Token: 0x0600288A RID: 10378 RVA: 0x000F0DF4 File Offset: 0x000EEFF4
	private void method_51(GStruct84 gstruct84_2)
	{
		if (this.list_1.Count == 0)
		{
			return;
		}
		this.method_5("nudge");
		foreach (Class49 @class in this.list_1)
		{
			@class.gstruct84_1 += gstruct84_2;
		}
	}

	// Token: 0x0600288B RID: 10379 RVA: 0x000F0E6C File Offset: 0x000EF06C
	private void method_52()
	{
		if (this.list_1.Count == 0)
		{
			return;
		}
		this.method_5(null);
		Class34 components = this.Components;
		foreach (Class49 @class in this.list_1.ToArray())
		{
			if (@class.IsExtraInstance && components != null && components.method_5(@class))
			{
				components.method_4(@class);
				this.hashSet_0.Add(@class.string_0);
			}
			else
			{
				@class.bool_1 = false;
			}
		}
		this.list_1.Clear();
	}

	// Token: 0x0600288C RID: 10380 RVA: 0x000F0EF4 File Offset: 0x000EF0F4
	private void method_53()
	{
		this.list_1.Clear();
		foreach (Class49 @class in Class45.list_0)
		{
			if (Class37.smethod_8(@class) && !Class45.smethod_11(@class))
			{
				this.list_1.Add(@class);
			}
		}
	}

	// Token: 0x0600288D RID: 10381 RVA: 0x000F0F68 File Offset: 0x000EF168
	private void method_54()
	{
		if (this.list_1.Count == 0)
		{
			return;
		}
		this.method_5(null);
		Enum6 enum6_ = (this.list_1[0].enum6_0 + 1) % (Enum6)3;
		foreach (Class49 @class in this.list_1)
		{
			@class.enum6_0 = enum6_;
		}
		this.method_88("Without the interface: " + Class37.smethod_22(enum6_));
	}

	// Token: 0x0600288E RID: 10382 RVA: 0x0001F3F7 File Offset: 0x0001D5F7
	private static string smethod_22(Enum6 enum6_0)
	{
		if (enum6_0 == Enum6.Show)
		{
			return "always shown";
		}
		if (enum6_0 != Enum6.Hide)
		{
			return "as osu! does";
		}
		return "hidden with it";
	}

	// Token: 0x0600288F RID: 10383 RVA: 0x000F0FFC File Offset: 0x000EF1FC
	private static int smethod_23()
	{
		int num = 0;
		foreach (Class49 @class in Class45.list_0)
		{
			num = Math.Max(num, @class.int_0);
		}
		return num;
	}

	// Token: 0x06002890 RID: 10384 RVA: 0x000F1058 File Offset: 0x000EF258
	private static int smethod_24()
	{
		int num = 0;
		foreach (Class49 @class in Class45.list_0)
		{
			num = Math.Min(num, @class.int_0);
		}
		return num;
	}

	// Token: 0x06002891 RID: 10385 RVA: 0x000F10B4 File Offset: 0x000EF2B4
	private void method_55(bool bool_20)
	{
		if (this.list_1.Count == 0)
		{
			return;
		}
		this.method_5(null);
		List<Class49> list = new List<Class49>(this.list_1);
		list.Sort(delegate(Class49 class49_0, Class49 class49_1)
		{
			if (class49_0.int_0 == class49_1.int_0)
			{
				return Class45.list_0.IndexOf(class49_0).CompareTo(Class45.list_0.IndexOf(class49_1));
			}
			return class49_0.int_0.CompareTo(class49_1.int_0);
		});
		int num = bool_20 ? (Class37.smethod_23() + 1) : (Class37.smethod_24() - list.Count);
		for (int i = 0; i < list.Count; i++)
		{
			list[i].int_0 = num + i;
		}
		Class45.smethod_14();
	}

	// Token: 0x06002892 RID: 10386 RVA: 0x000F1148 File Offset: 0x000EF348
	private int method_56(Predicate<Class49> predicate_0)
	{
		int count = this.list_1.FindAll(predicate_0).Count;
		if (count == 0)
		{
			return 0;
		}
		if (count != this.list_1.Count)
		{
			return 2;
		}
		return 1;
	}

	// Token: 0x06002893 RID: 10387 RVA: 0x000F1180 File Offset: 0x000EF380
	private List<Class37.Class41> method_57()
	{
		bool flag = this.list_1.Count > 0;
		List<Class37.Class41> list = new List<Class37.Class41>();
		list.Add(new Class37.Class41
		{
			string_0 = "Anchor",
			func_0 = new Func<List<Class37.Class41>>(this.method_59),
			bool_0 = flag
		});
		Class37.Class41 @class = new Class37.Class41();
		@class.string_0 = "Origin";
		@class.func_0 = new Func<List<Class37.Class41>>(this.method_60);
		bool flag2;
		if (flag)
		{
			flag2 = (this.method_56((Class49 class49_0) => !class49_0.bool_2) != 1);
		}
		else
		{
			flag2 = false;
		}
		@class.bool_0 = flag2;
		list.Add(@class);
		list.Add(Class37.Class41.Separator);
		list.Add(new Class37.Class41
		{
			string_0 = "Reset position",
			bool_0 = flag,
			action_0 = delegate()
			{
				this.method_58(delegate(Class49 class49_0)
				{
					class49_0.gstruct84_1 = GStruct84.Zero;
				});
			}
		});
		list.Add(new Class37.Class41
		{
			string_0 = "Reset rotation",
			bool_0 = flag,
			action_0 = delegate()
			{
				this.method_58(delegate(Class49 class49_0)
				{
					class49_0.float_1 = 0f;
				});
			}
		});
		list.Add(new Class37.Class41
		{
			string_0 = "Reset scale",
			bool_0 = flag,
			action_0 = delegate()
			{
				this.method_58(delegate(Class49 class49_0)
				{
					class49_0.float_0 = 1f;
					class49_0.bool_3 = false;
					class49_0.bool_4 = false;
				});
			}
		});
		list.Add(new Class37.Class41
		{
			string_0 = "Reset to osu!'s place and look",
			bool_0 = flag,
			action_0 = delegate()
			{
				this.method_58(delegate(Class49 class49_0)
				{
					bool flag3 = class49_0.bool_1;
					class49_0.method_1();
					class49_0.bool_1 = flag3;
				});
				Class45.smethod_14();
			}
		});
		list.Add(Class37.Class41.Separator);
		list.Add(new Class37.Class41
		{
			string_0 = "Bring to front",
			bool_0 = flag,
			action_0 = delegate()
			{
				this.method_55(true);
			}
		});
		list.Add(new Class37.Class41
		{
			string_0 = "Send to back",
			bool_0 = flag,
			action_0 = delegate()
			{
				this.method_55(false);
			}
		});
		list.Add(Class37.Class41.Separator);
		list.Add(new Class37.Class41
		{
			string_0 = "Without the interface",
			string_1 = "I",
			func_0 = new Func<List<Class37.Class41>>(this.method_61),
			bool_0 = flag
		});
		list.Add(Class37.Class41.Separator);
		list.Add(new Class37.Class41
		{
			string_0 = "Cut",
			string_1 = "Ctrl+X",
			action_0 = new Action(this.Cut),
			bool_0 = flag
		});
		list.Add(new Class37.Class41
		{
			string_0 = "Copy",
			string_1 = "Ctrl+C",
			action_0 = new Action(this.Copy),
			bool_0 = flag
		});
		list.Add(new Class37.Class41
		{
			string_0 = "Paste",
			string_1 = "Ctrl+V",
			action_0 = new Action(this.Paste),
			bool_0 = (Class37.list_0.Count > 0)
		});
		list.Add(new Class37.Class41
		{
			string_0 = "Clone",
			string_1 = "Ctrl+D",
			action_0 = new Action(this.Clone),
			bool_0 = flag
		});
		list.Add(Class37.Class41.Separator);
		list.Add(new Class37.Class41
		{
			string_0 = "Delete",
			string_1 = "Del",
			action_0 = new Action(this.method_52),
			bool_0 = flag,
			bool_1 = true
		});
		return list;
	}

	// Token: 0x06002894 RID: 10388 RVA: 0x000F14F0 File Offset: 0x000EF6F0
	private void method_58(Action<Class49> action_1)
	{
		this.method_5(null);
		foreach (Class49 obj in this.list_1)
		{
			action_1(obj);
		}
	}

	// Token: 0x06002895 RID: 10389 RVA: 0x000F154C File Offset: 0x000EF74C
	private List<Class37.Class41> method_59()
	{
		List<Class37.Class41> list = new List<Class37.Class41>();
		Class37.Class41 @class = new Class37.Class41();
		@class.string_0 = "Closest";
		@class.int_0 = this.method_56((Class49 class49_0) => !class49_0.bool_2);
		@class.action_0 = delegate()
		{
			this.method_58(delegate(Class49 class49_0)
			{
				class49_0.bool_2 = false;
				Class37.smethod_21(class49_0);
			});
		};
		list.Add(@class);
		list.Add(Class37.Class41.Separator);
		List<Class37.Class41> list2 = list;
		for (int i = 0; i < 9; i++)
		{
			Enum4 anchor = Enum4.TopLeft + i;
			list2.Add(new Class37.Class41
			{
				string_0 = Class37.string_2[i],
				int_0 = this.method_56((Class49 class49_0) => class49_0.bool_2 && class49_0.enum4_1 == anchor),
				action_0 = delegate()
				{
					this.method_58(delegate(Class49 class49_0)
					{
						class49_0.bool_2 = true;
						class49_0.method_27(anchor);
					});
				}
			});
		}
		return list2;
	}

	// Token: 0x06002896 RID: 10390 RVA: 0x000F1624 File Offset: 0x000EF824
	private List<Class37.Class41> method_60()
	{
		List<Class37.Class41> list = new List<Class37.Class41>();
		Class37.Class41 @class = new Class37.Class41();
		@class.string_0 = "osu!'s own point";
		@class.int_0 = this.method_56((Class49 class49_0) => class49_0.enum5_0 == Enum5.Default);
		@class.action_0 = delegate()
		{
			this.method_58(delegate(Class49 class49_0)
			{
				class49_0.method_26(Enum5.Default);
			});
		};
		list.Add(@class);
		list.Add(Class37.Class41.Separator);
		List<Class37.Class41> list2 = list;
		for (int i = 0; i < 9; i++)
		{
			Enum5 origin = Enum5.TopLeft + i;
			list2.Add(new Class37.Class41
			{
				string_0 = Class37.string_2[i],
				int_0 = this.method_56((Class49 class49_0) => class49_0.enum5_0 == origin),
				action_0 = delegate()
				{
					this.method_58(delegate(Class49 class49_0)
					{
						class49_0.method_26(origin);
					});
				}
			});
		}
		return list2;
	}

	// Token: 0x06002897 RID: 10391 RVA: 0x000F16FC File Offset: 0x000EF8FC
	private List<Class37.Class41> method_61()
	{
		List<Class37.Class41> list = new List<Class37.Class41>();
		string[] array = new string[]
		{
			"As osu! does it",
			"Always shown",
			"Hidden with it"
		};
		for (int i = 0; i < 3; i++)
		{
			Enum6 mode = (Enum6)i;
			list.Add(new Class37.Class41
			{
				string_0 = array[i],
				int_0 = this.method_56((Class49 class49_0) => class49_0.enum6_0 == mode),
				action_0 = delegate()
				{
					this.method_58(delegate(Class49 class49_0)
					{
						class49_0.enum6_0 = mode;
					});
				}
			});
		}
		return list;
	}

	// Token: 0x06002898 RID: 10392 RVA: 0x000F1790 File Offset: 0x000EF990
	private void method_62()
	{
		this.gstruct84_1 = GClass1340.smethod_20() * GClass1187.gclass1433_0.method_7();
		this.bool_10 = (GClass1340.smethod_1() == GEnum103.Pressed);
		bool flag = GClass1340.smethod_3() == GEnum103.Pressed;
		bool flag2 = GClass1340.smethod_5() == GEnum103.Pressed;
		this.bool_11 = (this.bool_10 && !this.bool_15);
		this.bool_12 = (!this.bool_10 && this.bool_15);
		this.bool_13 = (flag && !this.bool_16);
		this.bool_14 = (flag2 && !this.bool_17);
		this.bool_15 = this.bool_10;
		this.bool_16 = flag;
		this.bool_17 = flag2;
		this.int_8 = this.int_7;
		this.int_7 = 0;
		this.bool_18 = false;
		this.string_4 = null;
		this.list_7 = new List<Class37.Class40>();
	}

	// Token: 0x06002899 RID: 10393 RVA: 0x000F1878 File Offset: 0x000EFA78
	private void method_63()
	{
		foreach (GClass1360 gclass in this.dictionary_6.Values)
		{
			if (!this.hashSet_1.Contains(gclass))
			{
				gclass.float_3 = 0f;
			}
		}
		foreach (GClass1367 gclass2 in this.dictionary_7.Values)
		{
			if (!this.hashSet_1.Contains(gclass2))
			{
				gclass2.float_3 = 0f;
			}
		}
		this.hashSet_1.Clear();
		this.method_91();
		if (this.bool_9)
		{
			this.gclass1405_0.method_12();
			this.bool_9 = false;
		}
		if (this.bool_12)
		{
			this.string_3 = null;
		}
		this.bool_19 = (this.method_68(this.gstruct84_1) || this.class49_0 != null);
		this.list_8 = this.list_7;
	}

	// Token: 0x0600289A RID: 10394 RVA: 0x000F19A4 File Offset: 0x000EFBA4
	private GClass1360 Box(string string_6, GStruct84 gstruct84_2, GStruct84 gstruct84_3, GStruct88 gstruct88_10, float float_14, GEnum275 genum275_0 = GEnum275.TopLeft, float float_15 = 0f, GStruct182? nullable_0 = null)
	{
		GClass1360 gclass;
		if (!this.dictionary_6.TryGetValue(string_6, out gclass))
		{
			gclass = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, genum275_0, (GEnum263)0, gstruct84_2, float_14, true, GStruct88.White, null);
			gclass.float_2 = 1.6f;
			this.gclass1405_0.method_11(gclass);
			this.dictionary_6[string_6] = gclass;
		}
		if (gclass.genum275_0 != genum275_0)
		{
			gclass.genum275_0 = genum275_0;
			gclass.UpdateOriginOffset();
		}
		if (gclass.float_0 != float_14)
		{
			gclass.float_0 = float_14;
			this.bool_9 = true;
		}
		gclass.gstruct84_1 = gstruct84_2;
		gclass.gstruct84_2 = gstruct84_3;
		gclass.float_1 = float_15;
		gclass.gstruct88_0 = new GStruct88(gstruct88_10.R, gstruct88_10.G, gstruct88_10.B);
		gclass.float_3 = (float)gstruct88_10.A / 255f;
		gclass.method_5(nullable_0);
		this.hashSet_1.Add(gclass);
		return gclass;
	}

	// Token: 0x0600289B RID: 10395 RVA: 0x000F1A90 File Offset: 0x000EFC90
	private void Line(string string_6, GStruct84 gstruct84_2, GStruct84 gstruct84_3, float float_14, GStruct88 gstruct88_10, float float_15)
	{
		GStruct84 gstruct = gstruct84_3 - gstruct84_2;
		float num = gstruct.Length();
		this.Box(string_6, (gstruct84_2 + gstruct84_3) / 2f, new GStruct84(num, float_14), gstruct88_10, float_15, GEnum275.Centre, (float)Math.Atan2((double)gstruct.Y, (double)gstruct.X), null);
	}

	// Token: 0x0600289C RID: 10396 RVA: 0x000F1AF0 File Offset: 0x000EFCF0
	private GClass1367 Text(string string_6, string string_7, float float_14, GStruct84 gstruct84_2, GStruct88 gstruct88_10, float float_15, GEnum275 genum275_0 = GEnum275.CentreLeft, GStruct182? nullable_0 = null, bool bool_20 = false, float float_16 = 0f)
	{
		GClass1367 gclass;
		if (!this.dictionary_7.TryGetValue(string_6, out gclass))
		{
			gclass = ((float_16 > 0f) ? new GClass1367(string_7, float_14, gstruct84_2, new GStruct84(float_16, 0f), float_15, true, GStruct88.White, true) : new GClass1367(string_7, float_14, gstruct84_2, float_15, true, GStruct88.White));
			gclass.genum275_0 = genum275_0;
			this.gclass1405_0.method_11(gclass);
			this.dictionary_7[string_6] = gclass;
		}
		gclass.SetText(string.IsNullOrEmpty(string_7) ? " " : string_7);
		gclass.method_65(float_14);
		gclass.method_53(bool_20);
		if (gclass.genum275_0 != genum275_0)
		{
			gclass.genum275_0 = genum275_0;
			gclass.UpdateOriginOffset();
		}
		if (gclass.float_0 != float_15)
		{
			gclass.float_0 = float_15;
			this.bool_9 = true;
		}
		gclass.gstruct84_1 = gstruct84_2;
		gclass.gstruct88_0 = new GStruct88(gstruct88_10.R, gstruct88_10.G, gstruct88_10.B);
		gclass.float_3 = (float)gstruct88_10.A / 255f;
		gclass.method_5(nullable_0);
		this.hashSet_1.Add(gclass);
		return gclass;
	}

	// Token: 0x0600289D RID: 10397 RVA: 0x000F1C14 File Offset: 0x000EFE14
	private GClass1367 method_64(string string_6, GEnum265 genum265_0, float float_14, GStruct84 gstruct84_2, GStruct88 gstruct88_10, float float_15, GStruct182? nullable_0 = null)
	{
		GClass1367 gclass = this.Text(string_6, ((char)genum265_0).ToString(), float_14, gstruct84_2, gstruct88_10, float_15, GEnum275.Centre, nullable_0, false, 0f);
		gclass.method_66((GEnum272)3);
		return gclass;
	}

	// Token: 0x0600289E RID: 10398 RVA: 0x000F1C4C File Offset: 0x000EFE4C
	private GStruct84 method_65(string string_6, float float_14, bool bool_20 = false)
	{
		string key = string.Concat(new string[]
		{
			float_14.ToString(),
			"|",
			bool_20.ToString(),
			"|",
			string_6
		});
		GStruct84 textSize;
		if (this.dictionary_8.TryGetValue(key, out textSize))
		{
			return textSize;
		}
		if (this.gclass1367_0 == null)
		{
			this.gclass1367_0 = new GClass1367(string.Empty, float_14, GStruct84.Zero, 0f, false, GStruct88.White);
			this.gclass1367_0.method_62(false);
		}
		this.gclass1367_0.method_65(float_14);
		this.gclass1367_0.method_53(bool_20);
		this.gclass1367_0.SetText(string.IsNullOrEmpty(string_6) ? " " : string_6);
		textSize = this.gclass1367_0.GetTextSize();
		this.dictionary_8[key] = textSize;
		return textSize;
	}

	// Token: 0x0600289F RID: 10399 RVA: 0x000F1D24 File Offset: 0x000EFF24
	private static bool smethod_25(GStruct182 gstruct182_3, GStruct84 gstruct84_2)
	{
		return gstruct84_2.X >= gstruct182_3.X && gstruct84_2.X <= gstruct182_3.X + gstruct182_3.Width && gstruct84_2.Y >= gstruct182_3.Y && gstruct84_2.Y <= gstruct182_3.Y + gstruct182_3.Height;
	}

	// Token: 0x060028A0 RID: 10400 RVA: 0x0001F412 File Offset: 0x0001D612
	private void method_66(GStruct182 gstruct182_3, int int_10)
	{
		this.list_7.Add(new Class37.Class40
		{
			gstruct182_0 = gstruct182_3,
			int_0 = int_10
		});
	}

	// Token: 0x060028A1 RID: 10401 RVA: 0x000F1D7C File Offset: 0x000EFF7C
	private bool method_67(GStruct84 gstruct84_2, int int_10)
	{
		foreach (Class37.Class40 @class in this.list_8)
		{
			if (@class.int_0 > int_10 && Class37.smethod_25(@class.gstruct182_0, gstruct84_2))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060028A2 RID: 10402 RVA: 0x000F1DE8 File Offset: 0x000EFFE8
	private bool method_68(GStruct84 gstruct84_2)
	{
		using (List<Class37.Class40>.Enumerator enumerator = this.list_7.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (Class37.smethod_25(enumerator.Current.gstruct182_0, gstruct84_2))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x060028A3 RID: 10403 RVA: 0x0001F432 File Offset: 0x0001D632
	private bool method_69(GStruct182 gstruct182_3, int int_10)
	{
		return Class37.smethod_25(gstruct182_3, this.gstruct84_1) && !this.method_67(this.gstruct84_1, int_10) && (this.string_3 == null || !this.bool_10);
	}

	// Token: 0x060028A4 RID: 10404 RVA: 0x000F1E48 File Offset: 0x000F0048
	private bool method_70(string string_6, GStruct182 gstruct182_3, int int_10)
	{
		bool flag;
		if ((flag = (Class37.smethod_25(gstruct182_3, this.gstruct84_1) && !this.method_67(this.gstruct84_1, int_10))) && this.bool_11 && !this.bool_18)
		{
			this.string_3 = string_6;
			this.bool_18 = true;
		}
		return this.string_3 == string_6 && this.bool_12 && flag;
	}

	// Token: 0x060028A5 RID: 10405 RVA: 0x0001F466 File Offset: 0x0001D666
	private bool method_71(string string_6)
	{
		return this.string_3 == string_6 && this.bool_10;
	}

	// Token: 0x060028A6 RID: 10406 RVA: 0x0001F47E File Offset: 0x0001D67E
	private bool method_72(object object_0, EventArgs eventArgs_0)
	{
		return this.method_74(1);
	}

	// Token: 0x060028A7 RID: 10407 RVA: 0x0001F487 File Offset: 0x0001D687
	private bool method_73(object object_0, EventArgs eventArgs_0)
	{
		return this.method_74(-1);
	}

	// Token: 0x060028A8 RID: 10408 RVA: 0x0001F490 File Offset: 0x0001D690
	private bool method_74(int int_10)
	{
		if (!this.bool_2 && this.bool_19)
		{
			this.int_7 += int_10;
			return true;
		}
		return false;
	}

	// Token: 0x060028A9 RID: 10409 RVA: 0x000F1EB4 File Offset: 0x000F00B4
	private void method_75()
	{
		string[] array = new string[]
		{
			"File",
			"Edit",
			"View"
		};
		Func<List<Class37.Class41>>[] array2 = new Func<List<Class37.Class41>>[]
		{
			new Func<List<Class37.Class41>>(this.method_76),
			new Func<List<Class37.Class41>>(this.method_77),
			new Func<List<Class37.Class41>>(this.method_78)
		};
		float num = 0f;
		float num2 = 0f;
		foreach (string string_ in array)
		{
			num2 += this.method_65(string_, 9f, false).X + 14f;
		}
		string text = "HUD layout editor" + (this.HasUnsavedChanges ? "  • unsaved" : string.Empty);
		num2 += this.method_65(text, 8f, false).X + 16f;
		GStruct182 gstruct182_ = new GStruct182(0f, 0f, num2, 14f);
		this.Box("menubar", GStruct84.Zero, new GStruct84(num2, 14f), Class37.gstruct88_2, 0.93f, GEnum275.TopLeft, 0f, null);
		this.method_66(gstruct182_, 2);
		bool flag = this.list_9.Count > 0 && this.list_9[0].string_0.StartsWith("bar:", StringComparison.Ordinal);
		for (int j = 0; j < array.Length; j++)
		{
			float num3 = this.method_65(array[j], 9f, false).X + 14f;
			GStruct182 gstruct182_2 = new GStruct182(num, 0f, num3, 14f);
			string text2 = "bar:" + array[j];
			bool flag2 = this.list_9.Count > 0 && this.list_9[0].string_0 == text2;
			bool flag3 = this.method_69(gstruct182_2, 2);
			if (flag2 || flag3)
			{
				this.Box("menubar.item" + j.ToString(), new GStruct84(num, 0f), new GStruct84(num3, 14f), flag2 ? Class37.gstruct88_4 : Class37.gstruct88_3, 0.931f, GEnum275.TopLeft, 0f, null);
			}
			this.Text("menubar.label" + j.ToString(), array[j], 9f, new GStruct84(num + num3 / 2f, 7f), GStruct88.White, 0.932f, GEnum275.Centre, null, false, 0f);
			if (this.method_70(text2, gstruct182_2, 2))
			{
				if (flag2)
				{
					this.list_9.Clear();
				}
				else
				{
					this.method_80(text2, new GStruct84(num, 14f), array2[j], 0f);
				}
			}
			else if (flag3 && flag && !flag2)
			{
				this.method_80(text2, new GStruct84(num, 14f), array2[j], 0f);
			}
			num += num3;
		}
		this.Text("menubar.title", text, 8f, new GStruct84(num + 8f, 7f), this.HasUnsavedChanges ? Class37.gstruct88_5 : Class37.gstruct88_8, 0.932f, GEnum275.CentreLeft, null, false, 0f);
	}

	// Token: 0x060028AA RID: 10410 RVA: 0x000F220C File Offset: 0x000F040C
	private List<Class37.Class41> method_76()
	{
		return new List<Class37.Class41>
		{
			new Class37.Class41
			{
				string_0 = "Save",
				string_1 = "Ctrl+S",
				action_0 = new Action(this.Save)
			},
			new Class37.Class41
			{
				string_0 = "Save and exit",
				string_1 = "Esc",
				action_0 = new Action(this.method_7)
			},
			Class37.Class41.Separator,
			new Class37.Class41
			{
				string_0 = "Revert to default...",
				bool_1 = true,
				action_0 = delegate()
				{
					this.method_83("Revert to default?", "Every element goes back to where osu! puts it, with its settings, and the extra copies are deleted. Undo can bring them back until you leave.", "Revert", new Action(this.method_9), true);
				}
			},
			Class37.Class41.Separator,
			new Class37.Class41
			{
				string_0 = "Exit without saving",
				string_1 = "Shift+Esc",
				action_0 = new Action(this.method_8)
			}
		};
	}

	// Token: 0x060028AB RID: 10411 RVA: 0x000F22FC File Offset: 0x000F04FC
	private List<Class37.Class41> method_77()
	{
		bool flag = this.list_1.Count > 0;
		return new List<Class37.Class41>
		{
			new Class37.Class41
			{
				string_0 = "Undo",
				string_1 = "Ctrl+Z",
				action_0 = new Action(this.Undo),
				bool_0 = (this.list_2.Count > 0)
			},
			new Class37.Class41
			{
				string_0 = "Redo",
				string_1 = "Ctrl+Y",
				action_0 = new Action(this.Redo),
				bool_0 = (this.list_3.Count > 0)
			},
			Class37.Class41.Separator,
			new Class37.Class41
			{
				string_0 = "Cut",
				string_1 = "Ctrl+X",
				action_0 = new Action(this.Cut),
				bool_0 = flag
			},
			new Class37.Class41
			{
				string_0 = "Copy",
				string_1 = "Ctrl+C",
				action_0 = new Action(this.Copy),
				bool_0 = flag
			},
			new Class37.Class41
			{
				string_0 = "Paste",
				string_1 = "Ctrl+V",
				action_0 = new Action(this.Paste),
				bool_0 = (Class37.list_0.Count > 0)
			},
			new Class37.Class41
			{
				string_0 = "Clone",
				string_1 = "Ctrl+D",
				action_0 = new Action(this.Clone),
				bool_0 = flag
			},
			Class37.Class41.Separator,
			new Class37.Class41
			{
				string_0 = "Select all",
				string_1 = "Ctrl+A",
				action_0 = new Action(this.method_53)
			},
			new Class37.Class41
			{
				string_0 = "Delete",
				string_1 = "Del",
				action_0 = new Action(this.method_52),
				bool_0 = flag,
				bool_1 = true
			}
		};
	}

	// Token: 0x060028AC RID: 10412 RVA: 0x000F252C File Offset: 0x000F072C
	private List<Class37.Class41> method_78()
	{
		return new List<Class37.Class41>
		{
			new Class37.Class41
			{
				string_0 = "Show sidebars",
				string_1 = "Tab",
				int_0 = ((this.bool_4 > false) ? 1 : 0),
				action_0 = delegate()
				{
					this.bool_4 = !this.bool_4;
				}
			},
			new Class37.Class41
			{
				string_0 = "Snap to the screen and elements",
				string_1 = "Alt: off",
				int_0 = ((this.bool_5 > false) ? 1 : 0),
				action_0 = delegate()
				{
					this.bool_5 = !this.bool_5;
				}
			},
			Class37.Class41.Separator,
			new Class37.Class41
			{
				string_0 = "Keyboard shortcuts...",
				action_0 = new Action(this.method_79)
			}
		};
	}

	// Token: 0x060028AD RID: 10413 RVA: 0x0001F4B3 File Offset: 0x0001D6B3
	private void method_79()
	{
		this.method_83("Keyboard shortcuts", "Click: select (Ctrl: add or take away). Drag: move, or select with a box. Click a selected element again: the one under it. Ctrl+A: select all. Arrows: move (Shift: by 10). +/- or the wheel: scale. Ctrl+, and Ctrl+.: turn a quarter. Ctrl+H, Ctrl+J: flip across the screen. Del: delete. Right click: anchor, origin and more. I: what happens without the interface. Ctrl+Z/Y: undo/redo. Ctrl+X/C/V/D: cut, copy, paste, clone. Ctrl+S: save. Esc: save and exit (Shift+Esc: without saving). Tab: hide the sidebars. Space: pause the map.", null, null, false);
	}

	// Token: 0x060028AE RID: 10414 RVA: 0x0001F4C8 File Offset: 0x0001D6C8
	private void method_80(string string_6, GStruct84 gstruct84_2, Func<List<Class37.Class41>> func_0, float float_14 = 0f)
	{
		this.list_9.Clear();
		this.list_9.Add(new Class37.Class42
		{
			string_0 = string_6,
			gstruct84_0 = gstruct84_2,
			func_0 = func_0,
			float_0 = float_14
		});
	}

	// Token: 0x060028AF RID: 10415 RVA: 0x000F25F8 File Offset: 0x000F07F8
	private void method_81()
	{
		if (this.list_9.Count == 0)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < this.list_9.Count; i++)
		{
			Class37.Class42 @class = this.list_9[i];
			List<Class37.Class41> list = @class.func_0();
			float num = 0f;
			float num2 = 0f;
			float num3 = 4f;
			foreach (Class37.Class41 class2 in list)
			{
				if (class2.bool_2)
				{
					num3 += 5f;
				}
				else
				{
					num = Math.Max(num, this.method_65(class2.string_0, 8.5f, false).X);
					if (class2.string_1 != null)
					{
						num2 = Math.Max(num2, this.method_65(class2.string_1, 7.5f, false).X);
					}
					num3 += 13f;
				}
			}
			float num4 = Math.Max(@class.float_0, num + ((num2 > 0f) ? (num2 + 16f) : 0f) + 34f);
			float num5 = Math.Min(num3, 472f);
			GStruct84 gstruct = @class.gstruct84_0;
			gstruct.X = Math.Max(2f, Math.Min(Class37.WindowWidth - num4 - 2f, gstruct.X));
			gstruct.Y = Math.Max(2f, Math.Min(480f - num5 - 2f, gstruct.Y));
			GStruct182 gstruct2 = new GStruct182(gstruct.X, gstruct.Y, num4, num5);
			@class.gstruct182_0 = gstruct2;
			if (Class37.smethod_25(gstruct2, this.gstruct84_1) && this.int_8 != 0 && num3 > num5)
			{
				@class.float_1 = Math.Max(0f, Math.Min(num3 - num5, @class.float_1 - (float)this.int_8 * 13f * 2f));
				this.int_8 = 0;
			}
			float num6 = 0.95f + (float)i * 0.005f;
			string str = "popup" + i.ToString() + ".";
			this.Box(str + "back", gstruct, Class37.smethod_26(gstruct2), Class37.gstruct88_1, num6, GEnum275.TopLeft, 0f, null);
			this.Box(str + "edge", gstruct, new GStruct84(num4, 1f), new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 30), num6 + 0.0001f, GEnum275.TopLeft, 0f, null);
			this.method_66(gstruct2, 3);
			if (Class37.smethod_25(gstruct2, this.gstruct84_1))
			{
				flag = true;
			}
			float num7 = gstruct.Y + 2f - @class.float_1;
			for (int j = 0; j < list.Count; j++)
			{
				Class37.Class41 class3 = list[j];
				if (class3.bool_2)
				{
					this.Box(str + "sep" + j.ToString(), new GStruct84(gstruct.X + 6f, num7 + 2f), new GStruct84(num4 - 12f, 1f), new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 25), num6 + 0.0002f, GEnum275.TopLeft, 0f, new GStruct182?(gstruct2));
					num7 += 5f;
				}
				else
				{
					object obj = Class37.smethod_25(new GStruct182(gstruct.X, num7, num4, 13f), this.gstruct84_1) && Class37.smethod_25(gstruct2, this.gstruct84_1);
					bool flag2 = class3.func_0 != null && this.list_9.Count > i + 1 && this.list_9[i + 1].string_0 == @class.string_0 + "/" + j.ToString();
					object obj2 = obj;
					if ((obj2 | flag2) != null && class3.bool_0)
					{
						this.Box(str + "hover" + j.ToString(), new GStruct84(gstruct.X + 1f, num7), new GStruct84(num4 - 2f, 13f), Class37.gstruct88_4, num6 + 0.0002f, GEnum275.TopLeft, 0f, new GStruct182?(gstruct2));
					}
					GStruct88 gstruct88_ = (!class3.bool_0) ? new GStruct88(110, 112, 125) : (class3.bool_1 ? Class37.gstruct88_9 : GStruct88.White);
					if (class3.int_0 != 0)
					{
						this.method_64(str + "state" + j.ToString(), (class3.int_0 == 1) ? GEnum265.check : GEnum265.minus, 7f, new GStruct84(gstruct.X + 9f, num7 + 6.5f), Class37.gstruct88_5, num6 + 0.0003f, new GStruct182?(gstruct2));
					}
					this.Text(str + "label" + j.ToString(), class3.string_0, 8.5f, new GStruct84(gstruct.X + 17f, num7 + 6.5f), gstruct88_, num6 + 0.0003f, GEnum275.CentreLeft, new GStruct182?(gstruct2), false, 0f);
					if (class3.string_1 != null)
					{
						this.Text(str + "shortcut" + j.ToString(), class3.string_1, 7.5f, new GStruct84(gstruct.X + num4 - 8f, num7 + 6.5f), Class37.gstruct88_8, num6 + 0.0003f, GEnum275.CentreRight, new GStruct182?(gstruct2), false, 0f);
					}
					object obj3;
					object obj4;
					if (class3.func_0 != null)
					{
						this.method_64(str + "arrow" + j.ToString(), GEnum265.chevron_right, 6f, new GStruct84(gstruct.X + num4 - 8f, num7 + 6.5f), gstruct88_, num6 + 0.0003f, new GStruct182?(gstruct2));
						obj3 = obj2;
						obj4 = obj2;
						if (obj2 != null)
						{
							goto IL_610;
						}
						goto IL_6F5;
					}
					else
					{
						obj3 = obj2;
						obj4 = obj2;
						if (obj2 != null)
						{
							goto IL_610;
						}
						goto IL_6F5;
					}
					IL_735:
					object obj5;
					if (obj5 == null || !class3.bool_0 || class3.func_0 != null || !this.bool_12 || !(this.string_3 == str + j.ToString()))
					{
						num7 += 13f;
						goto IL_779;
					}
					this.list_9.Clear();
					Action action = class3.action_0;
					if (action == null)
					{
						return;
					}
					action();
					return;
					IL_6F5:
					if ((obj5 = obj3) == null)
					{
						goto IL_735;
					}
					IL_6F8:
					if (class3.bool_0 && class3.func_0 == null && this.bool_11 && !this.bool_18)
					{
						this.bool_18 = true;
						this.string_3 = str + j.ToString();
						goto IL_735;
					}
					goto IL_735;
					IL_610:
					if (!class3.bool_0)
					{
						goto IL_6F5;
					}
					if (this.list_9.Count > i + 1 && this.list_9[i + 1].string_0 != @class.string_0 + "/" + j.ToString())
					{
						this.list_9.RemoveRange(i + 1, this.list_9.Count - i - 1);
					}
					if (class3.func_0 == null || this.list_9.Count != i + 1)
					{
						goto IL_6F5;
					}
					this.list_9.Add(new Class37.Class42
					{
						string_0 = @class.string_0 + "/" + j.ToString(),
						gstruct84_0 = new GStruct84(gstruct.X + num4 - 2f, num7 - 2f),
						func_0 = class3.func_0
					});
					if ((obj5 = obj4) != null)
					{
						goto IL_6F8;
					}
					goto IL_735;
				}
				IL_779:;
			}
		}
		if ((this.bool_11 || this.bool_13) && !flag && !this.method_67(this.gstruct84_1, 3) && (!Class37.smethod_25(new GStruct182(0f, 0f, Class37.WindowWidth, 14f), this.gstruct84_1) || !this.method_82(this.gstruct84_1, 2)))
		{
			this.list_9.Clear();
			if (this.bool_11)
			{
				this.bool_18 = true;
			}
		}
	}

	// Token: 0x060028B0 RID: 10416 RVA: 0x000F2E48 File Offset: 0x000F1048
	private bool method_82(GStruct84 gstruct84_2, int int_10)
	{
		foreach (Class37.Class40 @class in this.list_8)
		{
			if (@class.int_0 == int_10 && Class37.smethod_25(@class.gstruct182_0, gstruct84_2))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060028B1 RID: 10417 RVA: 0x0001F502 File Offset: 0x0001D702
	private void method_83(string string_6, string string_7, string string_8, Action action_1, bool bool_20 = false)
	{
		this.list_9.Clear();
		this.class43_0 = new Class37.Class43
		{
			string_0 = string_6,
			string_1 = string_7,
			string_2 = string_8,
			action_0 = action_1,
			bool_0 = bool_20
		};
	}

	// Token: 0x060028B2 RID: 10418 RVA: 0x000F2EB4 File Offset: 0x000F10B4
	private void method_84()
	{
		if (this.class43_0 == null)
		{
			return;
		}
		GStruct182 gstruct182_ = new GStruct182(0f, 0f, Class37.WindowWidth, 480f);
		this.Box("dialog.dim", GStruct84.Zero, new GStruct84(Class37.WindowWidth, 480f), new GStruct88(0, 0, 0, 120), 0.98f, GEnum275.TopLeft, 0f, null);
		this.method_66(gstruct182_, 4);
		GClass1367 gclass = this.Text("dialog.body", this.class43_0.string_1, 8.5f, GStruct84.Zero, Class37.gstruct88_8, 0.98300004f, GEnum275.TopLeft, null, false, 256f);
		float y = gclass.GetTextSize().Y;
		float num = 52f + y;
		GStruct84 gstruct = new GStruct84((Class37.WindowWidth - 280f) / 2f, (480f - num) / 2f);
		this.Box("dialog.back", gstruct, new GStruct84(280f, num), Class37.gstruct88_1, 0.981f, GEnum275.TopLeft, 0f, null);
		this.Box("dialog.edge", gstruct, new GStruct84(280f, 2f), this.class43_0.bool_0 ? Class37.gstruct88_9 : Class37.gstruct88_5, 0.982f, GEnum275.TopLeft, 0f, null);
		this.Text("dialog.title", this.class43_0.string_0, 11f, gstruct + new GStruct84(12f, 13f), GStruct88.White, 0.98300004f, GEnum275.CentreLeft, null, true, 0f);
		gclass.gstruct84_1 = gstruct + new GStruct84(12f, 24f);
		float num2 = gstruct.Y + num - 20f;
		if (this.class43_0.string_2 == null || !this.method_85("dialog.confirm", this.class43_0.string_2, new GStruct182(gstruct.X + 280f - 152f, num2, 70f, 14f), this.class43_0.bool_0 ? Class37.gstruct88_9 : new GStruct88(80, 140, 60)))
		{
			if (this.method_85("dialog.cancel", (this.class43_0.string_2 != null) ? "Cancel" : "OK", new GStruct182(gstruct.X + 280f - 78f, num2, 66f, 14f), Class37.gstruct88_3))
			{
				this.class43_0 = null;
			}
			return;
		}
		Action action = this.class43_0.action_0;
		this.class43_0 = null;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x060028B3 RID: 10419 RVA: 0x000F3170 File Offset: 0x000F1370
	private bool method_85(string string_6, string string_7, GStruct182 gstruct182_3, GStruct88 gstruct88_10)
	{
		bool flag = Class37.smethod_25(gstruct182_3, this.gstruct84_1);
		this.Box(string_6, new GStruct84(gstruct182_3.X, gstruct182_3.Y), Class37.smethod_26(gstruct182_3), flag ? Class37.smethod_27(gstruct88_10) : gstruct88_10, 0.984f, GEnum275.TopLeft, 0f, null);
		this.Text(string_6 + ".label", string_7, 8.5f, new GStruct84(gstruct182_3.X + gstruct182_3.Width / 2f, gstruct182_3.Y + gstruct182_3.Height / 2f), GStruct88.White, 0.985f, GEnum275.Centre, null, false, 0f);
		if (flag && this.bool_11 && !this.bool_18)
		{
			this.bool_18 = true;
			this.string_3 = string_6;
		}
		return flag && this.bool_12 && this.string_3 == string_6;
	}

	// Token: 0x060028B4 RID: 10420 RVA: 0x0001F53F File Offset: 0x0001D73F
	private void method_86(string string_6)
	{
		if (!string.IsNullOrEmpty(string_6) && !this.bool_10)
		{
			this.string_4 = string_6;
		}
	}

	// Token: 0x060028B5 RID: 10421 RVA: 0x000F3264 File Offset: 0x000F1464
	private void method_87()
	{
		if (this.string_4 != null && this.class43_0 == null)
		{
			GClass1367 gclass = this.Text("tooltip.text", this.string_4, 8f, GStruct84.Zero, GStruct88.White, 0.976f, GEnum275.TopLeft, null, false, 180f);
			GStruct84 textSize = gclass.GetTextSize();
			GStruct84 gstruct = this.gstruct84_1 + new GStruct84(12f, 14f);
			gstruct.X = Math.Min(gstruct.X, Class37.WindowWidth - textSize.X - 10f);
			gstruct.Y = Math.Min(gstruct.Y, 480f - textSize.Y - 8f);
			gclass.gstruct84_1 = gstruct + new GStruct84(4f, 3f);
			this.Box("tooltip.back", gstruct, textSize + new GStruct84(8f, 6f), new GStruct88(12, 13, 18, 240), 0.975f, GEnum275.TopLeft, 0f, null);
			return;
		}
	}

	// Token: 0x060028B6 RID: 10422 RVA: 0x0001F558 File Offset: 0x0001D758
	private void method_88(string string_6)
	{
		this.string_5 = string_6;
		this.int_9 = GClass1187.int_2;
	}

	// Token: 0x060028B7 RID: 10423 RVA: 0x000F3388 File Offset: 0x000F1588
	private void method_89()
	{
		if (this.string_5 == null)
		{
			return;
		}
		int num = GClass1187.int_2 - this.int_9;
		if (num > 2000)
		{
			this.string_5 = null;
			return;
		}
		float num2 = (num < 1600) ? 1f : (1f - (float)(num - 1600) / 400f);
		GStruct84 gstruct = this.method_65(this.string_5, 9f, false) + new GStruct84(20f, 10f);
		GStruct84 gstruct84_ = new GStruct84((Class37.WindowWidth - gstruct.X) / 2f, 420f);
		this.Box("toast.back", gstruct84_, gstruct, new GStruct88(24, 26, 36, (byte)(230f * num2)), 0.995f, GEnum275.TopLeft, 0f, null);
		this.Box("toast.edge", gstruct84_, new GStruct84(gstruct.X, 1.5f), new GStruct88(Class37.gstruct88_5.R, Class37.gstruct88_5.G, Class37.gstruct88_5.B, (byte)(255f * num2)), 0.996f, GEnum275.TopLeft, 0f, null);
		this.Text("toast.text", this.string_5, 9f, gstruct84_ + gstruct / 2f, new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)(255f * num2)), 0.997f, GEnum275.Centre, null, false, 0f);
	}

	// Token: 0x060028B8 RID: 10424 RVA: 0x0001F56C File Offset: 0x0001D76C
	private static GStruct84 smethod_26(GStruct182 gstruct182_3)
	{
		return new GStruct84(gstruct182_3.Width, gstruct182_3.Height);
	}

	// Token: 0x060028B9 RID: 10425 RVA: 0x000F3514 File Offset: 0x000F1714
	private static GStruct88 smethod_27(GStruct88 gstruct88_10)
	{
		return new GStruct88((byte)Math.Min(255, (int)(gstruct88_10.R + 28)), (byte)Math.Min(255, (int)(gstruct88_10.G + 28)), (byte)Math.Min(255, (int)(gstruct88_10.B + 28)), gstruct88_10.A);
	}

	// Token: 0x060028BA RID: 10426 RVA: 0x000F3568 File Offset: 0x000F1768
	private void method_90(string string_6, string string_7, GStruct84 gstruct84_2, float float_14, GStruct182? nullable_0, Action<string> action_1, int int_10)
	{
		Class37.Class44 @class;
		if (!this.dictionary_9.TryGetValue(string_6, out @class))
		{
			@class = new Class37.Class44
			{
				gclass1414_0 = new GClass1414(string_7 ?? string.Empty, 8.5f, gstruct84_2, float_14, 0.915f, false),
				gstruct84_0 = gstruct84_2,
				string_0 = (string_7 ?? string.Empty)
			};
			@class.gclass1414_0.int_0 = int_10;
			@class.gclass1414_0.bool_5 = true;
			Class37.Class44 captured = @class;
			@class.gclass1414_0.method_3(delegate(GClass1414 gclass1414_0, bool bool_0)
			{
				string text = gclass1414_0.GetText() ?? string.Empty;
				if (text != captured.string_0)
				{
					captured.string_0 = text;
					Action<string> action = captured.action_0;
					if (action == null)
					{
						return;
					}
					action(text);
				}
			});
			this.gclass1405_0.method_13<GClass1360>(@class.gclass1414_0.list_0);
			this.dictionary_9[string_6] = @class;
		}
		@class.action_0 = action_1;
		@class.bool_0 = true;
		if (gstruct84_2 != @class.gstruct84_0)
		{
			GStruct84 gstruct = gstruct84_2 - @class.gstruct84_0;
			foreach (GClass1360 gclass in @class.gclass1414_0.list_0)
			{
				gclass.gstruct84_1 += gstruct;
			}
			@class.gstruct84_0 = gstruct84_2;
		}
		foreach (GClass1360 gclass2 in @class.gclass1414_0.list_0)
		{
			gclass2.method_5(nullable_0);
		}
		if (!@class.gclass1414_0.method_0() && (string_7 ?? string.Empty) != (@class.gclass1414_0.GetText() ?? string.Empty))
		{
			@class.string_0 = (string_7 ?? string.Empty);
			@class.gclass1414_0.SetText(@class.string_0);
		}
	}

	// Token: 0x060028BB RID: 10427 RVA: 0x000F3748 File Offset: 0x000F1948
	private void method_91()
	{
		List<string> list = null;
		foreach (KeyValuePair<string, Class37.Class44> keyValuePair in this.dictionary_9)
		{
			if (!keyValuePair.Value.bool_0)
			{
				(list = (list ?? new List<string>())).Add(keyValuePair.Key);
			}
			keyValuePair.Value.bool_0 = false;
		}
		if (list == null)
		{
			return;
		}
		foreach (string string_ in list)
		{
			this.method_92(string_);
		}
	}

	// Token: 0x060028BC RID: 10428 RVA: 0x000F3810 File Offset: 0x000F1A10
	private void method_92(string string_6)
	{
		Class37.Class44 @class = this.dictionary_9[string_6];
		this.dictionary_9.Remove(string_6);
		if (@class.gclass1414_0.method_0())
		{
			@class.gclass1414_0.method_17(true);
		}
		foreach (GClass1360 gclass1357_ in @class.gclass1414_0.list_0)
		{
			this.gclass1405_0.Remove(gclass1357_);
		}
		@class.gclass1414_0.Dispose();
	}

	// Token: 0x060028BD RID: 10429 RVA: 0x000F38AC File Offset: 0x000F1AAC
	private bool method_93()
	{
		using (Dictionary<string, Class37.Class44>.ValueCollection.Enumerator enumerator = this.dictionary_9.Values.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.gclass1414_0.method_0())
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x060028BE RID: 10430 RVA: 0x000F3910 File Offset: 0x000F1B10
	private void method_94()
	{
		foreach (Class37.Class44 @class in this.dictionary_9.Values)
		{
			if (@class.gclass1414_0.method_0())
			{
				@class.gclass1414_0.method_17(true);
			}
		}
	}

	// Token: 0x060028BF RID: 10431 RVA: 0x000F397C File Offset: 0x000F1B7C
	private void method_95()
	{
		foreach (string string_ in new List<string>(this.dictionary_9.Keys))
		{
			this.method_92(string_);
		}
	}

	// Token: 0x04001CEB RID: 7403
	private static bool bool_0;

	// Token: 0x04001CEC RID: 7404
	private static bool bool_1;

	// Token: 0x04001CED RID: 7405
	private static Class37 class37_0;

	// Token: 0x04001CEE RID: 7406
	private static readonly List<Class37.Class38> list_0 = new List<Class37.Class38>();

	// Token: 0x04001CEF RID: 7407
	private readonly GClass567 gclass567_0;

	// Token: 0x04001CF0 RID: 7408
	private readonly Action action_0;

	// Token: 0x04001CF1 RID: 7409
	private readonly GClass1405 gclass1405_0;

	// Token: 0x04001CF2 RID: 7410
	private readonly List<Class49> list_1 = new List<Class49>();

	// Token: 0x04001CF3 RID: 7411
	private readonly List<Dictionary<string, Class37.Class38>> list_2 = new List<Dictionary<string, Class37.Class38>>();

	// Token: 0x04001CF4 RID: 7412
	private readonly List<Dictionary<string, Class37.Class38>> list_3 = new List<Dictionary<string, Class37.Class38>>();

	// Token: 0x04001CF5 RID: 7413
	private readonly HashSet<string> hashSet_0 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	// Token: 0x04001CF6 RID: 7414
	private Dictionary<string, Class37.Class38> dictionary_0;

	// Token: 0x04001CF7 RID: 7415
	private int int_0 = int.MinValue;

	// Token: 0x04001CF8 RID: 7416
	private string string_0;

	// Token: 0x04001CF9 RID: 7417
	private bool bool_2;

	// Token: 0x04001CFA RID: 7418
	private bool bool_3;

	// Token: 0x04001CFB RID: 7419
	private bool bool_4 = true;

	// Token: 0x04001CFC RID: 7420
	private bool bool_5 = true;

	// Token: 0x04001CFD RID: 7421
	private GEnum163 genum163_0;

	// Token: 0x04001CFE RID: 7422
	private GEnum198 genum198_0;

	// Token: 0x04001CFF RID: 7423
	private const float float_0 = 160f;

	// Token: 0x04001D00 RID: 7424
	private const float float_1 = 178f;

	// Token: 0x04001D01 RID: 7425
	private const float float_2 = 13f;

	// Token: 0x04001D02 RID: 7426
	private static readonly GStruct88[] gstruct88_0 = new GStruct88[]
	{
		new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue),
		new GStruct88(200, 200, 200),
		new GStruct88(128, 128, 128),
		new GStruct88(32, 32, 32),
		new GStruct88(byte.MaxValue, 68, 68),
		new GStruct88(byte.MaxValue, 136, 51),
		new GStruct88(byte.MaxValue, 204, 51),
		new GStruct88(170, 238, 68),
		new GStruct88(68, 204, 102),
		new GStruct88(51, 204, 170),
		new GStruct88(68, 221, byte.MaxValue),
		new GStruct88(102, 170, byte.MaxValue),
		new GStruct88(51, 102, byte.MaxValue),
		new GStruct88(153, 102, byte.MaxValue),
		new GStruct88(byte.MaxValue, 102, 170),
		new GStruct88(238, 68, 221)
	};

	// Token: 0x04001D03 RID: 7427
	private GStruct182 gstruct182_0;

	// Token: 0x04001D04 RID: 7428
	private GStruct182 gstruct182_1;

	// Token: 0x04001D05 RID: 7429
	private float float_3;

	// Token: 0x04001D06 RID: 7430
	private float float_4;

	// Token: 0x04001D07 RID: 7431
	private float float_5;

	// Token: 0x04001D08 RID: 7432
	private float float_6 = 1f;

	// Token: 0x04001D09 RID: 7433
	private bool bool_6;

	// Token: 0x04001D0A RID: 7434
	private string string_1;

	// Token: 0x04001D0B RID: 7435
	private const float float_7 = 5f;

	// Token: 0x04001D0C RID: 7436
	private const float float_8 = 5f;

	// Token: 0x04001D0D RID: 7437
	private const float float_9 = 0.05f;

	// Token: 0x04001D0E RID: 7438
	private const float float_10 = 10f;

	// Token: 0x04001D0F RID: 7439
	private static readonly string[] string_2 = new string[]
	{
		"Top left",
		"Top centre",
		"Top right",
		"Centre left",
		"Centre",
		"Centre right",
		"Bottom left",
		"Bottom centre",
		"Bottom right"
	};

	// Token: 0x04001D10 RID: 7440
	private Class37.Enum3 enum3_0;

	// Token: 0x04001D11 RID: 7441
	private Class49 class49_0;

	// Token: 0x04001D12 RID: 7442
	private Class49 class49_1;

	// Token: 0x04001D13 RID: 7443
	private bool bool_7;

	// Token: 0x04001D14 RID: 7444
	private bool bool_8;

	// Token: 0x04001D15 RID: 7445
	private GStruct84 gstruct84_0;

	// Token: 0x04001D16 RID: 7446
	private GStruct182 gstruct182_2;

	// Token: 0x04001D17 RID: 7447
	private int int_1;

	// Token: 0x04001D18 RID: 7448
	private readonly Dictionary<Class49, GStruct84> dictionary_1 = new Dictionary<Class49, GStruct84>();

	// Token: 0x04001D19 RID: 7449
	private readonly Dictionary<Class49, float> dictionary_2 = new Dictionary<Class49, float>();

	// Token: 0x04001D1A RID: 7450
	private readonly Dictionary<Class49, float> dictionary_3 = new Dictionary<Class49, float>();

	// Token: 0x04001D1B RID: 7451
	private readonly Dictionary<Class49, GStruct84> dictionary_4 = new Dictionary<Class49, GStruct84>();

	// Token: 0x04001D1C RID: 7452
	private readonly Dictionary<Class49, GStruct84> dictionary_5 = new Dictionary<Class49, GStruct84>();

	// Token: 0x04001D1D RID: 7453
	private readonly List<Class49> list_4 = new List<Class49>();

	// Token: 0x04001D1E RID: 7454
	private readonly List<float> list_5 = new List<float>();

	// Token: 0x04001D1F RID: 7455
	private readonly List<float> list_6 = new List<float>();

	// Token: 0x04001D20 RID: 7456
	private Class49 class49_2;

	// Token: 0x04001D21 RID: 7457
	private float float_11;

	// Token: 0x04001D22 RID: 7458
	private const int int_2 = 0;

	// Token: 0x04001D23 RID: 7459
	private const int int_3 = 1;

	// Token: 0x04001D24 RID: 7460
	private const int int_4 = 2;

	// Token: 0x04001D25 RID: 7461
	private const int int_5 = 3;

	// Token: 0x04001D26 RID: 7462
	private const int int_6 = 4;

	// Token: 0x04001D27 RID: 7463
	private const float float_12 = 14f;

	// Token: 0x04001D28 RID: 7464
	private const float float_13 = 13f;

	// Token: 0x04001D29 RID: 7465
	private static readonly GStruct88 gstruct88_1 = new GStruct88(14, 14, 20, 225);

	// Token: 0x04001D2A RID: 7466
	private static readonly GStruct88 gstruct88_2 = new GStruct88(58, 62, 84, 240);

	// Token: 0x04001D2B RID: 7467
	private static readonly GStruct88 gstruct88_3 = new GStruct88(40, 42, 56);

	// Token: 0x04001D2C RID: 7468
	private static readonly GStruct88 gstruct88_4 = new GStruct88(58, 62, 84);

	// Token: 0x04001D2D RID: 7469
	private static readonly GStruct88 gstruct88_5 = new GStruct88(byte.MaxValue, 204, 51);

	// Token: 0x04001D2E RID: 7470
	private static readonly GStruct88 gstruct88_6 = new GStruct88(byte.MaxValue, 214, 102);

	// Token: 0x04001D2F RID: 7471
	private static readonly GStruct88 gstruct88_7 = new GStruct88(190, 190, 205);

	// Token: 0x04001D30 RID: 7472
	private static readonly GStruct88 gstruct88_8 = new GStruct88(150, 150, 160);

	// Token: 0x04001D31 RID: 7473
	private static readonly GStruct88 gstruct88_9 = new GStruct88(235, 90, 90);

	// Token: 0x04001D32 RID: 7474
	private readonly Dictionary<string, GClass1360> dictionary_6 = new Dictionary<string, GClass1360>();

	// Token: 0x04001D33 RID: 7475
	private readonly Dictionary<string, GClass1367> dictionary_7 = new Dictionary<string, GClass1367>();

	// Token: 0x04001D34 RID: 7476
	private readonly HashSet<GClass1357> hashSet_1 = new HashSet<GClass1357>();

	// Token: 0x04001D35 RID: 7477
	private readonly Dictionary<string, GStruct84> dictionary_8 = new Dictionary<string, GStruct84>();

	// Token: 0x04001D36 RID: 7478
	private List<Class37.Class40> list_7 = new List<Class37.Class40>();

	// Token: 0x04001D37 RID: 7479
	private List<Class37.Class40> list_8 = new List<Class37.Class40>();

	// Token: 0x04001D38 RID: 7480
	private readonly List<Class37.Class42> list_9 = new List<Class37.Class42>();

	// Token: 0x04001D39 RID: 7481
	private GClass1367 gclass1367_0;

	// Token: 0x04001D3A RID: 7482
	private Class37.Class43 class43_0;

	// Token: 0x04001D3B RID: 7483
	private bool bool_9;

	// Token: 0x04001D3C RID: 7484
	private GStruct84 gstruct84_1;

	// Token: 0x04001D3D RID: 7485
	private bool bool_10;

	// Token: 0x04001D3E RID: 7486
	private bool bool_11;

	// Token: 0x04001D3F RID: 7487
	private bool bool_12;

	// Token: 0x04001D40 RID: 7488
	private bool bool_13;

	// Token: 0x04001D41 RID: 7489
	private bool bool_14;

	// Token: 0x04001D42 RID: 7490
	private bool bool_15;

	// Token: 0x04001D43 RID: 7491
	private bool bool_16;

	// Token: 0x04001D44 RID: 7492
	private bool bool_17;

	// Token: 0x04001D45 RID: 7493
	private bool bool_18;

	// Token: 0x04001D46 RID: 7494
	private string string_3;

	// Token: 0x04001D47 RID: 7495
	private int int_7;

	// Token: 0x04001D48 RID: 7496
	private int int_8;

	// Token: 0x04001D49 RID: 7497
	private bool bool_19;

	// Token: 0x04001D4A RID: 7498
	private string string_4;

	// Token: 0x04001D4B RID: 7499
	private string string_5;

	// Token: 0x04001D4C RID: 7500
	private int int_9;

	// Token: 0x04001D4D RID: 7501
	private readonly Dictionary<string, Class37.Class44> dictionary_9 = new Dictionary<string, Class37.Class44>();

	// Token: 0x0200051D RID: 1309
	[Attribute2]
	private sealed class Class38
	{
		// Token: 0x060028CC RID: 10444 RVA: 0x000F3C90 File Offset: 0x000F1E90
		public static Class37.Class38 smethod_0(Class49 class49_0)
		{
			return new Class37.Class38
			{
				string_0 = class49_0.string_0,
				string_1 = class49_0.string_1,
				enum4_0 = class49_0.enum4_1,
				gstruct84_0 = class49_0.gstruct84_1,
				float_0 = class49_0.float_0,
				bool_0 = class49_0.bool_1,
				enum6_0 = class49_0.enum6_0,
				bool_1 = class49_0.bool_2,
				enum5_0 = class49_0.enum5_0,
				float_1 = class49_0.float_1,
				bool_2 = class49_0.bool_3,
				bool_3 = class49_0.bool_4,
				float_2 = class49_0.float_2,
				gstruct88_0 = class49_0.gstruct88_0,
				int_0 = class49_0.int_0,
				dictionary_0 = class49_0.method_10()
			};
		}

		// Token: 0x060028CD RID: 10445 RVA: 0x000F3D64 File Offset: 0x000F1F64
		public void method_0(Class49 class49_0)
		{
			class49_0.enum4_1 = this.enum4_0;
			class49_0.gstruct84_1 = this.gstruct84_0;
			class49_0.float_0 = this.float_0;
			class49_0.bool_1 = this.bool_0;
			class49_0.enum6_0 = this.enum6_0;
			class49_0.bool_2 = this.bool_1;
			class49_0.enum5_0 = this.enum5_0;
			class49_0.float_1 = this.float_1;
			class49_0.bool_3 = this.bool_2;
			class49_0.bool_4 = this.bool_3;
			class49_0.float_2 = this.float_2;
			class49_0.gstruct88_0 = this.gstruct88_0;
			class49_0.int_0 = this.int_0;
		}

		// Token: 0x060028CE RID: 10446 RVA: 0x000F3E10 File Offset: 0x000F2010
		public bool method_1(Class37.Class38 class38_0)
		{
			if (class38_0 != null && this.enum4_0 == class38_0.enum4_0 && !(this.gstruct84_0 != class38_0.gstruct84_0) && this.float_0 == class38_0.float_0 && this.bool_0 == class38_0.bool_0 && this.enum6_0 == class38_0.enum6_0 && this.bool_1 == class38_0.bool_1 && this.enum5_0 == class38_0.enum5_0 && this.float_1 == class38_0.float_1 && this.bool_2 == class38_0.bool_2 && this.bool_3 == class38_0.bool_3 && this.float_2 == class38_0.float_2 && !(this.gstruct88_0 != class38_0.gstruct88_0) && this.int_0 == class38_0.int_0)
			{
				if (this.dictionary_0.Count == class38_0.dictionary_0.Count)
				{
					foreach (KeyValuePair<string, string> keyValuePair in this.dictionary_0)
					{
						string a;
						if (!class38_0.dictionary_0.TryGetValue(keyValuePair.Key, out a) || a != keyValuePair.Value)
						{
							return false;
						}
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x04001D4E RID: 7502
		public string string_0;

		// Token: 0x04001D4F RID: 7503
		public string string_1;

		// Token: 0x04001D50 RID: 7504
		public Enum4 enum4_0;

		// Token: 0x04001D51 RID: 7505
		public GStruct84 gstruct84_0;

		// Token: 0x04001D52 RID: 7506
		public float float_0;

		// Token: 0x04001D53 RID: 7507
		public bool bool_0;

		// Token: 0x04001D54 RID: 7508
		public Enum6 enum6_0;

		// Token: 0x04001D55 RID: 7509
		public bool bool_1;

		// Token: 0x04001D56 RID: 7510
		public Enum5 enum5_0;

		// Token: 0x04001D57 RID: 7511
		public float float_1;

		// Token: 0x04001D58 RID: 7512
		public bool bool_2;

		// Token: 0x04001D59 RID: 7513
		public bool bool_3;

		// Token: 0x04001D5A RID: 7514
		public float float_2;

		// Token: 0x04001D5B RID: 7515
		public GStruct88 gstruct88_0;

		// Token: 0x04001D5C RID: 7516
		public int int_0;

		// Token: 0x04001D5D RID: 7517
		public Dictionary<string, string> dictionary_0;
	}

	// Token: 0x0200051E RID: 1310
	[Attribute2]
	private sealed class Class39
	{
		// Token: 0x04001D5E RID: 7518
		public string string_0;

		// Token: 0x04001D5F RID: 7519
		public string string_1;

		// Token: 0x04001D60 RID: 7520
		public string string_2;

		// Token: 0x04001D61 RID: 7521
		public string string_3;

		// Token: 0x04001D62 RID: 7522
		public bool bool_0;

		// Token: 0x04001D63 RID: 7523
		public bool bool_1;

		// Token: 0x04001D64 RID: 7524
		public Class49 class49_0;

		// Token: 0x04001D65 RID: 7525
		public Func<Class49> func_0;
	}

	// Token: 0x0200051F RID: 1311
	[Attribute2]
	private enum Enum3
	{
		// Token: 0x04001D67 RID: 7527
		None,
		// Token: 0x04001D68 RID: 7528
		Pending,
		// Token: 0x04001D69 RID: 7529
		Move,
		// Token: 0x04001D6A RID: 7530
		Box,
		// Token: 0x04001D6B RID: 7531
		Scale,
		// Token: 0x04001D6C RID: 7532
		Resize,
		// Token: 0x04001D6D RID: 7533
		Rotate,
		// Token: 0x04001D6E RID: 7534
		Place
	}

	// Token: 0x02000520 RID: 1312
	[Attribute2]
	private sealed class Class40
	{
		// Token: 0x04001D6F RID: 7535
		public GStruct182 gstruct182_0;

		// Token: 0x04001D70 RID: 7536
		public int int_0;
	}

	// Token: 0x02000521 RID: 1313
	[Attribute2]
	private sealed class Class41
	{
		// Token: 0x17000261 RID: 609
		// (get) Token: 0x060028D2 RID: 10450 RVA: 0x0001F6C6 File Offset: 0x0001D8C6
		public static Class37.Class41 Separator
		{
			get
			{
				return new Class37.Class41
				{
					bool_2 = true,
					bool_0 = false
				};
			}
		}

		// Token: 0x04001D71 RID: 7537
		public string string_0;

		// Token: 0x04001D72 RID: 7538
		public string string_1;

		// Token: 0x04001D73 RID: 7539
		public Action action_0;

		// Token: 0x04001D74 RID: 7540
		public bool bool_0 = true;

		// Token: 0x04001D75 RID: 7541
		public int int_0;

		// Token: 0x04001D76 RID: 7542
		public Func<List<Class37.Class41>> func_0;

		// Token: 0x04001D77 RID: 7543
		public bool bool_1;

		// Token: 0x04001D78 RID: 7544
		public bool bool_2;
	}

	// Token: 0x02000522 RID: 1314
	[Attribute2]
	private sealed class Class42
	{
		// Token: 0x04001D79 RID: 7545
		public string string_0;

		// Token: 0x04001D7A RID: 7546
		public GStruct84 gstruct84_0;

		// Token: 0x04001D7B RID: 7547
		public Func<List<Class37.Class41>> func_0;

		// Token: 0x04001D7C RID: 7548
		public float float_0;

		// Token: 0x04001D7D RID: 7549
		public float float_1;

		// Token: 0x04001D7E RID: 7550
		public GStruct182 gstruct182_0;
	}

	// Token: 0x02000523 RID: 1315
	[Attribute2]
	private sealed class Class43
	{
		// Token: 0x04001D7F RID: 7551
		public string string_0;

		// Token: 0x04001D80 RID: 7552
		public string string_1;

		// Token: 0x04001D81 RID: 7553
		public string string_2;

		// Token: 0x04001D82 RID: 7554
		public Action action_0;

		// Token: 0x04001D83 RID: 7555
		public bool bool_0;
	}

	// Token: 0x02000524 RID: 1316
	[Attribute2]
	private sealed class Class44
	{
		// Token: 0x04001D84 RID: 7556
		public GClass1414 gclass1414_0;

		// Token: 0x04001D85 RID: 7557
		public GStruct84 gstruct84_0;

		// Token: 0x04001D86 RID: 7558
		public Action<string> action_0;

		// Token: 0x04001D87 RID: 7559
		public bool bool_0;

		// Token: 0x04001D88 RID: 7560
		public string string_0;
	}
}
