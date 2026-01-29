using System;

namespace System.Resources
{
	// Token: 0x0200036B RID: 875
	internal struct ResourceLocator
	{
		// Token: 0x06002C1B RID: 11291 RVA: 0x000A70A3 File Offset: 0x000A52A3
		internal ResourceLocator(int dataPos, object value)
		{
			this._dataPos = dataPos;
			this._value = value;
		}

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x06002C1C RID: 11292 RVA: 0x000A70B3 File Offset: 0x000A52B3
		internal int DataPosition
		{
			get
			{
				return this._dataPos;
			}
		}

		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x06002C1D RID: 11293 RVA: 0x000A70BB File Offset: 0x000A52BB
		// (set) Token: 0x06002C1E RID: 11294 RVA: 0x000A70C3 File Offset: 0x000A52C3
		internal object Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = value;
			}
		}

		// Token: 0x06002C1F RID: 11295 RVA: 0x000A70CC File Offset: 0x000A52CC
		internal static bool CanCache(ResourceTypeCode value)
		{
			return value <= ResourceTypeCode.TimeSpan;
		}

		// Token: 0x0400119C RID: 4508
		internal object _value;

		// Token: 0x0400119D RID: 4509
		internal int _dataPos;
	}
}
