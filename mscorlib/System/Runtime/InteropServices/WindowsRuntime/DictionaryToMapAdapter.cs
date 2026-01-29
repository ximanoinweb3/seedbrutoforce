using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Security;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020009AE RID: 2478
	internal sealed class DictionaryToMapAdapter
	{
		// Token: 0x06006318 RID: 25368 RVA: 0x00151353 File Offset: 0x0014F553
		private DictionaryToMapAdapter()
		{
		}

		// Token: 0x06006319 RID: 25369 RVA: 0x0015135C File Offset: 0x0014F55C
		[SecurityCritical]
		internal V Lookup<K, V>(K key)
		{
			IDictionary<K, V> dictionary = JitHelpers.UnsafeCast<IDictionary<K, V>>(this);
			V result;
			if (!dictionary.TryGetValue(key, out result))
			{
				Exception ex = new KeyNotFoundException(Environment.GetResourceString("Arg_KeyNotFound"));
				ex.SetErrorCode(-2147483637);
				throw ex;
			}
			return result;
		}

		// Token: 0x0600631A RID: 25370 RVA: 0x0015139C File Offset: 0x0014F59C
		[SecurityCritical]
		internal uint Size<K, V>()
		{
			IDictionary<K, V> dictionary = JitHelpers.UnsafeCast<IDictionary<K, V>>(this);
			return (uint)dictionary.Count;
		}

		// Token: 0x0600631B RID: 25371 RVA: 0x001513B8 File Offset: 0x0014F5B8
		[SecurityCritical]
		internal bool HasKey<K, V>(K key)
		{
			IDictionary<K, V> dictionary = JitHelpers.UnsafeCast<IDictionary<K, V>>(this);
			return dictionary.ContainsKey(key);
		}

		// Token: 0x0600631C RID: 25372 RVA: 0x001513D4 File Offset: 0x0014F5D4
		[SecurityCritical]
		internal IReadOnlyDictionary<K, V> GetView<K, V>()
		{
			IDictionary<K, V> dictionary = JitHelpers.UnsafeCast<IDictionary<K, V>>(this);
			IReadOnlyDictionary<K, V> readOnlyDictionary = dictionary as IReadOnlyDictionary<!!0, !!1>;
			if (readOnlyDictionary == null)
			{
				readOnlyDictionary = new ReadOnlyDictionary<!!0, !!1>(dictionary);
			}
			return readOnlyDictionary;
		}

		// Token: 0x0600631D RID: 25373 RVA: 0x001513FC File Offset: 0x0014F5FC
		[SecurityCritical]
		internal bool Insert<K, V>(K key, V value)
		{
			IDictionary<K, V> dictionary = JitHelpers.UnsafeCast<IDictionary<K, V>>(this);
			bool result = dictionary.ContainsKey(key);
			dictionary[key] = value;
			return result;
		}

		// Token: 0x0600631E RID: 25374 RVA: 0x00151424 File Offset: 0x0014F624
		[SecurityCritical]
		internal void Remove<K, V>(K key)
		{
			IDictionary<K, V> dictionary = JitHelpers.UnsafeCast<IDictionary<K, V>>(this);
			if (!dictionary.Remove(key))
			{
				Exception ex = new KeyNotFoundException(Environment.GetResourceString("Arg_KeyNotFound"));
				ex.SetErrorCode(-2147483637);
				throw ex;
			}
		}

		// Token: 0x0600631F RID: 25375 RVA: 0x00151460 File Offset: 0x0014F660
		[SecurityCritical]
		internal void Clear<K, V>()
		{
			IDictionary<K, V> dictionary = JitHelpers.UnsafeCast<IDictionary<K, V>>(this);
			dictionary.Clear();
		}
	}
}
