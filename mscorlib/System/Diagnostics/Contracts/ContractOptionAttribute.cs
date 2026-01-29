using System;

namespace System.Diagnostics.Contracts
{
	// Token: 0x020003E7 RID: 999
	[AttributeUsage(AttributeTargets.All, AllowMultiple = true, Inherited = false)]
	[Conditional("CONTRACTS_FULL")]
	[__DynamicallyInvokable]
	public sealed class ContractOptionAttribute : Attribute
	{
		// Token: 0x060032D3 RID: 13011 RVA: 0x000C1D3F File Offset: 0x000BFF3F
		[__DynamicallyInvokable]
		public ContractOptionAttribute(string category, string setting, bool enabled)
		{
			this._category = category;
			this._setting = setting;
			this._enabled = enabled;
		}

		// Token: 0x060032D4 RID: 13012 RVA: 0x000C1D5C File Offset: 0x000BFF5C
		[__DynamicallyInvokable]
		public ContractOptionAttribute(string category, string setting, string value)
		{
			this._category = category;
			this._setting = setting;
			this._value = value;
		}

		// Token: 0x1700078E RID: 1934
		// (get) Token: 0x060032D5 RID: 13013 RVA: 0x000C1D79 File Offset: 0x000BFF79
		[__DynamicallyInvokable]
		public string Category
		{
			[__DynamicallyInvokable]
			get
			{
				return this._category;
			}
		}

		// Token: 0x1700078F RID: 1935
		// (get) Token: 0x060032D6 RID: 13014 RVA: 0x000C1D81 File Offset: 0x000BFF81
		[__DynamicallyInvokable]
		public string Setting
		{
			[__DynamicallyInvokable]
			get
			{
				return this._setting;
			}
		}

		// Token: 0x17000790 RID: 1936
		// (get) Token: 0x060032D7 RID: 13015 RVA: 0x000C1D89 File Offset: 0x000BFF89
		[__DynamicallyInvokable]
		public bool Enabled
		{
			[__DynamicallyInvokable]
			get
			{
				return this._enabled;
			}
		}

		// Token: 0x17000791 RID: 1937
		// (get) Token: 0x060032D8 RID: 13016 RVA: 0x000C1D91 File Offset: 0x000BFF91
		[__DynamicallyInvokable]
		public string Value
		{
			[__DynamicallyInvokable]
			get
			{
				return this._value;
			}
		}

		// Token: 0x04001650 RID: 5712
		private string _category;

		// Token: 0x04001651 RID: 5713
		private string _setting;

		// Token: 0x04001652 RID: 5714
		private bool _enabled;

		// Token: 0x04001653 RID: 5715
		private string _value;
	}
}
