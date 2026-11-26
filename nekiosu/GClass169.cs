using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

// Token: 0x0200015F RID: 351
[GAttribute18(1)]
[GAttribute17(0)]
[ComVisible(false)]
public sealed class GClass169 : SerializationBinder, GInterface19
{
	// Token: 0x06000C07 RID: 3079 RVA: 0x0000DD28 File Offset: 0x0000BF28
	public GClass169()
	{
		this._recoveredType08385829 = new GClass151<GStruct31<string, string>, Type>(new Func<GStruct31<string, string>, Type>(this.Method7514));
	}

	// Token: 0x06000C08 RID: 3080 RVA: 0x0005CDA0 File Offset: 0x0005AFA0
	private Type Method7514([GAttribute17(new byte[]
	{
		0,
		2,
		1
	})] GStruct31<string, string> gstruct31_0)
	{
		string item = gstruct31_0._item5821;
		string item2 = gstruct31_0._item5822;
		if (item == null)
		{
			return Type.GetType(item2);
		}
		Assembly assembly = Assembly.LoadWithPartialName(item);
		if (assembly == null)
		{
			foreach (Assembly assembly2 in AppDomain.CurrentDomain.GetAssemblies())
			{
				if (assembly2.FullName == item || assembly2.GetName().Name == item)
				{
					assembly = assembly2;
					break;
				}
			}
		}
		if (assembly == null)
		{
			throw new GException3("Could not load assembly '{0}'.".Method6825(CultureInfo.InvariantCulture, item));
		}
		Type type = assembly.GetType(item2);
		if (type == null)
		{
			if (GClass164.Method6841(item2, '`') >= 0)
			{
				try
				{
					type = this.Method7515(item2, assembly);
				}
				catch (Exception exception_)
				{
					throw new GException3("Could not find type '{0}' in assembly '{1}'.".Method6825(CultureInfo.InvariantCulture, item2, assembly.FullName), exception_);
				}
			}
			if (type == null)
			{
				throw new GException3("Could not find type '{0}' in assembly '{1}'.".Method6825(CultureInfo.InvariantCulture, item2, assembly.FullName));
			}
		}
		return type;
	}

	// Token: 0x06000C09 RID: 3081 RVA: 0x0005CEC4 File Offset: 0x0005B0C4
	[return: GAttribute17(2)]
	private Type Method7515(string string_0, Assembly assembly_0)
	{
		Type result = null;
		int num = GClass164.Method6841(string_0, '[');
		if (num >= 0)
		{
			string name = string_0.Substring(0, num);
			Type type = assembly_0.GetType(name);
			if (type != null)
			{
				List<Type> list = new List<Type>();
				int num2 = 0;
				int num3 = 0;
				int num4 = string_0.Length - 1;
				for (int i = num + 1; i < num4; i++)
				{
					char c = string_0[i];
					if (c != '[')
					{
						if (c == ']')
						{
							num2--;
							if (num2 == 0)
							{
								GStruct31<string, string> gstruct31_ = GClass279.SplitFullyQualifiedTypeName(string_0.Substring(num3, i - num3));
								list.Add(this.Method7516(gstruct31_));
							}
						}
					}
					else
					{
						if (num2 == 0)
						{
							num3 = i + 1;
						}
						num2++;
					}
				}
				result = type.MakeGenericType(list.ToArray());
			}
		}
		return result;
	}

	// Token: 0x06000C0A RID: 3082 RVA: 0x0000DD47 File Offset: 0x0000BF47
	private Type Method7516([GAttribute17(new byte[]
	{
		0,
		2,
		1
	})] GStruct31<string, string> gstruct31_0)
	{
		return this._recoveredType08385829.Method4701(gstruct31_0);
	}

	// Token: 0x06000C0B RID: 3083 RVA: 0x0000DD55 File Offset: 0x0000BF55
	public override Type BindToType([GAttribute17(2)] string assemblyName, string typeName)
	{
		return this.Method7516(new GStruct31<string, string>(assemblyName, typeName));
	}

	// Token: 0x06000C0C RID: 3084 RVA: 0x0000DD64 File Offset: 0x0000BF64
	[GAttribute18(2)]
	public override void BindToName([GAttribute17(1)] Type serializedType, out string assemblyName, out string typeName)
	{
		assemblyName = serializedType.Assembly.FullName;
		typeName = serializedType.FullName;
	}

	// Token: 0x040005EC RID: 1516
	internal static readonly GClass169 _recoveredType12935828 = new GClass169();

	// Token: 0x040005ED RID: 1517
	[GAttribute17(new byte[]
	{
		1,
		0,
		2,
		1,
		1
	})]
	private readonly GClass151<GStruct31<string, string>, Type> _recoveredType08385829;
}
