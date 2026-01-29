using System;
using System.Runtime.Versioning;

namespace System
{
	// Token: 0x02000162 RID: 354
	[NonVersionable]
	[__DynamicallyInvokable]
	[Serializable]
	public struct Nullable<T> where T : struct
	{
		// Token: 0x060015CD RID: 5581 RVA: 0x000403C8 File Offset: 0x0003E5C8
		[NonVersionable]
		[__DynamicallyInvokable]
		public Nullable(T value)
		{
			this.value = value;
			this.hasValue = true;
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x060015CE RID: 5582 RVA: 0x000403D8 File Offset: 0x0003E5D8
		[__DynamicallyInvokable]
		public bool HasValue
		{
			[NonVersionable]
			[__DynamicallyInvokable]
			get
			{
				return this.hasValue;
			}
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x060015CF RID: 5583 RVA: 0x000403E0 File Offset: 0x0003E5E0
		[__DynamicallyInvokable]
		public T Value
		{
			[__DynamicallyInvokable]
			get
			{
				if (!this.hasValue)
				{
					ThrowHelper.ThrowInvalidOperationException(ExceptionResource.InvalidOperation_NoValue);
				}
				return this.value;
			}
		}

		// Token: 0x060015D0 RID: 5584 RVA: 0x000403F7 File Offset: 0x0003E5F7
		[NonVersionable]
		[__DynamicallyInvokable]
		public T GetValueOrDefault()
		{
			return this.value;
		}

		// Token: 0x060015D1 RID: 5585 RVA: 0x000403FF File Offset: 0x0003E5FF
		[NonVersionable]
		[__DynamicallyInvokable]
		public T GetValueOrDefault(T defaultValue)
		{
			if (!this.hasValue)
			{
				return defaultValue;
			}
			return this.value;
		}

		// Token: 0x060015D2 RID: 5586 RVA: 0x00040411 File Offset: 0x0003E611
		[__DynamicallyInvokable]
		public override bool Equals(object other)
		{
			if (!this.hasValue)
			{
				return other == null;
			}
			return other != null && this.value.Equals(other);
		}

		// Token: 0x060015D3 RID: 5587 RVA: 0x00040437 File Offset: 0x0003E637
		[__DynamicallyInvokable]
		public override int GetHashCode()
		{
			if (!this.hasValue)
			{
				return 0;
			}
			return this.value.GetHashCode();
		}

		// Token: 0x060015D4 RID: 5588 RVA: 0x00040454 File Offset: 0x0003E654
		[__DynamicallyInvokable]
		public override string ToString()
		{
			if (!this.hasValue)
			{
				return "";
			}
			return this.value.ToString();
		}

		// Token: 0x060015D5 RID: 5589 RVA: 0x00040475 File Offset: 0x0003E675
		[NonVersionable]
		[__DynamicallyInvokable]
		public static implicit operator T?(T value)
		{
			return new !0?(value);
		}

		// Token: 0x060015D6 RID: 5590 RVA: 0x0004047D File Offset: 0x0003E67D
		[NonVersionable]
		[__DynamicallyInvokable]
		public static explicit operator T(T? value)
		{
			return value.Value;
		}

		// Token: 0x0400074A RID: 1866
		private bool hasValue;

		// Token: 0x0400074B RID: 1867
		internal T value;
	}
}
