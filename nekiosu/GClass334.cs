using System;
using System.Linq.Expressions;

// Token: 0x02000251 RID: 593
[GAttribute18(1)]
[GAttribute17(0)]
public sealed class GClass334 : ExpressionVisitor
{
	// Token: 0x0600120E RID: 4622 RVA: 0x00011E9B File Offset: 0x0001009B
	protected override Expression VisitConditional(ConditionalExpression node)
	{
		if (node.IfFalse.NodeType == ExpressionType.Throw)
		{
			return Expression.Condition(node.Test, node.IfTrue, Expression.Constant(GClass334.value));
		}
		return base.VisitConditional(node);
	}

	// Token: 0x040008DC RID: 2268
	internal static readonly object value = new object();
}
