using System;
using System.Data;
using System.Runtime.InteropServices;

// Token: 0x020000F6 RID: 246
[ComVisible(false)]
[GAttribute18(1)]
[GAttribute17(0)]
public sealed class GClass486 : GClass470
{
	// Token: 0x06000876 RID: 2166 RVA: 0x000509C4 File Offset: 0x0004EBC4
	public override void WriteJson(GClass92 gclass92_0, [GAttribute17(2)] object object_0, GClass102 gclass102_0)
	{
		if (object_0 == null)
		{
			gclass92_0.WriteNull();
			return;
		}
		DataSet dataSet = (DataSet)object_0;
		GClass54 gclass = gclass102_0.Method1759() as GClass54;
		GClass480 gclass2 = new GClass480();
		gclass92_0.WriteStartObject();
		foreach (object obj in dataSet.Tables)
		{
			DataTable dataTable = (DataTable)obj;
			gclass92_0.WritePropertyName((gclass != null) ? gclass.GetResolvedPropertyName(dataTable.TableName) : dataTable.TableName);
			gclass2.WriteJson(gclass92_0, dataTable, gclass102_0);
		}
		gclass92_0.WriteEndObject();
	}

	// Token: 0x06000877 RID: 2167 RVA: 0x00050A70 File Offset: 0x0004EC70
	[return: GAttribute17(2)]
	public override object ReadJson(GClass86 gclass86_0, Type type_0, [GAttribute17(2)] object object_0, GClass102 gclass102_0)
	{
		if (gclass86_0.GetTokenType() == GEnum108.Null)
		{
			return null;
		}
		DataSet dataSet = (type_0 == typeof(DataSet)) ? new DataSet() : ((DataSet)Activator.CreateInstance(type_0));
		GClass480 gclass = new GClass480();
		gclass86_0.Method2843();
		while (gclass86_0.GetTokenType() == GEnum108.PropertyName)
		{
			DataTable dataTable = dataSet.Tables[(string)gclass86_0.GetValue()];
			bool flag = dataTable != null;
			dataTable = (DataTable)gclass.ReadJson(gclass86_0, typeof(DataTable), dataTable, gclass102_0);
			if (!flag)
			{
				dataSet.Tables.Add(dataTable);
			}
			gclass86_0.Method2843();
		}
		return dataSet;
	}

	// Token: 0x06000878 RID: 2168 RVA: 0x0000B5B8 File Offset: 0x000097B8
	public override bool CanConvert(Type type_0)
	{
		return typeof(DataSet).IsAssignableFrom(type_0);
	}
}
