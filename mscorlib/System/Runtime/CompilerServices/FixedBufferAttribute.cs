using System;

namespace System.Runtime.CompilerServices
{
	// Token: 0x0200088A RID: 2186
	[AttributeUsage(AttributeTargets.Field, Inherited = false)]
	[__DynamicallyInvokable]
	public sealed class FixedBufferAttribute : Attribute
	{
		// Token: 0x06005C81 RID: 23681 RVA: 0x00144CEE File Offset: 0x00142EEE
		[__DynamicallyInvokable]
		public FixedBufferAttribute(Type elementType, int length)
		{
			this.elementType = elementType;
			this.length = length;
		}

		// Token: 0x17000FFD RID: 4093
		// (get) Token: 0x06005C82 RID: 23682 RVA: 0x00144D04 File Offset: 0x00142F04
		[__DynamicallyInvokable]
		public Type ElementType
		{
			[__DynamicallyInvokable]
			get
			{
				return this.elementType;
			}
		}

		// Token: 0x17000FFE RID: 4094
		// (get) Token: 0x06005C83 RID: 23683 RVA: 0x00144D0C File Offset: 0x00142F0C
		[__DynamicallyInvokable]
		public int Length
		{
			[__DynamicallyInvokable]
			get
			{
				return this.length;
			}
		}

		// Token: 0x0400295B RID: 10587
		private Type elementType;

		// Token: 0x0400295C RID: 10588
		private int length;
	}
}
