using System;

namespace System.Reflection.Emit
{
	// Token: 0x02000623 RID: 1571
	internal sealed class InternalModuleBuilder : RuntimeModule
	{
		// Token: 0x06004AE0 RID: 19168 RVA: 0x0010E745 File Offset: 0x0010C945
		private InternalModuleBuilder()
		{
		}

		// Token: 0x06004AE1 RID: 19169 RVA: 0x0010E74D File Offset: 0x0010C94D
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			if (obj is InternalModuleBuilder)
			{
				return this == obj;
			}
			return obj.Equals(this);
		}

		// Token: 0x06004AE2 RID: 19170 RVA: 0x0010E768 File Offset: 0x0010C968
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}
	}
}
