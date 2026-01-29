using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020005E3 RID: 1507
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Interface | AttributeTargets.Parameter | AttributeTargets.Delegate, AllowMultiple = true, Inherited = false)]
	[ComVisible(true)]
	public sealed class ObfuscationAttribute : Attribute
	{
		// Token: 0x17000AFB RID: 2811
		// (get) Token: 0x060046CB RID: 18123 RVA: 0x00101347 File Offset: 0x000FF547
		// (set) Token: 0x060046CC RID: 18124 RVA: 0x0010134F File Offset: 0x000FF54F
		public bool StripAfterObfuscation
		{
			get
			{
				return this.m_strip;
			}
			set
			{
				this.m_strip = value;
			}
		}

		// Token: 0x17000AFC RID: 2812
		// (get) Token: 0x060046CD RID: 18125 RVA: 0x00101358 File Offset: 0x000FF558
		// (set) Token: 0x060046CE RID: 18126 RVA: 0x00101360 File Offset: 0x000FF560
		public bool Exclude
		{
			get
			{
				return this.m_exclude;
			}
			set
			{
				this.m_exclude = value;
			}
		}

		// Token: 0x17000AFD RID: 2813
		// (get) Token: 0x060046CF RID: 18127 RVA: 0x00101369 File Offset: 0x000FF569
		// (set) Token: 0x060046D0 RID: 18128 RVA: 0x00101371 File Offset: 0x000FF571
		public bool ApplyToMembers
		{
			get
			{
				return this.m_applyToMembers;
			}
			set
			{
				this.m_applyToMembers = value;
			}
		}

		// Token: 0x17000AFE RID: 2814
		// (get) Token: 0x060046D1 RID: 18129 RVA: 0x0010137A File Offset: 0x000FF57A
		// (set) Token: 0x060046D2 RID: 18130 RVA: 0x00101382 File Offset: 0x000FF582
		public string Feature
		{
			get
			{
				return this.m_feature;
			}
			set
			{
				this.m_feature = value;
			}
		}

		// Token: 0x04001D0A RID: 7434
		private bool m_strip = true;

		// Token: 0x04001D0B RID: 7435
		private bool m_exclude = true;

		// Token: 0x04001D0C RID: 7436
		private bool m_applyToMembers = true;

		// Token: 0x04001D0D RID: 7437
		private string m_feature = "all";
	}
}
