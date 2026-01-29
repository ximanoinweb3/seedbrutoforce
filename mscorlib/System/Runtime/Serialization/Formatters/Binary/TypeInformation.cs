using System;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000778 RID: 1912
	internal sealed class TypeInformation
	{
		// Token: 0x17000DC9 RID: 3529
		// (get) Token: 0x060053C4 RID: 21444 RVA: 0x00129596 File Offset: 0x00127796
		internal string FullTypeName
		{
			get
			{
				return this.fullTypeName;
			}
		}

		// Token: 0x17000DCA RID: 3530
		// (get) Token: 0x060053C5 RID: 21445 RVA: 0x0012959E File Offset: 0x0012779E
		internal string AssemblyString
		{
			get
			{
				return this.assemblyString;
			}
		}

		// Token: 0x17000DCB RID: 3531
		// (get) Token: 0x060053C6 RID: 21446 RVA: 0x001295A6 File Offset: 0x001277A6
		internal bool HasTypeForwardedFrom
		{
			get
			{
				return this.hasTypeForwardedFrom;
			}
		}

		// Token: 0x060053C7 RID: 21447 RVA: 0x001295AE File Offset: 0x001277AE
		internal TypeInformation(string fullTypeName, string assemblyString, bool hasTypeForwardedFrom)
		{
			this.fullTypeName = fullTypeName;
			this.assemblyString = assemblyString;
			this.hasTypeForwardedFrom = hasTypeForwardedFrom;
		}

		// Token: 0x04002653 RID: 9811
		private string fullTypeName;

		// Token: 0x04002654 RID: 9812
		private string assemblyString;

		// Token: 0x04002655 RID: 9813
		private bool hasTypeForwardedFrom;
	}
}
