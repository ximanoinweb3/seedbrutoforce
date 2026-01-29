using System;

namespace System.Runtime.Serialization
{
	// Token: 0x02000722 RID: 1826
	[Serializable]
	internal class LongList
	{
		// Token: 0x0600518F RID: 20879 RVA: 0x0011E1DE File Offset: 0x0011C3DE
		internal LongList() : this(2)
		{
		}

		// Token: 0x06005190 RID: 20880 RVA: 0x0011E1E7 File Offset: 0x0011C3E7
		internal LongList(int startingSize)
		{
			this.m_count = 0;
			this.m_totalItems = 0;
			this.m_values = new long[startingSize];
		}

		// Token: 0x06005191 RID: 20881 RVA: 0x0011E20C File Offset: 0x0011C40C
		internal void Add(long value)
		{
			if (this.m_totalItems == this.m_values.Length)
			{
				this.EnlargeArray();
			}
			long[] values = this.m_values;
			int totalItems = this.m_totalItems;
			this.m_totalItems = totalItems + 1;
			values[totalItems] = value;
			this.m_count++;
		}

		// Token: 0x17000D94 RID: 3476
		// (get) Token: 0x06005192 RID: 20882 RVA: 0x0011E256 File Offset: 0x0011C456
		internal int Count
		{
			get
			{
				return this.m_count;
			}
		}

		// Token: 0x06005193 RID: 20883 RVA: 0x0011E25E File Offset: 0x0011C45E
		internal void StartEnumeration()
		{
			this.m_currentItem = -1;
		}

		// Token: 0x06005194 RID: 20884 RVA: 0x0011E268 File Offset: 0x0011C468
		internal bool MoveNext()
		{
			int num;
			do
			{
				num = this.m_currentItem + 1;
				this.m_currentItem = num;
			}
			while (num < this.m_totalItems && this.m_values[this.m_currentItem] == -1L);
			return this.m_currentItem != this.m_totalItems;
		}

		// Token: 0x17000D95 RID: 3477
		// (get) Token: 0x06005195 RID: 20885 RVA: 0x0011E2B0 File Offset: 0x0011C4B0
		internal long Current
		{
			get
			{
				return this.m_values[this.m_currentItem];
			}
		}

		// Token: 0x06005196 RID: 20886 RVA: 0x0011E2C0 File Offset: 0x0011C4C0
		internal bool RemoveElement(long value)
		{
			int num = 0;
			while (num < this.m_totalItems && this.m_values[num] != value)
			{
				num++;
			}
			if (num == this.m_totalItems)
			{
				return false;
			}
			this.m_values[num] = -1L;
			return true;
		}

		// Token: 0x06005197 RID: 20887 RVA: 0x0011E300 File Offset: 0x0011C500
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
			long[] array = new long[num];
			Array.Copy(this.m_values, array, this.m_count);
			this.m_values = array;
		}

		// Token: 0x040023ED RID: 9197
		private const int InitialSize = 2;

		// Token: 0x040023EE RID: 9198
		private long[] m_values;

		// Token: 0x040023EF RID: 9199
		private int m_count;

		// Token: 0x040023F0 RID: 9200
		private int m_totalItems;

		// Token: 0x040023F1 RID: 9201
		private int m_currentItem;
	}
}
