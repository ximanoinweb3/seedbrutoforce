using System;
using System.Runtime.InteropServices;

namespace System
{
	// Token: 0x020000AF RID: 175
	[AttributeUsage(AttributeTargets.Class, Inherited = true)]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public sealed class AttributeUsageAttribute : Attribute
	{
		// Token: 0x06000A03 RID: 2563 RVA: 0x000206C9 File Offset: 0x0001E8C9
		[__DynamicallyInvokable]
		public AttributeUsageAttribute(AttributeTargets validOn)
		{
			this.m_attributeTarget = validOn;
		}

		// Token: 0x06000A04 RID: 2564 RVA: 0x000206EA File Offset: 0x0001E8EA
		internal AttributeUsageAttribute(AttributeTargets validOn, bool allowMultiple, bool inherited)
		{
			this.m_attributeTarget = validOn;
			this.m_allowMultiple = allowMultiple;
			this.m_inherited = inherited;
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000A05 RID: 2565 RVA: 0x00020719 File Offset: 0x0001E919
		[__DynamicallyInvokable]
		public AttributeTargets ValidOn
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_attributeTarget;
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000A06 RID: 2566 RVA: 0x00020721 File Offset: 0x0001E921
		// (set) Token: 0x06000A07 RID: 2567 RVA: 0x00020729 File Offset: 0x0001E929
		[__DynamicallyInvokable]
		public bool AllowMultiple
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_allowMultiple;
			}
			[__DynamicallyInvokable]
			set
			{
				this.m_allowMultiple = value;
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000A08 RID: 2568 RVA: 0x00020732 File Offset: 0x0001E932
		// (set) Token: 0x06000A09 RID: 2569 RVA: 0x0002073A File Offset: 0x0001E93A
		[__DynamicallyInvokable]
		public bool Inherited
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_inherited;
			}
			[__DynamicallyInvokable]
			set
			{
				this.m_inherited = value;
			}
		}

		// Token: 0x040003E6 RID: 998
		internal AttributeTargets m_attributeTarget = AttributeTargets.All;

		// Token: 0x040003E7 RID: 999
		internal bool m_allowMultiple;

		// Token: 0x040003E8 RID: 1000
		internal bool m_inherited = true;

		// Token: 0x040003E9 RID: 1001
		internal static AttributeUsageAttribute Default = new AttributeUsageAttribute(AttributeTargets.All);
	}
}
