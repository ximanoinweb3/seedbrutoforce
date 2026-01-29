using System;

namespace System.Runtime.Serialization
{
	// Token: 0x02000723 RID: 1827
	internal class ObjectHolderList
	{
		// Token: 0x06005198 RID: 20888 RVA: 0x0011E35A File Offset: 0x0011C55A
		internal ObjectHolderList() : this(8)
		{
		}

		// Token: 0x06005199 RID: 20889 RVA: 0x0011E363 File Offset: 0x0011C563
		internal ObjectHolderList(int startingSize)
		{
			this.m_count = 0;
			this.m_values = new ObjectHolder[startingSize];
		}

		// Token: 0x0600519A RID: 20890 RVA: 0x0011E380 File Offset: 0x0011C580
		internal virtual void Add(ObjectHolder value)
		{
			if (this.m_count == this.m_values.Length)
			{
				this.EnlargeArray();
			}
			ObjectHolder[] values = this.m_values;
			int count = this.m_count;
			this.m_count = count + 1;
			values[count] = value;
		}

		// Token: 0x0600519B RID: 20891 RVA: 0x0011E3BC File Offset: 0x0011C5BC
		internal ObjectHolderListEnumerator GetFixupEnumerator()
		{
			return new ObjectHolderListEnumerator(this, true);
		}

		// Token: 0x0600519C RID: 20892 RVA: 0x0011E3C8 File Offset: 0x0011C5C8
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
			ObjectHolder[] array = new ObjectHolder[num];
			Array.Copy(this.m_values, array, this.m_count);
			this.m_values = array;
		}

		// Token: 0x17000D96 RID: 3478
		// (get) Token: 0x0600519D RID: 20893 RVA: 0x0011E422 File Offset: 0x0011C622
		internal int Version
		{
			get
			{
				return this.m_count;
			}
		}

		// Token: 0x17000D97 RID: 3479
		// (get) Token: 0x0600519E RID: 20894 RVA: 0x0011E42A File Offset: 0x0011C62A
		internal int Count
		{
			get
			{
				return this.m_count;
			}
		}

		// Token: 0x040023F2 RID: 9202
		internal const int DefaultInitialSize = 8;

		// Token: 0x040023F3 RID: 9203
		internal ObjectHolder[] m_values;

		// Token: 0x040023F4 RID: 9204
		internal int m_count;
	}
}
