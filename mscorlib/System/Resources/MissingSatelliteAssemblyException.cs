using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Resources
{
	// Token: 0x02000365 RID: 869
	[ComVisible(true)]
	[Serializable]
	public class MissingSatelliteAssemblyException : SystemException
	{
		// Token: 0x06002BDF RID: 11231 RVA: 0x000A575F File Offset: 0x000A395F
		public MissingSatelliteAssemblyException() : base(Environment.GetResourceString("MissingSatelliteAssembly_Default"))
		{
			base.SetErrorCode(-2146233034);
		}

		// Token: 0x06002BE0 RID: 11232 RVA: 0x000A577C File Offset: 0x000A397C
		public MissingSatelliteAssemblyException(string message) : base(message)
		{
			base.SetErrorCode(-2146233034);
		}

		// Token: 0x06002BE1 RID: 11233 RVA: 0x000A5790 File Offset: 0x000A3990
		public MissingSatelliteAssemblyException(string message, string cultureName) : base(message)
		{
			base.SetErrorCode(-2146233034);
			this._cultureName = cultureName;
		}

		// Token: 0x06002BE2 RID: 11234 RVA: 0x000A57AB File Offset: 0x000A39AB
		public MissingSatelliteAssemblyException(string message, Exception inner) : base(message, inner)
		{
			base.SetErrorCode(-2146233034);
		}

		// Token: 0x06002BE3 RID: 11235 RVA: 0x000A57C0 File Offset: 0x000A39C0
		protected MissingSatelliteAssemblyException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x06002BE4 RID: 11236 RVA: 0x000A57CA File Offset: 0x000A39CA
		public string CultureName
		{
			get
			{
				return this._cultureName;
			}
		}

		// Token: 0x04001172 RID: 4466
		private string _cultureName;
	}
}
