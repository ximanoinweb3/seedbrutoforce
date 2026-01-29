using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008ED RID: 2285
	[AttributeUsage(AttributeTargets.Method, Inherited = false)]
	[ComVisible(true)]
	public sealed class LCIDConversionAttribute : Attribute
	{
		// Token: 0x06005EDA RID: 24282 RVA: 0x00146C34 File Offset: 0x00144E34
		public LCIDConversionAttribute(int lcid)
		{
			this._val = lcid;
		}

		// Token: 0x170010C0 RID: 4288
		// (get) Token: 0x06005EDB RID: 24283 RVA: 0x00146C43 File Offset: 0x00144E43
		public int Value
		{
			get
			{
				return this._val;
			}
		}

		// Token: 0x040029B8 RID: 10680
		internal int _val;
	}
}
