using System;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters;
using System.Security;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x02000840 RID: 2112
	[Serializable]
	internal class SerializationMonkey : ISerializable, IFieldInfo
	{
		// Token: 0x06005A9F RID: 23199 RVA: 0x0013D6D1 File Offset: 0x0013B8D1
		[SecurityCritical]
		internal SerializationMonkey(SerializationInfo info, StreamingContext ctx)
		{
			this._obj.RootSetObjectData(info, ctx);
		}

		// Token: 0x06005AA0 RID: 23200 RVA: 0x0013D6E6 File Offset: 0x0013B8E6
		[SecurityCritical]
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_Method"));
		}

		// Token: 0x17000F8F RID: 3983
		// (get) Token: 0x06005AA1 RID: 23201 RVA: 0x0013D6F7 File Offset: 0x0013B8F7
		// (set) Token: 0x06005AA2 RID: 23202 RVA: 0x0013D6FF File Offset: 0x0013B8FF
		public string[] FieldNames
		{
			[SecurityCritical]
			get
			{
				return this.fieldNames;
			}
			[SecurityCritical]
			set
			{
				this.fieldNames = value;
			}
		}

		// Token: 0x17000F90 RID: 3984
		// (get) Token: 0x06005AA3 RID: 23203 RVA: 0x0013D708 File Offset: 0x0013B908
		// (set) Token: 0x06005AA4 RID: 23204 RVA: 0x0013D710 File Offset: 0x0013B910
		public Type[] FieldTypes
		{
			[SecurityCritical]
			get
			{
				return this.fieldTypes;
			}
			[SecurityCritical]
			set
			{
				this.fieldTypes = value;
			}
		}

		// Token: 0x040028C4 RID: 10436
		internal ISerializationRootObject _obj;

		// Token: 0x040028C5 RID: 10437
		internal string[] fieldNames;

		// Token: 0x040028C6 RID: 10438
		internal Type[] fieldTypes;
	}
}
