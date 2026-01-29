using System;
using System.Runtime.CompilerServices;
using System.Security;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008E1 RID: 2273
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public struct ArrayWithOffset
	{
		// Token: 0x06005EBC RID: 24252 RVA: 0x00146A9C File Offset: 0x00144C9C
		[SecuritySafeCritical]
		[__DynamicallyInvokable]
		public ArrayWithOffset(object array, int offset)
		{
			this.m_array = array;
			this.m_offset = offset;
			this.m_count = 0;
			this.m_count = this.CalculateCount();
		}

		// Token: 0x06005EBD RID: 24253 RVA: 0x00146ABF File Offset: 0x00144CBF
		[__DynamicallyInvokable]
		public object GetArray()
		{
			return this.m_array;
		}

		// Token: 0x06005EBE RID: 24254 RVA: 0x00146AC7 File Offset: 0x00144CC7
		[__DynamicallyInvokable]
		public int GetOffset()
		{
			return this.m_offset;
		}

		// Token: 0x06005EBF RID: 24255 RVA: 0x00146ACF File Offset: 0x00144CCF
		[__DynamicallyInvokable]
		public override int GetHashCode()
		{
			return this.m_count + this.m_offset;
		}

		// Token: 0x06005EC0 RID: 24256 RVA: 0x00146ADE File Offset: 0x00144CDE
		[__DynamicallyInvokable]
		public override bool Equals(object obj)
		{
			return obj is ArrayWithOffset && this.Equals((ArrayWithOffset)obj);
		}

		// Token: 0x06005EC1 RID: 24257 RVA: 0x00146AF6 File Offset: 0x00144CF6
		[__DynamicallyInvokable]
		public bool Equals(ArrayWithOffset obj)
		{
			return obj.m_array == this.m_array && obj.m_offset == this.m_offset && obj.m_count == this.m_count;
		}

		// Token: 0x06005EC2 RID: 24258 RVA: 0x00146B24 File Offset: 0x00144D24
		[__DynamicallyInvokable]
		public static bool operator ==(ArrayWithOffset a, ArrayWithOffset b)
		{
			return a.Equals(b);
		}

		// Token: 0x06005EC3 RID: 24259 RVA: 0x00146B2E File Offset: 0x00144D2E
		[__DynamicallyInvokable]
		public static bool operator !=(ArrayWithOffset a, ArrayWithOffset b)
		{
			return !(a == b);
		}

		// Token: 0x06005EC4 RID: 24260
		[SecurityCritical]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern int CalculateCount();

		// Token: 0x0400299F RID: 10655
		private object m_array;

		// Token: 0x040029A0 RID: 10656
		private int m_offset;

		// Token: 0x040029A1 RID: 10657
		private int m_count;
	}
}
