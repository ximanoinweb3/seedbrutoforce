using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020005C6 RID: 1478
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public class ManifestResourceInfo
	{
		// Token: 0x0600454C RID: 17740 RVA: 0x000FDCAB File Offset: 0x000FBEAB
		[__DynamicallyInvokable]
		public ManifestResourceInfo(Assembly containingAssembly, string containingFileName, ResourceLocation resourceLocation)
		{
			this._containingAssembly = containingAssembly;
			this._containingFileName = containingFileName;
			this._resourceLocation = resourceLocation;
		}

		// Token: 0x17000A83 RID: 2691
		// (get) Token: 0x0600454D RID: 17741 RVA: 0x000FDCC8 File Offset: 0x000FBEC8
		[__DynamicallyInvokable]
		public virtual Assembly ReferencedAssembly
		{
			[__DynamicallyInvokable]
			get
			{
				return this._containingAssembly;
			}
		}

		// Token: 0x17000A84 RID: 2692
		// (get) Token: 0x0600454E RID: 17742 RVA: 0x000FDCD0 File Offset: 0x000FBED0
		[__DynamicallyInvokable]
		public virtual string FileName
		{
			[__DynamicallyInvokable]
			get
			{
				return this._containingFileName;
			}
		}

		// Token: 0x17000A85 RID: 2693
		// (get) Token: 0x0600454F RID: 17743 RVA: 0x000FDCD8 File Offset: 0x000FBED8
		[__DynamicallyInvokable]
		public virtual ResourceLocation ResourceLocation
		{
			[__DynamicallyInvokable]
			get
			{
				return this._resourceLocation;
			}
		}

		// Token: 0x04001C1D RID: 7197
		private Assembly _containingAssembly;

		// Token: 0x04001C1E RID: 7198
		private string _containingFileName;

		// Token: 0x04001C1F RID: 7199
		private ResourceLocation _resourceLocation;
	}
}
