using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020005E7 RID: 1511
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public class LocalVariableInfo
	{
		// Token: 0x060046E3 RID: 18147 RVA: 0x00101612 File Offset: 0x000FF812
		[__DynamicallyInvokable]
		protected LocalVariableInfo()
		{
		}

		// Token: 0x060046E4 RID: 18148 RVA: 0x0010161C File Offset: 0x000FF81C
		[__DynamicallyInvokable]
		public override string ToString()
		{
			string text = this.LocalType.ToString() + " (" + this.LocalIndex.ToString() + ")";
			if (this.IsPinned)
			{
				text += " (pinned)";
			}
			return text;
		}

		// Token: 0x17000B0B RID: 2827
		// (get) Token: 0x060046E5 RID: 18149 RVA: 0x00101667 File Offset: 0x000FF867
		[__DynamicallyInvokable]
		public virtual Type LocalType
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_type;
			}
		}

		// Token: 0x17000B0C RID: 2828
		// (get) Token: 0x060046E6 RID: 18150 RVA: 0x0010166F File Offset: 0x000FF86F
		[__DynamicallyInvokable]
		public virtual bool IsPinned
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_isPinned != 0;
			}
		}

		// Token: 0x17000B0D RID: 2829
		// (get) Token: 0x060046E7 RID: 18151 RVA: 0x0010167A File Offset: 0x000FF87A
		[__DynamicallyInvokable]
		public virtual int LocalIndex
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_localIndex;
			}
		}

		// Token: 0x04001D22 RID: 7458
		private RuntimeType m_type;

		// Token: 0x04001D23 RID: 7459
		private int m_isPinned;

		// Token: 0x04001D24 RID: 7460
		private int m_localIndex;
	}
}
