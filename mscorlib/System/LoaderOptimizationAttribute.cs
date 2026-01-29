using System;
using System.Runtime.InteropServices;

namespace System
{
	// Token: 0x020000A1 RID: 161
	[AttributeUsage(AttributeTargets.Method)]
	[ComVisible(true)]
	public sealed class LoaderOptimizationAttribute : Attribute
	{
		// Token: 0x06000960 RID: 2400 RVA: 0x0001E92E File Offset: 0x0001CB2E
		public LoaderOptimizationAttribute(byte value)
		{
			this._val = value;
		}

		// Token: 0x06000961 RID: 2401 RVA: 0x0001E93D File Offset: 0x0001CB3D
		public LoaderOptimizationAttribute(LoaderOptimization value)
		{
			this._val = (byte)value;
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000962 RID: 2402 RVA: 0x0001E94D File Offset: 0x0001CB4D
		public LoaderOptimization Value
		{
			get
			{
				return (LoaderOptimization)this._val;
			}
		}

		// Token: 0x040003BE RID: 958
		internal byte _val;
	}
}
