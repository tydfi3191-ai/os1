using System;
using System.Collections.Generic;

// Token: 0x020005AF RID: 1455
public sealed class GClass765 : GClass764
{
	// Token: 0x06002D25 RID: 11557 RVA: 0x00118574 File Offset: 0x00116774
	protected override void _000E_2006_2002_2007_2005_2007_2005_2002_2006_2005_2006()
	{
		GClass765.GClass815 gclass = new GClass765.GClass815();
		GClass1095 gclass2 = this.gclass1094_0 as GClass1095;
		List<GClass1055> list = this.gclass1094_0.CloneHitObjectData();
		int num = (int)Math.Round((double)GClass1507.smethod_4().float_1);
		List<Dictionary<int, int>> list2 = new List<Dictionary<int, int>>(num);
		int[] array = new int[num];
		gclass.int_0 = new int[num];
		for (int i = 0; i < num; i++)
		{
			list2.Add(new Dictionary<int, int>());
		}
		for (int j = 0; j < list.Count; j++)
		{
			GClass765.GClass814 noteSnapCheck = new GClass765.GClass814();
			noteSnapCheck.gclass815_0 = gclass;
			noteSnapCheck.gclass1055_0 = list[j];
			noteSnapCheck.int_0 = gclass2.gclass1005_0.method_48(noteSnapCheck.gclass1055_0.gstruct84_0, false);
			if (GClass920.smethod_0(noteSnapCheck.gclass1055_0.int_0, false, 1.0))
			{
				int num2;
				if (GClass920.smethod_1(noteSnapCheck.gclass1055_0.int_0, out num2, false))
				{
					GClass789 item = new GClass790(noteSnapCheck.gclass1055_0, noteSnapCheck.gclass1055_0.int_0, new GDelegate79(noteSnapCheck.method_0), (GEnum137)0, string.Format("Rare snap divisor used (1/{0})", num2), 0);
					this.list_0.Add(item);
				}
				else
				{
					GClass789 item2 = new GClass790(noteSnapCheck.gclass1055_0, noteSnapCheck.gclass1055_0.int_0, () => GClass920.smethod_0(noteSnapCheck.gclass1055_0.int_0, false, 1.0), (GEnum137)1, GClass1311.smethod_0(GEnum116.AICompose_UnsnappedObject), 0);
					this.list_0.Add(item2);
				}
			}
			if (noteSnapCheck.gclass1055_0.HasObjectType(GEnum165.Hold))
			{
				if (noteSnapCheck.gclass1055_0.int_1 - noteSnapCheck.gclass1055_0.int_0 < 10)
				{
					this.list_0.Add(new GClass790(noteSnapCheck.gclass1055_0, noteSnapCheck.gclass1055_0.int_0, null, (GEnum137)2, GClass1311.smethod_0(GEnum116.AIComposeMania_HoldNoteTooShort), 0));
				}
				if (GClass920.smethod_0(noteSnapCheck.gclass1055_0.int_1, false, 1.0))
				{
					int num3;
					if (GClass920.smethod_1(noteSnapCheck.gclass1055_0.int_1, out num3, false))
					{
						GClass789 item3 = new GClass790(noteSnapCheck.gclass1055_0, noteSnapCheck.gclass1055_0.int_1, new GDelegate79(noteSnapCheck.method_1), (GEnum137)0, string.Format("Rare snap divisor used (1/{0})", num3), 0);
						this.list_0.Add(item3);
					}
					else
					{
						GClass789 item4 = new GClass790(noteSnapCheck.gclass1055_0, noteSnapCheck.gclass1055_0.int_1, new GDelegate79(noteSnapCheck.method_2), (GEnum137)1, GClass1311.smethod_0(GEnum116.AICompose_UnsnappedObjectEnd), 0);
						this.list_0.Add(item4);
					}
				}
			}
			if (noteSnapCheck.gclass1055_0.int_0 != noteSnapCheck.gclass815_0.int_0[noteSnapCheck.int_0] && noteSnapCheck.gclass815_0.int_0[noteSnapCheck.int_0] != 0 && noteSnapCheck.gclass1055_0.int_0 < noteSnapCheck.gclass815_0.int_0[noteSnapCheck.int_0] + 10)
			{
				this.list_0.Add(new GClass790(noteSnapCheck.gclass1055_0, noteSnapCheck.gclass1055_0.int_0, new GDelegate79(noteSnapCheck.method_3), (GEnum137)2, GClass1311.smethod_0(GEnum116.AICompose_ObjectsTooClose), -1));
			}
			int num4 = 1;
			for (int k = 0; k < num; k++)
			{
				if (array[k] >= noteSnapCheck.gclass1055_0.int_0)
				{
					num4++;
				}
			}
			if (noteSnapCheck.gclass1055_0.int_0 == noteSnapCheck.gclass1055_0.int_1)
			{
				array[noteSnapCheck.int_0] = noteSnapCheck.gclass1055_0.int_0;
			}
			else
			{
				array[noteSnapCheck.int_0] = noteSnapCheck.gclass1055_0.int_1 - 2;
			}
			if (num4 >= 7 && this.genum132_0 <= GEnum132.Insane)
			{
				GClass790 item5 = new GClass790(noteSnapCheck.gclass1055_0, noteSnapCheck.gclass1055_0.int_0, null, (GEnum137)2, GClass1311.smethod_0(GEnum116.AIComposeMania_TooManyNotes), 0);
				this.list_0.Add(item5);
			}
			if (!list2[noteSnapCheck.int_0].ContainsKey(noteSnapCheck.gclass1055_0.int_0) && !list2[noteSnapCheck.int_0].ContainsKey(noteSnapCheck.gclass1055_0.int_1))
			{
				bool flag = false;
				using (Dictionary<int, int>.Enumerator enumerator = list2[noteSnapCheck.int_0].GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<int, int> keyValuePair = enumerator.Current;
						if (keyValuePair.Key != keyValuePair.Value)
						{
							if (noteSnapCheck.gclass1055_0.int_0 <= keyValuePair.Key && noteSnapCheck.gclass1055_0.int_1 >= keyValuePair.Key)
							{
								flag = true;
								break;
							}
							if (noteSnapCheck.gclass1055_0.int_0 <= keyValuePair.Value && noteSnapCheck.gclass1055_0.int_1 >= keyValuePair.Value)
							{
								flag = true;
								break;
							}
							if (noteSnapCheck.gclass1055_0.int_0 >= keyValuePair.Key && noteSnapCheck.gclass1055_0.int_1 <= keyValuePair.Value)
							{
								flag = true;
								break;
							}
							if (noteSnapCheck.gclass1055_0.int_0 < keyValuePair.Key && noteSnapCheck.gclass1055_0.int_1 > keyValuePair.Value)
							{
								flag = true;
								break;
							}
						}
					}
					goto IL_779;
				}
				IL_682:
				GClass790 item6 = new GClass790(noteSnapCheck.gclass1055_0, noteSnapCheck.gclass1055_0.int_0, null, (GEnum137)2, GClass1311.smethod_0(GEnum116.AIComposeMania_OverlappingObject), 0);
				this.list_0.Add(item6);
				goto IL_76E;
				IL_779:
				if (flag)
				{
					goto IL_682;
				}
				list2[noteSnapCheck.int_0][noteSnapCheck.gclass1055_0.int_0] = noteSnapCheck.gclass1055_0.int_1;
				noteSnapCheck.gclass815_0.int_0[noteSnapCheck.int_0] = noteSnapCheck.gclass1055_0.int_0;
			}
			else
			{
				GClass790 item7 = new GClass790(noteSnapCheck.gclass1055_0, noteSnapCheck.gclass1055_0.int_0, null, (GEnum137)2, GClass1311.smethod_0(GEnum116.AIComposeMania_StackedObjects), 0);
				this.list_0.Add(item7);
			}
			IL_76E:;
		}
	}

	// Token: 0x020005B0 RID: 1456
	public sealed class GClass814
	{
		// Token: 0x06002D27 RID: 11559 RVA: 0x00118D24 File Offset: 0x00116F24
		internal bool method_0()
		{
			int num;
			return !GClass920.smethod_1(this.gclass1055_0.int_0, out num, false);
		}

		// Token: 0x06002D28 RID: 11560 RVA: 0x00118D48 File Offset: 0x00116F48
		internal bool method_1()
		{
			int num;
			return !GClass920.smethod_1(this.gclass1055_0.int_1, out num, false);
		}

		// Token: 0x06002D29 RID: 11561 RVA: 0x0002267D File Offset: 0x0002087D
		internal bool method_2()
		{
			return GClass920.smethod_0(this.gclass1055_0.int_1, false, 1.0);
		}

		// Token: 0x06002D2A RID: 11562 RVA: 0x00022699 File Offset: 0x00020899
		internal bool method_3()
		{
			return Math.Abs(this.gclass815_0.int_0[this.int_0] - this.gclass1055_0.int_0) > 10;
		}

		// Token: 0x04002130 RID: 8496
		public GClass1055 gclass1055_0;

		// Token: 0x04002131 RID: 8497
		public int int_0;

		// Token: 0x04002132 RID: 8498
		public GClass765.GClass815 gclass815_0;
	}

	// Token: 0x020005B1 RID: 1457
	public sealed class GClass815
	{
		// Token: 0x04002133 RID: 8499
		public int[] int_0;
	}
}
