using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x0200058A RID: 1418
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public sealed class AssemblyCompanyAttribute : Attribute
	{
		// Token: 0x0600432F RID: 17199 RVA: 0x000F7935 File Offset: 0x000F5B35
		[__DynamicallyInvokable]
		public AssemblyCompanyAttribute(string company)
		{
			this.m_company = company;
		}

		// Token: 0x170009FB RID: 2555
		// (get) Token: 0x06004330 RID: 17200 RVA: 0x000F7944 File Offset: 0x000F5B44
		[__DynamicallyInvokable]
		public string Company
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_company;
			}
		}

		// Token: 0x04001B45 RID: 6981
		private string m_company;
	}
}
