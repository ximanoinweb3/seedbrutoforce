using System;
using System.Collections;
using System.Security;

namespace System.Deployment.Internal.Isolation
{
	// Token: 0x0200065F RID: 1631
	internal class StoreSubcategoryEnumeration : IEnumerator
	{
		// Token: 0x06004E46 RID: 20038 RVA: 0x00117C00 File Offset: 0x00115E00
		public StoreSubcategoryEnumeration(IEnumSTORE_CATEGORY_SUBCATEGORY pI)
		{
			this._enum = pI;
		}

		// Token: 0x06004E47 RID: 20039 RVA: 0x00117C0F File Offset: 0x00115E0F
		public IEnumerator GetEnumerator()
		{
			return this;
		}

		// Token: 0x06004E48 RID: 20040 RVA: 0x00117C12 File Offset: 0x00115E12
		private STORE_CATEGORY_SUBCATEGORY GetCurrent()
		{
			if (!this._fValid)
			{
				throw new InvalidOperationException();
			}
			return this._current;
		}

		// Token: 0x17000C90 RID: 3216
		// (get) Token: 0x06004E49 RID: 20041 RVA: 0x00117C28 File Offset: 0x00115E28
		object IEnumerator.Current
		{
			get
			{
				return this.GetCurrent();
			}
		}

		// Token: 0x17000C91 RID: 3217
		// (get) Token: 0x06004E4A RID: 20042 RVA: 0x00117C35 File Offset: 0x00115E35
		public STORE_CATEGORY_SUBCATEGORY Current
		{
			get
			{
				return this.GetCurrent();
			}
		}

		// Token: 0x06004E4B RID: 20043 RVA: 0x00117C40 File Offset: 0x00115E40
		[SecuritySafeCritical]
		public bool MoveNext()
		{
			STORE_CATEGORY_SUBCATEGORY[] array = new STORE_CATEGORY_SUBCATEGORY[1];
			uint num = this._enum.Next(1U, array);
			if (num == 1U)
			{
				this._current = array[0];
			}
			return this._fValid = (num == 1U);
		}

		// Token: 0x06004E4C RID: 20044 RVA: 0x00117C80 File Offset: 0x00115E80
		[SecuritySafeCritical]
		public void Reset()
		{
			this._fValid = false;
			this._enum.Reset();
		}

		// Token: 0x0400214F RID: 8527
		private IEnumSTORE_CATEGORY_SUBCATEGORY _enum;

		// Token: 0x04002150 RID: 8528
		private bool _fValid;

		// Token: 0x04002151 RID: 8529
		private STORE_CATEGORY_SUBCATEGORY _current;
	}
}
