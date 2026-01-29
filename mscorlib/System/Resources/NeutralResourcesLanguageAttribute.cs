using System;
using System.Runtime.InteropServices;

namespace System.Resources
{
	// Token: 0x02000366 RID: 870
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = false)]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public sealed class NeutralResourcesLanguageAttribute : Attribute
	{
		// Token: 0x06002BE5 RID: 11237 RVA: 0x000A57D2 File Offset: 0x000A39D2
		[__DynamicallyInvokable]
		public NeutralResourcesLanguageAttribute(string cultureName)
		{
			if (cultureName == null)
			{
				throw new ArgumentNullException("cultureName");
			}
			this._culture = cultureName;
			this._fallbackLoc = UltimateResourceFallbackLocation.MainAssembly;
		}

		// Token: 0x06002BE6 RID: 11238 RVA: 0x000A57F8 File Offset: 0x000A39F8
		public NeutralResourcesLanguageAttribute(string cultureName, UltimateResourceFallbackLocation location)
		{
			if (cultureName == null)
			{
				throw new ArgumentNullException("cultureName");
			}
			if (!Enum.IsDefined(typeof(UltimateResourceFallbackLocation), location))
			{
				throw new ArgumentException(Environment.GetResourceString("Arg_InvalidNeutralResourcesLanguage_FallbackLoc", new object[]
				{
					location
				}));
			}
			this._culture = cultureName;
			this._fallbackLoc = location;
		}

		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x06002BE7 RID: 11239 RVA: 0x000A585D File Offset: 0x000A3A5D
		[__DynamicallyInvokable]
		public string CultureName
		{
			[__DynamicallyInvokable]
			get
			{
				return this._culture;
			}
		}

		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x06002BE8 RID: 11240 RVA: 0x000A5865 File Offset: 0x000A3A65
		public UltimateResourceFallbackLocation Location
		{
			get
			{
				return this._fallbackLoc;
			}
		}

		// Token: 0x04001173 RID: 4467
		private string _culture;

		// Token: 0x04001174 RID: 4468
		private UltimateResourceFallbackLocation _fallbackLoc;
	}
}
