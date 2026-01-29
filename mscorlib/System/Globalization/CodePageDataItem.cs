using System;
using System.Security;

namespace System.Globalization
{
	// Token: 0x0200038A RID: 906
	[Serializable]
	internal class CodePageDataItem
	{
		// Token: 0x06002E21 RID: 11809 RVA: 0x000B0F2C File Offset: 0x000AF12C
		[SecurityCritical]
		internal unsafe CodePageDataItem(int dataIndex)
		{
			this.m_dataIndex = dataIndex;
			this.m_uiFamilyCodePage = (int)EncodingTable.codePageDataPtr[dataIndex].uiFamilyCodePage;
			this.m_flags = EncodingTable.codePageDataPtr[dataIndex].flags;
		}

		// Token: 0x06002E22 RID: 11810 RVA: 0x000B0F7C File Offset: 0x000AF17C
		[SecurityCritical]
		internal unsafe static string CreateString(sbyte* pStrings, uint index)
		{
			if (*pStrings == 124)
			{
				int num = 1;
				int num2 = 1;
				for (;;)
				{
					sbyte b = pStrings[num2];
					if (b == 124 || b == 0)
					{
						if (index == 0U)
						{
							break;
						}
						index -= 1U;
						num = num2 + 1;
						if (b == 0)
						{
							goto IL_37;
						}
					}
					num2++;
				}
				return new string(pStrings, num, num2 - num);
				IL_37:
				throw new ArgumentException("pStrings");
			}
			return new string(pStrings);
		}

		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x06002E23 RID: 11811 RVA: 0x000B0FD1 File Offset: 0x000AF1D1
		public unsafe string WebName
		{
			[SecuritySafeCritical]
			get
			{
				if (this.m_webName == null)
				{
					this.m_webName = CodePageDataItem.CreateString(EncodingTable.codePageDataPtr[this.m_dataIndex].Names, 0U);
				}
				return this.m_webName;
			}
		}

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x06002E24 RID: 11812 RVA: 0x000B1006 File Offset: 0x000AF206
		public virtual int UIFamilyCodePage
		{
			get
			{
				return this.m_uiFamilyCodePage;
			}
		}

		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x06002E25 RID: 11813 RVA: 0x000B100E File Offset: 0x000AF20E
		public unsafe string HeaderName
		{
			[SecuritySafeCritical]
			get
			{
				if (this.m_headerName == null)
				{
					this.m_headerName = CodePageDataItem.CreateString(EncodingTable.codePageDataPtr[this.m_dataIndex].Names, 1U);
				}
				return this.m_headerName;
			}
		}

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x06002E26 RID: 11814 RVA: 0x000B1043 File Offset: 0x000AF243
		public unsafe string BodyName
		{
			[SecuritySafeCritical]
			get
			{
				if (this.m_bodyName == null)
				{
					this.m_bodyName = CodePageDataItem.CreateString(EncodingTable.codePageDataPtr[this.m_dataIndex].Names, 2U);
				}
				return this.m_bodyName;
			}
		}

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x06002E27 RID: 11815 RVA: 0x000B1078 File Offset: 0x000AF278
		public uint Flags
		{
			get
			{
				return this.m_flags;
			}
		}

		// Token: 0x04001354 RID: 4948
		internal int m_dataIndex;

		// Token: 0x04001355 RID: 4949
		internal int m_uiFamilyCodePage;

		// Token: 0x04001356 RID: 4950
		internal string m_webName;

		// Token: 0x04001357 RID: 4951
		internal string m_headerName;

		// Token: 0x04001358 RID: 4952
		internal string m_bodyName;

		// Token: 0x04001359 RID: 4953
		internal uint m_flags;
	}
}
