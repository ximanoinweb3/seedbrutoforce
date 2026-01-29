using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000419 RID: 1049
	internal class EventPayload : IDictionary<string, object>, ICollection<KeyValuePair<string, object>>, IEnumerable<KeyValuePair<string, object>>, IEnumerable
	{
		// Token: 0x060034E5 RID: 13541 RVA: 0x000CD9D1 File Offset: 0x000CBBD1
		internal EventPayload(List<string> payloadNames, List<object> payloadValues)
		{
			this.m_names = payloadNames;
			this.m_values = payloadValues;
		}

		// Token: 0x170007E7 RID: 2023
		// (get) Token: 0x060034E6 RID: 13542 RVA: 0x000CD9E7 File Offset: 0x000CBBE7
		public ICollection<string> Keys
		{
			get
			{
				return this.m_names;
			}
		}

		// Token: 0x170007E8 RID: 2024
		// (get) Token: 0x060034E7 RID: 13543 RVA: 0x000CD9EF File Offset: 0x000CBBEF
		public ICollection<object> Values
		{
			get
			{
				return this.m_values;
			}
		}

		// Token: 0x170007E9 RID: 2025
		public object this[string key]
		{
			get
			{
				if (key == null)
				{
					throw new ArgumentNullException("key");
				}
				int num = 0;
				foreach (string a in this.m_names)
				{
					if (a == key)
					{
						return this.m_values[num];
					}
					num++;
				}
				throw new KeyNotFoundException();
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x060034EA RID: 13546 RVA: 0x000CDA7F File Offset: 0x000CBC7F
		public void Add(string key, object value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060034EB RID: 13547 RVA: 0x000CDA86 File Offset: 0x000CBC86
		public void Add(KeyValuePair<string, object> payloadEntry)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060034EC RID: 13548 RVA: 0x000CDA8D File Offset: 0x000CBC8D
		public void Clear()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060034ED RID: 13549 RVA: 0x000CDA94 File Offset: 0x000CBC94
		public bool Contains(KeyValuePair<string, object> entry)
		{
			return this.ContainsKey(entry.Key);
		}

		// Token: 0x060034EE RID: 13550 RVA: 0x000CDAA4 File Offset: 0x000CBCA4
		public bool ContainsKey(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			foreach (string a in this.m_names)
			{
				if (a == key)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x170007EA RID: 2026
		// (get) Token: 0x060034EF RID: 13551 RVA: 0x000CDB10 File Offset: 0x000CBD10
		public int Count
		{
			get
			{
				return this.m_names.Count;
			}
		}

		// Token: 0x170007EB RID: 2027
		// (get) Token: 0x060034F0 RID: 13552 RVA: 0x000CDB1D File Offset: 0x000CBD1D
		public bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060034F1 RID: 13553 RVA: 0x000CDB20 File Offset: 0x000CBD20
		public IEnumerator<KeyValuePair<string, object>> GetEnumerator()
		{
			int num;
			for (int i = 0; i < this.Keys.Count; i = num + 1)
			{
				yield return new KeyValuePair<string, object>(this.m_names[i], this.m_values[i]);
				num = i;
			}
			yield break;
		}

		// Token: 0x060034F2 RID: 13554 RVA: 0x000CDB30 File Offset: 0x000CBD30
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<KeyValuePair<string, object>>)this).GetEnumerator();
		}

		// Token: 0x060034F3 RID: 13555 RVA: 0x000CDB45 File Offset: 0x000CBD45
		public void CopyTo(KeyValuePair<string, object>[] payloadEntries, int count)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060034F4 RID: 13556 RVA: 0x000CDB4C File Offset: 0x000CBD4C
		public bool Remove(string key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060034F5 RID: 13557 RVA: 0x000CDB53 File Offset: 0x000CBD53
		public bool Remove(KeyValuePair<string, object> entry)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060034F6 RID: 13558 RVA: 0x000CDB5C File Offset: 0x000CBD5C
		public bool TryGetValue(string key, out object value)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			int num = 0;
			foreach (string a in this.m_names)
			{
				if (a == key)
				{
					value = this.m_values[num];
					return true;
				}
				num++;
			}
			value = null;
			return false;
		}

		// Token: 0x04001774 RID: 6004
		private List<string> m_names;

		// Token: 0x04001775 RID: 6005
		private List<object> m_values;
	}
}
