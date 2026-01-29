using System;
using System.Reflection;

namespace System.Runtime.Serialization
{
	// Token: 0x0200070B RID: 1803
	[Serializable]
	internal class MemberHolder
	{
		// Token: 0x0600509E RID: 20638 RVA: 0x0011B2B9 File Offset: 0x001194B9
		internal MemberHolder(Type type, StreamingContext ctx)
		{
			this.memberType = type;
			this.context = ctx;
		}

		// Token: 0x0600509F RID: 20639 RVA: 0x0011B2CF File Offset: 0x001194CF
		public override int GetHashCode()
		{
			return this.memberType.GetHashCode();
		}

		// Token: 0x060050A0 RID: 20640 RVA: 0x0011B2DC File Offset: 0x001194DC
		public override bool Equals(object obj)
		{
			if (!(obj is MemberHolder))
			{
				return false;
			}
			MemberHolder memberHolder = (MemberHolder)obj;
			return memberHolder.memberType == this.memberType && memberHolder.context.State == this.context.State;
		}

		// Token: 0x04002385 RID: 9093
		internal MemberInfo[] members;

		// Token: 0x04002386 RID: 9094
		internal Type memberType;

		// Token: 0x04002387 RID: 9095
		internal StreamingContext context;
	}
}
