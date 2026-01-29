using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Security;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020009AA RID: 2474
	internal sealed class MapToDictionaryAdapter
	{
		// Token: 0x060062F4 RID: 25332 RVA: 0x00150ADC File Offset: 0x0014ECDC
		private MapToDictionaryAdapter()
		{
		}

		// Token: 0x060062F5 RID: 25333 RVA: 0x00150AE4 File Offset: 0x0014ECE4
		[SecurityCritical]
		internal V Indexer_Get<K, V>(K key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			IMap<K, V> this2 = JitHelpers.UnsafeCast<IMap<K, V>>(this);
			return MapToDictionaryAdapter.Lookup<K, V>(this2, key);
		}

		// Token: 0x060062F6 RID: 25334 RVA: 0x00150B14 File Offset: 0x0014ED14
		[SecurityCritical]
		internal void Indexer_Set<K, V>(K key, V value)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			IMap<K, V> this2 = JitHelpers.UnsafeCast<IMap<K, V>>(this);
			MapToDictionaryAdapter.Insert<K, V>(this2, key, value);
		}

		// Token: 0x060062F7 RID: 25335 RVA: 0x00150B44 File Offset: 0x0014ED44
		[SecurityCritical]
		internal ICollection<K> Keys<K, V>()
		{
			IMap<K, V> map = JitHelpers.UnsafeCast<IMap<K, V>>(this);
			IDictionary<K, V> dictionary = (IDictionary<!!0, !!1>)map;
			return new DictionaryKeyCollection<!!0, !!1>(dictionary);
		}

		// Token: 0x060062F8 RID: 25336 RVA: 0x00150B68 File Offset: 0x0014ED68
		[SecurityCritical]
		internal ICollection<V> Values<K, V>()
		{
			IMap<K, V> map = JitHelpers.UnsafeCast<IMap<K, V>>(this);
			IDictionary<K, V> dictionary = (IDictionary<!!0, !!1>)map;
			return new DictionaryValueCollection<!!0, !!1>(dictionary);
		}

		// Token: 0x060062F9 RID: 25337 RVA: 0x00150B8C File Offset: 0x0014ED8C
		[SecurityCritical]
		internal bool ContainsKey<K, V>(K key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			IMap<K, V> map = JitHelpers.UnsafeCast<IMap<K, V>>(this);
			return map.HasKey(key);
		}

		// Token: 0x060062FA RID: 25338 RVA: 0x00150BBC File Offset: 0x0014EDBC
		[SecurityCritical]
		internal void Add<K, V>(K key, V value)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (this.ContainsKey<K, V>(key))
			{
				throw new ArgumentException(Environment.GetResourceString("Argument_AddingDuplicate"));
			}
			IMap<K, V> this2 = JitHelpers.UnsafeCast<IMap<K, V>>(this);
			MapToDictionaryAdapter.Insert<K, V>(this2, key, value);
		}

		// Token: 0x060062FB RID: 25339 RVA: 0x00150C08 File Offset: 0x0014EE08
		[SecurityCritical]
		internal bool Remove<K, V>(K key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			IMap<K, V> map = JitHelpers.UnsafeCast<IMap<K, V>>(this);
			if (!map.HasKey(key))
			{
				return false;
			}
			bool result;
			try
			{
				map.Remove(key);
				result = true;
			}
			catch (Exception ex)
			{
				if (-2147483637 != ex._HResult)
				{
					throw;
				}
				result = false;
			}
			return result;
		}

		// Token: 0x060062FC RID: 25340 RVA: 0x00150C6C File Offset: 0x0014EE6C
		[SecurityCritical]
		internal bool TryGetValue<K, V>(K key, out V value)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			IMap<K, V> map = JitHelpers.UnsafeCast<IMap<K, V>>(this);
			if (!map.HasKey(key))
			{
				value = default(!!1);
				return false;
			}
			bool result;
			try
			{
				value = MapToDictionaryAdapter.Lookup<K, V>(map, key);
				result = true;
			}
			catch (KeyNotFoundException)
			{
				value = default(!!1);
				result = false;
			}
			return result;
		}

		// Token: 0x060062FD RID: 25341 RVA: 0x00150CD4 File Offset: 0x0014EED4
		private static V Lookup<K, V>(IMap<K, V> _this, K key)
		{
			V result;
			try
			{
				result = _this.Lookup(key);
			}
			catch (Exception ex)
			{
				if (-2147483637 == ex._HResult)
				{
					throw new KeyNotFoundException(Environment.GetResourceString("Arg_KeyNotFound"));
				}
				throw;
			}
			return result;
		}

		// Token: 0x060062FE RID: 25342 RVA: 0x00150D1C File Offset: 0x0014EF1C
		private static bool Insert<K, V>(IMap<K, V> _this, K key, V value)
		{
			return _this.Insert(key, value);
		}
	}
}
