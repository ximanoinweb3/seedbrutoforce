using System;
using System.Runtime.InteropServices;

namespace System.Resources
{
	// Token: 0x02000371 RID: 881
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = false)]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public sealed class SatelliteContractVersionAttribute : Attribute
	{
		// Token: 0x06002C74 RID: 11380 RVA: 0x000AA010 File Offset: 0x000A8210
		[__DynamicallyInvokable]
		public SatelliteContractVersionAttribute(string version)
		{
			if (version == null)
			{
				throw new ArgumentNullException("version");
			}
			this._version = version;
		}

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x06002C75 RID: 11381 RVA: 0x000AA02D File Offset: 0x000A822D
		[__DynamicallyInvokable]
		public string Version
		{
			[__DynamicallyInvokable]
			get
			{
				return this._version;
			}
		}

		// Token: 0x040011D7 RID: 4567
		private string _version;
	}
}
