using System;
using System.Reflection;

namespace System.Runtime.Serialization
{
	// Token: 0x0200072F RID: 1839
	internal class ValueTypeFixupInfo
	{
		// Token: 0x060051CC RID: 20940 RVA: 0x0011F074 File Offset: 0x0011D274
		public ValueTypeFixupInfo(long containerID, FieldInfo member, int[] parentIndex)
		{
			if (member == null && parentIndex == null)
			{
				throw new ArgumentException(Environment.GetResourceString("Argument_MustSupplyParent"));
			}
			if (containerID == 0L && member == null)
			{
				this.m_containerID = containerID;
				this.m_parentField = member;
				this.m_parentIndex = parentIndex;
			}
			if (member != null)
			{
				if (parentIndex != null)
				{
					throw new ArgumentException(Environment.GetResourceString("Argument_MemberAndArray"));
				}
				if (member.FieldType.IsValueType && containerID == 0L)
				{
					throw new ArgumentException(Environment.GetResourceString("Argument_MustSupplyContainer"));
				}
			}
			this.m_containerID = containerID;
			this.m_parentField = member;
			this.m_parentIndex = parentIndex;
		}

		// Token: 0x17000D9E RID: 3486
		// (get) Token: 0x060051CD RID: 20941 RVA: 0x0011F115 File Offset: 0x0011D315
		public long ContainerID
		{
			get
			{
				return this.m_containerID;
			}
		}

		// Token: 0x17000D9F RID: 3487
		// (get) Token: 0x060051CE RID: 20942 RVA: 0x0011F11D File Offset: 0x0011D31D
		public FieldInfo ParentField
		{
			get
			{
				return this.m_parentField;
			}
		}

		// Token: 0x17000DA0 RID: 3488
		// (get) Token: 0x060051CF RID: 20943 RVA: 0x0011F125 File Offset: 0x0011D325
		public int[] ParentIndex
		{
			get
			{
				return this.m_parentIndex;
			}
		}

		// Token: 0x0400240E RID: 9230
		private long m_containerID;

		// Token: 0x0400240F RID: 9231
		private FieldInfo m_parentField;

		// Token: 0x04002410 RID: 9232
		private int[] m_parentIndex;
	}
}
