using System;

namespace System.Runtime.Serialization
{
	// Token: 0x02000721 RID: 1825
	[Serializable]
	internal class FixupHolderList
	{
		// Token: 0x0600518A RID: 20874 RVA: 0x0011E0CF File Offset: 0x0011C2CF
		internal FixupHolderList() : this(2)
		{
		}

		// Token: 0x0600518B RID: 20875 RVA: 0x0011E0D8 File Offset: 0x0011C2D8
		internal FixupHolderList(int startingSize)
		{
			this.m_count = 0;
			this.m_values = new FixupHolder[startingSize];
		}

		// Token: 0x0600518C RID: 20876 RVA: 0x0011E0F4 File Offset: 0x0011C2F4
		internal virtual void Add(long id, object fixupInfo)
		{
			if (this.m_count == this.m_values.Length)
			{
				this.EnlargeArray();
			}
			this.m_values[this.m_count].m_id = id;
			FixupHolder[] values = this.m_values;
			int count = this.m_count;
			this.m_count = count + 1;
			values[count].m_fixupInfo = fixupInfo;
		}

		// Token: 0x0600518D RID: 20877 RVA: 0x0011E148 File Offset: 0x0011C348
		internal virtual void Add(FixupHolder fixup)
		{
			if (this.m_count == this.m_values.Length)
			{
				this.EnlargeArray();
			}
			FixupHolder[] values = this.m_values;
			int count = this.m_count;
			this.m_count = count + 1;
			values[count] = fixup;
		}

		// Token: 0x0600518E RID: 20878 RVA: 0x0011E184 File Offset: 0x0011C384
		private void EnlargeArray()
		{
			int num = this.m_values.Length * 2;
			if (num < 0)
			{
				if (num == 2147483647)
				{
					throw new SerializationException(Environment.GetResourceString("Serialization_TooManyElements"));
				}
				num = int.MaxValue;
			}
			FixupHolder[] array = new FixupHolder[num];
			Array.Copy(this.m_values, array, this.m_count);
			this.m_values = array;
		}

		// Token: 0x040023EA RID: 9194
		internal const int InitialSize = 2;

		// Token: 0x040023EB RID: 9195
		internal FixupHolder[] m_values;

		// Token: 0x040023EC RID: 9196
		internal int m_count;
	}
}
