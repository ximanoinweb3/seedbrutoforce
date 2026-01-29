using System;
using System.Collections;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Resources
{
	// Token: 0x0200036D RID: 877
	[ComVisible(true)]
	[Serializable]
	public class ResourceSet : IDisposable, IEnumerable
	{
		// Token: 0x06002C41 RID: 11329 RVA: 0x000A8B19 File Offset: 0x000A6D19
		protected ResourceSet()
		{
			this.CommonInit();
		}

		// Token: 0x06002C42 RID: 11330 RVA: 0x000A8B27 File Offset: 0x000A6D27
		internal ResourceSet(bool junk)
		{
		}

		// Token: 0x06002C43 RID: 11331 RVA: 0x000A8B2F File Offset: 0x000A6D2F
		public ResourceSet(string fileName)
		{
			this.Reader = new ResourceReader(fileName);
			this.CommonInit();
			this.ReadResources();
		}

		// Token: 0x06002C44 RID: 11332 RVA: 0x000A8B4F File Offset: 0x000A6D4F
		[SecurityCritical]
		public ResourceSet(Stream stream)
		{
			this.Reader = new ResourceReader(stream);
			this.CommonInit();
			this.ReadResources();
		}

		// Token: 0x06002C45 RID: 11333 RVA: 0x000A8B6F File Offset: 0x000A6D6F
		public ResourceSet(IResourceReader reader)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			this.Reader = reader;
			this.CommonInit();
			this.ReadResources();
		}

		// Token: 0x06002C46 RID: 11334 RVA: 0x000A8B98 File Offset: 0x000A6D98
		private void CommonInit()
		{
			this.Table = new Hashtable();
		}

		// Token: 0x06002C47 RID: 11335 RVA: 0x000A8BA5 File Offset: 0x000A6DA5
		public virtual void Close()
		{
			this.Dispose(true);
		}

		// Token: 0x06002C48 RID: 11336 RVA: 0x000A8BB0 File Offset: 0x000A6DB0
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				IResourceReader reader = this.Reader;
				this.Reader = null;
				if (reader != null)
				{
					reader.Close();
				}
			}
			this.Reader = null;
			this._caseInsensitiveTable = null;
			this.Table = null;
		}

		// Token: 0x06002C49 RID: 11337 RVA: 0x000A8BEC File Offset: 0x000A6DEC
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06002C4A RID: 11338 RVA: 0x000A8BF5 File Offset: 0x000A6DF5
		public virtual Type GetDefaultReader()
		{
			return typeof(ResourceReader);
		}

		// Token: 0x06002C4B RID: 11339 RVA: 0x000A8C01 File Offset: 0x000A6E01
		public virtual Type GetDefaultWriter()
		{
			return typeof(ResourceWriter);
		}

		// Token: 0x06002C4C RID: 11340 RVA: 0x000A8C0D File Offset: 0x000A6E0D
		[ComVisible(false)]
		public virtual IDictionaryEnumerator GetEnumerator()
		{
			return this.GetEnumeratorHelper();
		}

		// Token: 0x06002C4D RID: 11341 RVA: 0x000A8C15 File Offset: 0x000A6E15
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumeratorHelper();
		}

		// Token: 0x06002C4E RID: 11342 RVA: 0x000A8C20 File Offset: 0x000A6E20
		private IDictionaryEnumerator GetEnumeratorHelper()
		{
			Hashtable table = this.Table;
			if (table == null)
			{
				throw new ObjectDisposedException(null, Environment.GetResourceString("ObjectDisposed_ResourceSet"));
			}
			return table.GetEnumerator();
		}

		// Token: 0x06002C4F RID: 11343 RVA: 0x000A8C50 File Offset: 0x000A6E50
		public virtual string GetString(string name)
		{
			object objectInternal = this.GetObjectInternal(name);
			string result;
			try
			{
				result = (string)objectInternal;
			}
			catch (InvalidCastException)
			{
				throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_ResourceNotString_Name", new object[]
				{
					name
				}));
			}
			return result;
		}

		// Token: 0x06002C50 RID: 11344 RVA: 0x000A8C9C File Offset: 0x000A6E9C
		public virtual string GetString(string name, bool ignoreCase)
		{
			object obj = this.GetObjectInternal(name);
			string text;
			try
			{
				text = (string)obj;
			}
			catch (InvalidCastException)
			{
				throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_ResourceNotString_Name", new object[]
				{
					name
				}));
			}
			if (text != null || !ignoreCase)
			{
				return text;
			}
			obj = this.GetCaseInsensitiveObjectInternal(name);
			string result;
			try
			{
				result = (string)obj;
			}
			catch (InvalidCastException)
			{
				throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_ResourceNotString_Name", new object[]
				{
					name
				}));
			}
			return result;
		}

		// Token: 0x06002C51 RID: 11345 RVA: 0x000A8D28 File Offset: 0x000A6F28
		public virtual object GetObject(string name)
		{
			return this.GetObjectInternal(name);
		}

		// Token: 0x06002C52 RID: 11346 RVA: 0x000A8D34 File Offset: 0x000A6F34
		public virtual object GetObject(string name, bool ignoreCase)
		{
			object objectInternal = this.GetObjectInternal(name);
			if (objectInternal != null || !ignoreCase)
			{
				return objectInternal;
			}
			return this.GetCaseInsensitiveObjectInternal(name);
		}

		// Token: 0x06002C53 RID: 11347 RVA: 0x000A8D58 File Offset: 0x000A6F58
		protected virtual void ReadResources()
		{
			IDictionaryEnumerator enumerator = this.Reader.GetEnumerator();
			while (enumerator.MoveNext())
			{
				object value = enumerator.Value;
				this.Table.Add(enumerator.Key, value);
			}
		}

		// Token: 0x06002C54 RID: 11348 RVA: 0x000A8D94 File Offset: 0x000A6F94
		private object GetObjectInternal(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			Hashtable table = this.Table;
			if (table == null)
			{
				throw new ObjectDisposedException(null, Environment.GetResourceString("ObjectDisposed_ResourceSet"));
			}
			return table[name];
		}

		// Token: 0x06002C55 RID: 11349 RVA: 0x000A8DD4 File Offset: 0x000A6FD4
		private object GetCaseInsensitiveObjectInternal(string name)
		{
			Hashtable table = this.Table;
			if (table == null)
			{
				throw new ObjectDisposedException(null, Environment.GetResourceString("ObjectDisposed_ResourceSet"));
			}
			Hashtable hashtable = this._caseInsensitiveTable;
			if (hashtable == null)
			{
				hashtable = new Hashtable(StringComparer.OrdinalIgnoreCase);
				IDictionaryEnumerator enumerator = table.GetEnumerator();
				while (enumerator.MoveNext())
				{
					hashtable.Add(enumerator.Key, enumerator.Value);
				}
				this._caseInsensitiveTable = hashtable;
			}
			return hashtable[name];
		}

		// Token: 0x040011B0 RID: 4528
		[NonSerialized]
		protected IResourceReader Reader;

		// Token: 0x040011B1 RID: 4529
		protected Hashtable Table;

		// Token: 0x040011B2 RID: 4530
		private Hashtable _caseInsensitiveTable;
	}
}
