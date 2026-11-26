using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;

// Token: 0x02000B31 RID: 2865
public static class GClass1476
{
	// Token: 0x06004F45 RID: 20293 RVA: 0x00037371 File Offset: 0x00035571
	static GClass1476()
	{
		GClass40.InitializeOpCodeTables();
	}

	// Token: 0x06004F46 RID: 20294 RVA: 0x00037378 File Offset: 0x00035578
	internal static string smethod_0(MethodBase methodBase_0)
	{
		return new GClass301(methodBase_0).GetDisassembly();
	}

	// Token: 0x06004F47 RID: 20295 RVA: 0x001FC33C File Offset: 0x001FA53C
	internal static List<StackFrame> smethod_1(StackFrame[] stackFrame_0)
	{
		GClass1476.GClass1477 frameFilter = new GClass1476.GClass1477();
		List<StackFrame> list = new List<StackFrame>();
		if (stackFrame_ == null)
		{
			return list;
		}
		list.AddRange(stackFrame_);
		frameFilter.list_0 = new List<string>("ErrorDialog~Void Update(Microsoft.Xna.Framework.GameTime)~Void Main()~Void UpdateFadeState()~Void UpdateChildren()".Split(new char[]
		{
			'~'
		}));
		list.RemoveAll(delegate(StackFrame stackFrame_0)
		{
			GClass1476.GClass1478 frameMethodMatcher = new GClass1476.GClass1478();
			frameMethodMatcher.stackFrame_0 = stackFrame_0;
			return !frameMethodMatcher.stackFrame_0.GetMethod().Module.ToString().Contains(GClass527.smethod_1()) || frameFilter.list_0.Find((string string_0) => frameMethodMatcher.stackFrame_0.GetMethod().ToString().Contains(string_0)) != null;
		});
		return list;
	}

	// Token: 0x02000B32 RID: 2866
	public sealed class GClass1477
	{
		// Token: 0x04003B54 RID: 15188
		public List<string> list_0;
	}

	// Token: 0x02000B33 RID: 2867
	public sealed class GClass1478
	{
		// Token: 0x04003B55 RID: 15189
		public StackFrame stackFrame_0;
	}
}
