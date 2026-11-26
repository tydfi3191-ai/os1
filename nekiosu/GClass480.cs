using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Runtime.InteropServices;

// Token: 0x020000F2 RID: 242
[ComVisible(false)]
[GAttribute18(1)]
[GAttribute17(0)]
public sealed class GClass480 : GClass470
{
	// Token: 0x0600085D RID: 2141 RVA: 0x00050480 File Offset: 0x0004E680
	public override void WriteJson(GClass92 gclass92_0, [GAttribute17(2)] object object_0, GClass102 gclass102_0)
	{
		if (object_0 == null)
		{
			gclass92_0.WriteNull();
			return;
		}
		DataTable dataTable = (DataTable)object_0;
		GClass54 gclass = gclass102_0.Method1759() as GClass54;
		gclass92_0.WriteStartArray();
		foreach (object obj in dataTable.Rows)
		{
			DataRow dataRow = (DataRow)obj;
			gclass92_0.WriteStartObject();
			foreach (object obj2 in dataRow.Table.Columns)
			{
				DataColumn dataColumn = (DataColumn)obj2;
				object obj3 = dataRow[dataColumn];
				if (gclass102_0.Method1763() != (GEnum24)1 || (obj3 != null && obj3 != DBNull.Value))
				{
					gclass92_0.WritePropertyName((gclass != null) ? gclass.GetResolvedPropertyName(dataColumn.ColumnName) : dataColumn.ColumnName);
					gclass102_0.Method3848(gclass92_0, obj3);
				}
			}
			gclass92_0.WriteEndObject();
		}
		gclass92_0.WriteEndArray();
	}

	// Token: 0x0600085E RID: 2142 RVA: 0x000505A4 File Offset: 0x0004E7A4
	[return: GAttribute17(2)]
	public override object ReadJson(GClass86 gclass86_0, Type type_0, [GAttribute17(2)] object object_0, GClass102 gclass102_0)
	{
		if (gclass86_0.GetTokenType() == GEnum108.Null)
		{
			return null;
		}
		DataTable dataTable = object_0 as DataTable;
		if (dataTable == null)
		{
			dataTable = ((type_0 == typeof(DataTable)) ? new DataTable() : ((DataTable)Activator.CreateInstance(type_0)));
		}
		if (gclass86_0.GetTokenType() == GEnum108.PropertyName)
		{
			dataTable.TableName = (string)gclass86_0.GetValue();
			gclass86_0.Method2843();
			if (gclass86_0.GetTokenType() == GEnum108.Null)
			{
				return dataTable;
			}
		}
		if (gclass86_0.GetTokenType() != GEnum108.StartArray)
		{
			throw GException3.Method1687(gclass86_0, "Unexpected JSON token when reading DataTable. Expected StartArray, got {0}.".Method6825(CultureInfo.InvariantCulture, gclass86_0.GetTokenType()));
		}
		gclass86_0.Method2843();
		while (gclass86_0.GetTokenType() != GEnum108.EndArray)
		{
			GClass480.Method2506(gclass86_0, dataTable, gclass102_0);
			gclass86_0.Method2843();
		}
		return dataTable;
	}

	// Token: 0x0600085F RID: 2143 RVA: 0x00050664 File Offset: 0x0004E864
	private static void Method2506(GClass86 gclass86_0, DataTable dataTable_0, GClass102 gclass102_0)
	{
		DataRow dataRow = dataTable_0.NewRow();
		gclass86_0.Method2843();
		while (gclass86_0.GetTokenType() == GEnum108.PropertyName)
		{
			string text = (string)gclass86_0.GetValue();
			gclass86_0.Method2843();
			DataColumn dataColumn = dataTable_0.Columns[text];
			if (dataColumn == null)
			{
				Type dataType = GClass480.Method2507(gclass86_0);
				dataColumn = new DataColumn(text, dataType);
				dataTable_0.Columns.Add(dataColumn);
			}
			if (dataColumn.DataType == typeof(DataTable))
			{
				if (gclass86_0.GetTokenType() == GEnum108.StartArray)
				{
					gclass86_0.Method2843();
				}
				DataTable dataTable = new DataTable();
				while (gclass86_0.GetTokenType() != GEnum108.EndArray)
				{
					GClass480.Method2506(gclass86_0, dataTable, gclass102_0);
					gclass86_0.Method2843();
				}
				dataRow[text] = dataTable;
			}
			else if (dataColumn.DataType.IsArray && dataColumn.DataType != typeof(byte[]))
			{
				if (gclass86_0.GetTokenType() == GEnum108.StartArray)
				{
					gclass86_0.Method2843();
				}
				List<object> list = new List<object>();
				while (gclass86_0.GetTokenType() != GEnum108.EndArray)
				{
					list.Add(gclass86_0.GetValue());
					gclass86_0.Method2843();
				}
				Array array = Array.CreateInstance(dataColumn.DataType.GetElementType(), list.Count);
				((ICollection)list).CopyTo(array, 0);
				dataRow[text] = array;
			}
			else
			{
				object value = (gclass86_0.GetValue() != null) ? (gclass102_0.Method3841(gclass86_0, dataColumn.DataType) ?? DBNull.Value) : DBNull.Value;
				dataRow[text] = value;
			}
			gclass86_0.Method2843();
		}
		dataRow.EndEdit();
		dataTable_0.Rows.Add(dataRow);
	}

	// Token: 0x06000860 RID: 2144 RVA: 0x000507F4 File Offset: 0x0004E9F4
	private static Type Method2507(GClass86 gclass86_0)
	{
		GEnum108 tokenType = gclass86_0.GetTokenType();
		switch (tokenType)
		{
		case GEnum108.StartArray:
			gclass86_0.Method2843();
			if (gclass86_0.GetTokenType() == GEnum108.StartObject)
			{
				return typeof(DataTable);
			}
			return GClass480.Method2507(gclass86_0).MakeArrayType();
		case GEnum108.Integer:
		case GEnum108.Float:
		case GEnum108.String:
		case GEnum108.Boolean:
		case GEnum108.Date:
		case GEnum108.Bytes:
			return gclass86_0.GetValueType();
		case GEnum108.Null:
		case GEnum108.Undefined:
		case GEnum108.EndArray:
			return typeof(string);
		}
		throw GException3.Method1687(gclass86_0, "Unexpected JSON token when reading DataTable: {0}".Method6825(CultureInfo.InvariantCulture, tokenType));
	}

	// Token: 0x06000861 RID: 2145 RVA: 0x0000B512 File Offset: 0x00009712
	public override bool CanConvert(Type type_0)
	{
		return typeof(DataTable).IsAssignableFrom(type_0);
	}
}
