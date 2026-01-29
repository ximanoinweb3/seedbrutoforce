using System;
using System.Reflection;
using System.Security;

namespace System.Runtime.Remoting.Metadata
{
	// Token: 0x020007A6 RID: 1958
	internal class RemotingTypeCachedData : RemotingCachedData
	{
		// Token: 0x060055A9 RID: 21929 RVA: 0x0012FA03 File Offset: 0x0012DC03
		internal RemotingTypeCachedData(RuntimeType ri)
		{
			this.RI = ri;
		}

		// Token: 0x060055AA RID: 21930 RVA: 0x0012FA14 File Offset: 0x0012DC14
		internal override SoapAttribute GetSoapAttributeNoLock()
		{
			object[] customAttributes = this.RI.GetCustomAttributes(typeof(SoapTypeAttribute), true);
			SoapAttribute soapAttribute;
			if (customAttributes != null && customAttributes.Length != 0)
			{
				soapAttribute = (SoapAttribute)customAttributes[0];
			}
			else
			{
				soapAttribute = new SoapTypeAttribute();
			}
			soapAttribute.SetReflectInfo(this.RI);
			return soapAttribute;
		}

		// Token: 0x060055AB RID: 21931 RVA: 0x0012FA60 File Offset: 0x0012DC60
		internal MethodBase GetLastCalledMethod(string newMeth)
		{
			RemotingTypeCachedData.LastCalledMethodClass lastMethodCalled = this._lastMethodCalled;
			if (lastMethodCalled == null)
			{
				return null;
			}
			string methodName = lastMethodCalled.methodName;
			MethodBase mb = lastMethodCalled.MB;
			if (mb == null || methodName == null)
			{
				return null;
			}
			if (methodName.Equals(newMeth))
			{
				return mb;
			}
			return null;
		}

		// Token: 0x060055AC RID: 21932 RVA: 0x0012FAA4 File Offset: 0x0012DCA4
		internal void SetLastCalledMethod(string newMethName, MethodBase newMB)
		{
			this._lastMethodCalled = new RemotingTypeCachedData.LastCalledMethodClass
			{
				methodName = newMethName,
				MB = newMB
			};
		}

		// Token: 0x17000E28 RID: 3624
		// (get) Token: 0x060055AD RID: 21933 RVA: 0x0012FACC File Offset: 0x0012DCCC
		internal TypeInfo TypeInfo
		{
			[SecurityCritical]
			get
			{
				if (this._typeInfo == null)
				{
					this._typeInfo = new TypeInfo(this.RI);
				}
				return this._typeInfo;
			}
		}

		// Token: 0x17000E29 RID: 3625
		// (get) Token: 0x060055AE RID: 21934 RVA: 0x0012FAED File Offset: 0x0012DCED
		internal string QualifiedTypeName
		{
			[SecurityCritical]
			get
			{
				if (this._qualifiedTypeName == null)
				{
					this._qualifiedTypeName = RemotingServices.DetermineDefaultQualifiedTypeName(this.RI);
				}
				return this._qualifiedTypeName;
			}
		}

		// Token: 0x17000E2A RID: 3626
		// (get) Token: 0x060055AF RID: 21935 RVA: 0x0012FB0E File Offset: 0x0012DD0E
		internal string AssemblyName
		{
			get
			{
				if (this._assemblyName == null)
				{
					this._assemblyName = this.RI.Module.Assembly.FullName;
				}
				return this._assemblyName;
			}
		}

		// Token: 0x17000E2B RID: 3627
		// (get) Token: 0x060055B0 RID: 21936 RVA: 0x0012FB39 File Offset: 0x0012DD39
		internal string SimpleAssemblyName
		{
			[SecurityCritical]
			get
			{
				if (this._simpleAssemblyName == null)
				{
					this._simpleAssemblyName = this.RI.GetRuntimeAssembly().GetSimpleName();
				}
				return this._simpleAssemblyName;
			}
		}

		// Token: 0x040026FD RID: 9981
		private RuntimeType RI;

		// Token: 0x040026FE RID: 9982
		private RemotingTypeCachedData.LastCalledMethodClass _lastMethodCalled;

		// Token: 0x040026FF RID: 9983
		private TypeInfo _typeInfo;

		// Token: 0x04002700 RID: 9984
		private string _qualifiedTypeName;

		// Token: 0x04002701 RID: 9985
		private string _assemblyName;

		// Token: 0x04002702 RID: 9986
		private string _simpleAssemblyName;

		// Token: 0x02000C36 RID: 3126
		private class LastCalledMethodClass
		{
			// Token: 0x040036EE RID: 14062
			public string methodName;

			// Token: 0x040036EF RID: 14063
			public MethodBase MB;
		}
	}
}
