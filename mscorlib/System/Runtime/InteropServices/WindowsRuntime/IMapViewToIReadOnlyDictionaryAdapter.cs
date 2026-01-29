using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Security;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020009B7 RID: 2487
	[DebuggerDisplay("Count = {Count}")]
	internal sealed class IMapViewToIReadOnlyDictionaryAdapter
	{
		// Token: 0x0600635B RID: 25435 RVA: 0x0015200A File Offset: 0x0015020A
		private IMapViewToIReadOnlyDictionaryAdapter()
		{
		}

		// Token: 0x0600635C RID: 25436 RVA: 0x00152014 File Offset: 0x00150214
		[SecurityCritical]
		internal V Indexer_Get<K, V>(K key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			IMapView<K, V> this2 = JitHelpers.UnsafeCast<IMapView<K, V>>(this);
			return IMapViewToIReadOnlyDictionaryAdapter.Lookup<K, V>(this2, key);
		}

		// Token: 0x0600635D RID: 25437 RVA: 0x00152044 File Offset: 0x00150244
		[SecurityCritical]
		internal IEnumerable<K> Keys<K, V>()
		{
			IMapView<K, V> mapView = JitHelpers.UnsafeCast<IMapView<K, V>>(this);
			IReadOnlyDictionary<K, V> dictionary = (IReadOnlyDictionary<!!0, !!1>)mapView;
			return new ReadOnlyDictionaryKeyCollection<!!0, !!1>(dictionary);
		}

		// Token: 0x0600635E RID: 25438 RVA: 0x00152068 File Offset: 0x00150268
		[SecurityCritical]
		internal IEnumerable<V> Values<K, V>()
		{
			IMapView<K, V> mapView = JitHelpers.UnsafeCast<IMapView<K, V>>(this);
			IReadOnlyDictionary<K, V> dictionary = (IReadOnlyDictionary<!!0, !!1>)mapView;
			return new ReadOnlyDictionaryValueCollection<!!0, !!1>(dictionary);
		}

		// Token: 0x0600635F RID: 25439 RVA: 0x0015208C File Offset: 0x0015028C
		[SecurityCritical]
		internal bool ContainsKey<K, V>(K key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			IMapView<K, V> mapView = JitHelpers.UnsafeCast<IMapView<K, V>>(this);
			return mapView.HasKey(key);
		}

		// Token: 0x06006360 RID: 25440 RVA: 0x001520BC File Offset: 0x001502BC
		[SecurityCritical]
		internal bool TryGetValue<K, V>(K key, out V value)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			IMapView<K, V> mapView = JitHelpers.UnsafeCast<IMapView<K, V>>(this);
			if (!mapView.HasKey(key))
			{
				value = default(!!1);
				return false;
			}
			bool result;
			try
			{
				value = mapView.Lookup(key);
				result = true;
			}
			catch (Exception ex)
			{
				if (-2147483637 != ex._HResult)
				{
					throw;
				}
				value = default(!!1);
				result = false;
			}
			return result;
		}

		// Token: 0x06006361 RID: 25441 RVA: 0x00152134 File Offset: 0x00150334
		private static V Lookup<K, V>(IMapView<K, V> _this, K key)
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
	}
}
