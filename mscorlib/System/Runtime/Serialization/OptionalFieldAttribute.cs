using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Serialization
{
	// Token: 0x0200070C RID: 1804
	[AttributeUsage(AttributeTargets.Field, Inherited = false)]
	[ComVisible(true)]
	public sealed class OptionalFieldAttribute : Attribute
	{
		// Token: 0x17000D5D RID: 3421
		// (get) Token: 0x060050A2 RID: 20642 RVA: 0x0011B332 File Offset: 0x00119532
		// (set) Token: 0x060050A3 RID: 20643 RVA: 0x0011B33A File Offset: 0x0011953A
		public int VersionAdded
		{
			get
			{
				return this.versionAdded;
			}
			set
			{
				if (value < 1)
				{
					throw new ArgumentException(Environment.GetResourceString("Serialization_OptionalFieldVersionValue"));
				}
				this.versionAdded = value;
			}
		}

		// Token: 0x04002388 RID: 9096
		private int versionAdded = 1;
	}
}
