using System;
using System.Deployment.Internal.Isolation.Manifest;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Deployment.Internal.Isolation
{
	// Token: 0x02000681 RID: 1665
	internal class Store
	{
		// Token: 0x17000C94 RID: 3220
		// (get) Token: 0x06004EB9 RID: 20153 RVA: 0x001182AC File Offset: 0x001164AC
		public IStore InternalStore
		{
			get
			{
				return this._pStore;
			}
		}

		// Token: 0x06004EBA RID: 20154 RVA: 0x001182B4 File Offset: 0x001164B4
		public Store(IStore pStore)
		{
			if (pStore == null)
			{
				throw new ArgumentNullException("pStore");
			}
			this._pStore = pStore;
		}

		// Token: 0x06004EBB RID: 20155 RVA: 0x001182D4 File Offset: 0x001164D4
		[SecuritySafeCritical]
		public uint[] Transact(StoreTransactionOperation[] operations)
		{
			if (operations == null || operations.Length == 0)
			{
				throw new ArgumentException("operations");
			}
			uint[] array = new uint[operations.Length];
			int[] rgResults = new int[operations.Length];
			this._pStore.Transact(new IntPtr(operations.Length), operations, array, rgResults);
			return array;
		}

		// Token: 0x06004EBC RID: 20156 RVA: 0x0011831C File Offset: 0x0011651C
		[SecuritySafeCritical]
		public IDefinitionIdentity BindReferenceToAssemblyIdentity(uint Flags, IReferenceIdentity ReferenceIdentity, uint cDeploymentsToIgnore, IDefinitionIdentity[] DefinitionIdentity_DeploymentsToIgnore)
		{
			Guid iid_IDefinitionIdentity = IsolationInterop.IID_IDefinitionIdentity;
			object obj = this._pStore.BindReferenceToAssembly(Flags, ReferenceIdentity, cDeploymentsToIgnore, DefinitionIdentity_DeploymentsToIgnore, ref iid_IDefinitionIdentity);
			return (IDefinitionIdentity)obj;
		}

		// Token: 0x06004EBD RID: 20157 RVA: 0x00118348 File Offset: 0x00116548
		[SecuritySafeCritical]
		public void CalculateDelimiterOfDeploymentsBasedOnQuota(uint dwFlags, uint cDeployments, IDefinitionAppId[] rgpIDefinitionAppId_Deployments, ref StoreApplicationReference InstallerReference, ulong ulonglongQuota, ref uint Delimiter, ref ulong SizeSharedWithExternalDeployment, ref ulong SizeConsumedByInputDeploymentArray)
		{
			IntPtr zero = IntPtr.Zero;
			this._pStore.CalculateDelimiterOfDeploymentsBasedOnQuota(dwFlags, new IntPtr((long)((ulong)cDeployments)), rgpIDefinitionAppId_Deployments, ref InstallerReference, ulonglongQuota, ref zero, ref SizeSharedWithExternalDeployment, ref SizeConsumedByInputDeploymentArray);
			Delimiter = (uint)zero.ToInt64();
		}

		// Token: 0x06004EBE RID: 20158 RVA: 0x00118384 File Offset: 0x00116584
		[SecuritySafeCritical]
		public ICMS BindReferenceToAssemblyManifest(uint Flags, IReferenceIdentity ReferenceIdentity, uint cDeploymentsToIgnore, IDefinitionIdentity[] DefinitionIdentity_DeploymentsToIgnore)
		{
			Guid iid_ICMS = IsolationInterop.IID_ICMS;
			object obj = this._pStore.BindReferenceToAssembly(Flags, ReferenceIdentity, cDeploymentsToIgnore, DefinitionIdentity_DeploymentsToIgnore, ref iid_ICMS);
			return (ICMS)obj;
		}

		// Token: 0x06004EBF RID: 20159 RVA: 0x001183B0 File Offset: 0x001165B0
		[SecuritySafeCritical]
		public ICMS GetAssemblyManifest(uint Flags, IDefinitionIdentity DefinitionIdentity)
		{
			Guid iid_ICMS = IsolationInterop.IID_ICMS;
			object assemblyInformation = this._pStore.GetAssemblyInformation(Flags, DefinitionIdentity, ref iid_ICMS);
			return (ICMS)assemblyInformation;
		}

		// Token: 0x06004EC0 RID: 20160 RVA: 0x001183DC File Offset: 0x001165DC
		[SecuritySafeCritical]
		public IDefinitionIdentity GetAssemblyIdentity(uint Flags, IDefinitionIdentity DefinitionIdentity)
		{
			Guid iid_IDefinitionIdentity = IsolationInterop.IID_IDefinitionIdentity;
			object assemblyInformation = this._pStore.GetAssemblyInformation(Flags, DefinitionIdentity, ref iid_IDefinitionIdentity);
			return (IDefinitionIdentity)assemblyInformation;
		}

		// Token: 0x06004EC1 RID: 20161 RVA: 0x00118405 File Offset: 0x00116605
		public StoreAssemblyEnumeration EnumAssemblies(Store.EnumAssembliesFlags Flags)
		{
			return this.EnumAssemblies(Flags, null);
		}

		// Token: 0x06004EC2 RID: 20162 RVA: 0x00118410 File Offset: 0x00116610
		[SecuritySafeCritical]
		public StoreAssemblyEnumeration EnumAssemblies(Store.EnumAssembliesFlags Flags, IReferenceIdentity refToMatch)
		{
			Guid guidOfType = IsolationInterop.GetGuidOfType(typeof(IEnumSTORE_ASSEMBLY));
			object obj = this._pStore.EnumAssemblies((uint)Flags, refToMatch, ref guidOfType);
			return new StoreAssemblyEnumeration((IEnumSTORE_ASSEMBLY)obj);
		}

		// Token: 0x06004EC3 RID: 20163 RVA: 0x00118448 File Offset: 0x00116648
		[SecuritySafeCritical]
		public StoreAssemblyFileEnumeration EnumFiles(Store.EnumAssemblyFilesFlags Flags, IDefinitionIdentity Assembly)
		{
			Guid guidOfType = IsolationInterop.GetGuidOfType(typeof(IEnumSTORE_ASSEMBLY_FILE));
			object obj = this._pStore.EnumFiles((uint)Flags, Assembly, ref guidOfType);
			return new StoreAssemblyFileEnumeration((IEnumSTORE_ASSEMBLY_FILE)obj);
		}

		// Token: 0x06004EC4 RID: 20164 RVA: 0x00118480 File Offset: 0x00116680
		[SecuritySafeCritical]
		public StoreAssemblyFileEnumeration EnumPrivateFiles(Store.EnumApplicationPrivateFiles Flags, IDefinitionAppId Application, IDefinitionIdentity Assembly)
		{
			Guid guidOfType = IsolationInterop.GetGuidOfType(typeof(IEnumSTORE_ASSEMBLY_FILE));
			object obj = this._pStore.EnumPrivateFiles((uint)Flags, Application, Assembly, ref guidOfType);
			return new StoreAssemblyFileEnumeration((IEnumSTORE_ASSEMBLY_FILE)obj);
		}

		// Token: 0x06004EC5 RID: 20165 RVA: 0x001184BC File Offset: 0x001166BC
		[SecuritySafeCritical]
		public IEnumSTORE_ASSEMBLY_INSTALLATION_REFERENCE EnumInstallationReferences(Store.EnumAssemblyInstallReferenceFlags Flags, IDefinitionIdentity Assembly)
		{
			Guid guidOfType = IsolationInterop.GetGuidOfType(typeof(IEnumSTORE_ASSEMBLY_INSTALLATION_REFERENCE));
			object obj = this._pStore.EnumInstallationReferences((uint)Flags, Assembly, ref guidOfType);
			return (IEnumSTORE_ASSEMBLY_INSTALLATION_REFERENCE)obj;
		}

		// Token: 0x06004EC6 RID: 20166 RVA: 0x001184F0 File Offset: 0x001166F0
		[SecuritySafeCritical]
		public Store.IPathLock LockAssemblyPath(IDefinitionIdentity asm)
		{
			IntPtr c;
			string path = this._pStore.LockAssemblyPath(0U, asm, out c);
			return new Store.AssemblyPathLock(this._pStore, c, path);
		}

		// Token: 0x06004EC7 RID: 20167 RVA: 0x0011851C File Offset: 0x0011671C
		[SecuritySafeCritical]
		public Store.IPathLock LockApplicationPath(IDefinitionAppId app)
		{
			IntPtr c;
			string path = this._pStore.LockApplicationPath(0U, app, out c);
			return new Store.ApplicationPathLock(this._pStore, c, path);
		}

		// Token: 0x06004EC8 RID: 20168 RVA: 0x00118548 File Offset: 0x00116748
		[SecuritySafeCritical]
		public ulong QueryChangeID(IDefinitionIdentity asm)
		{
			return this._pStore.QueryChangeID(asm);
		}

		// Token: 0x06004EC9 RID: 20169 RVA: 0x00118564 File Offset: 0x00116764
		[SecuritySafeCritical]
		public StoreCategoryEnumeration EnumCategories(Store.EnumCategoriesFlags Flags, IReferenceIdentity CategoryMatch)
		{
			Guid guidOfType = IsolationInterop.GetGuidOfType(typeof(IEnumSTORE_CATEGORY));
			object obj = this._pStore.EnumCategories((uint)Flags, CategoryMatch, ref guidOfType);
			return new StoreCategoryEnumeration((IEnumSTORE_CATEGORY)obj);
		}

		// Token: 0x06004ECA RID: 20170 RVA: 0x0011859C File Offset: 0x0011679C
		public StoreSubcategoryEnumeration EnumSubcategories(Store.EnumSubcategoriesFlags Flags, IDefinitionIdentity CategoryMatch)
		{
			return this.EnumSubcategories(Flags, CategoryMatch, null);
		}

		// Token: 0x06004ECB RID: 20171 RVA: 0x001185A8 File Offset: 0x001167A8
		[SecuritySafeCritical]
		public StoreSubcategoryEnumeration EnumSubcategories(Store.EnumSubcategoriesFlags Flags, IDefinitionIdentity Category, string SearchPattern)
		{
			Guid guidOfType = IsolationInterop.GetGuidOfType(typeof(IEnumSTORE_CATEGORY_SUBCATEGORY));
			object obj = this._pStore.EnumSubcategories((uint)Flags, Category, SearchPattern, ref guidOfType);
			return new StoreSubcategoryEnumeration((IEnumSTORE_CATEGORY_SUBCATEGORY)obj);
		}

		// Token: 0x06004ECC RID: 20172 RVA: 0x001185E4 File Offset: 0x001167E4
		[SecuritySafeCritical]
		public StoreCategoryInstanceEnumeration EnumCategoryInstances(Store.EnumCategoryInstancesFlags Flags, IDefinitionIdentity Category, string SubCat)
		{
			Guid guidOfType = IsolationInterop.GetGuidOfType(typeof(IEnumSTORE_CATEGORY_INSTANCE));
			object obj = this._pStore.EnumCategoryInstances((uint)Flags, Category, SubCat, ref guidOfType);
			return new StoreCategoryInstanceEnumeration((IEnumSTORE_CATEGORY_INSTANCE)obj);
		}

		// Token: 0x06004ECD RID: 20173 RVA: 0x00118620 File Offset: 0x00116820
		[SecurityCritical]
		public byte[] GetDeploymentProperty(Store.GetPackagePropertyFlags Flags, IDefinitionAppId Deployment, StoreApplicationReference Reference, Guid PropertySet, string PropertyName)
		{
			BLOB blob = default(BLOB);
			byte[] array = null;
			try
			{
				this._pStore.GetDeploymentProperty((uint)Flags, Deployment, ref Reference, ref PropertySet, PropertyName, out blob);
				array = new byte[blob.Size];
				Marshal.Copy(blob.BlobData, array, 0, (int)blob.Size);
			}
			finally
			{
				blob.Dispose();
			}
			return array;
		}

		// Token: 0x06004ECE RID: 20174 RVA: 0x00118688 File Offset: 0x00116888
		[SecuritySafeCritical]
		public StoreDeploymentMetadataEnumeration EnumInstallerDeployments(Guid InstallerId, string InstallerName, string InstallerMetadata, IReferenceAppId DeploymentFilter)
		{
			StoreApplicationReference storeApplicationReference = new StoreApplicationReference(InstallerId, InstallerName, InstallerMetadata);
			object obj = this._pStore.EnumInstallerDeploymentMetadata(0U, ref storeApplicationReference, DeploymentFilter, ref IsolationInterop.IID_IEnumSTORE_DEPLOYMENT_METADATA);
			return new StoreDeploymentMetadataEnumeration((IEnumSTORE_DEPLOYMENT_METADATA)obj);
		}

		// Token: 0x06004ECF RID: 20175 RVA: 0x001186C4 File Offset: 0x001168C4
		[SecuritySafeCritical]
		public StoreDeploymentMetadataPropertyEnumeration EnumInstallerDeploymentProperties(Guid InstallerId, string InstallerName, string InstallerMetadata, IDefinitionAppId Deployment)
		{
			StoreApplicationReference storeApplicationReference = new StoreApplicationReference(InstallerId, InstallerName, InstallerMetadata);
			object obj = this._pStore.EnumInstallerDeploymentMetadataProperties(0U, ref storeApplicationReference, Deployment, ref IsolationInterop.IID_IEnumSTORE_DEPLOYMENT_METADATA_PROPERTY);
			return new StoreDeploymentMetadataPropertyEnumeration((IEnumSTORE_DEPLOYMENT_METADATA_PROPERTY)obj);
		}

		// Token: 0x040021AC RID: 8620
		private IStore _pStore;

		// Token: 0x02000C1D RID: 3101
		[Flags]
		public enum EnumAssembliesFlags
		{
			// Token: 0x0400369E RID: 13982
			Nothing = 0,
			// Token: 0x0400369F RID: 13983
			VisibleOnly = 1,
			// Token: 0x040036A0 RID: 13984
			MatchServicing = 2,
			// Token: 0x040036A1 RID: 13985
			ForceLibrarySemantics = 4
		}

		// Token: 0x02000C1E RID: 3102
		[Flags]
		public enum EnumAssemblyFilesFlags
		{
			// Token: 0x040036A3 RID: 13987
			Nothing = 0,
			// Token: 0x040036A4 RID: 13988
			IncludeInstalled = 1,
			// Token: 0x040036A5 RID: 13989
			IncludeMissing = 2
		}

		// Token: 0x02000C1F RID: 3103
		[Flags]
		public enum EnumApplicationPrivateFiles
		{
			// Token: 0x040036A7 RID: 13991
			Nothing = 0,
			// Token: 0x040036A8 RID: 13992
			IncludeInstalled = 1,
			// Token: 0x040036A9 RID: 13993
			IncludeMissing = 2
		}

		// Token: 0x02000C20 RID: 3104
		[Flags]
		public enum EnumAssemblyInstallReferenceFlags
		{
			// Token: 0x040036AB RID: 13995
			Nothing = 0
		}

		// Token: 0x02000C21 RID: 3105
		public interface IPathLock : IDisposable
		{
			// Token: 0x17001334 RID: 4916
			// (get) Token: 0x06006F31 RID: 28465
			string Path { get; }
		}

		// Token: 0x02000C22 RID: 3106
		private class AssemblyPathLock : Store.IPathLock, IDisposable
		{
			// Token: 0x06006F32 RID: 28466 RVA: 0x0017E6CA File Offset: 0x0017C8CA
			public AssemblyPathLock(IStore s, IntPtr c, string path)
			{
				this._pSourceStore = s;
				this._pLockCookie = c;
				this._path = path;
			}

			// Token: 0x06006F33 RID: 28467 RVA: 0x0017E6F2 File Offset: 0x0017C8F2
			[SecuritySafeCritical]
			private void Dispose(bool fDisposing)
			{
				if (fDisposing)
				{
					GC.SuppressFinalize(this);
				}
				if (this._pLockCookie != IntPtr.Zero)
				{
					this._pSourceStore.ReleaseAssemblyPath(this._pLockCookie);
					this._pLockCookie = IntPtr.Zero;
				}
			}

			// Token: 0x06006F34 RID: 28468 RVA: 0x0017E72C File Offset: 0x0017C92C
			~AssemblyPathLock()
			{
				this.Dispose(false);
			}

			// Token: 0x06006F35 RID: 28469 RVA: 0x0017E75C File Offset: 0x0017C95C
			void IDisposable.Dispose()
			{
				this.Dispose(true);
			}

			// Token: 0x17001335 RID: 4917
			// (get) Token: 0x06006F36 RID: 28470 RVA: 0x0017E765 File Offset: 0x0017C965
			public string Path
			{
				get
				{
					return this._path;
				}
			}

			// Token: 0x040036AC RID: 13996
			private IStore _pSourceStore;

			// Token: 0x040036AD RID: 13997
			private IntPtr _pLockCookie = IntPtr.Zero;

			// Token: 0x040036AE RID: 13998
			private string _path;
		}

		// Token: 0x02000C23 RID: 3107
		private class ApplicationPathLock : Store.IPathLock, IDisposable
		{
			// Token: 0x06006F37 RID: 28471 RVA: 0x0017E76D File Offset: 0x0017C96D
			public ApplicationPathLock(IStore s, IntPtr c, string path)
			{
				this._pSourceStore = s;
				this._pLockCookie = c;
				this._path = path;
			}

			// Token: 0x06006F38 RID: 28472 RVA: 0x0017E795 File Offset: 0x0017C995
			[SecuritySafeCritical]
			private void Dispose(bool fDisposing)
			{
				if (fDisposing)
				{
					GC.SuppressFinalize(this);
				}
				if (this._pLockCookie != IntPtr.Zero)
				{
					this._pSourceStore.ReleaseApplicationPath(this._pLockCookie);
					this._pLockCookie = IntPtr.Zero;
				}
			}

			// Token: 0x06006F39 RID: 28473 RVA: 0x0017E7D0 File Offset: 0x0017C9D0
			~ApplicationPathLock()
			{
				this.Dispose(false);
			}

			// Token: 0x06006F3A RID: 28474 RVA: 0x0017E800 File Offset: 0x0017CA00
			void IDisposable.Dispose()
			{
				this.Dispose(true);
			}

			// Token: 0x17001336 RID: 4918
			// (get) Token: 0x06006F3B RID: 28475 RVA: 0x0017E809 File Offset: 0x0017CA09
			public string Path
			{
				get
				{
					return this._path;
				}
			}

			// Token: 0x040036AF RID: 13999
			private IStore _pSourceStore;

			// Token: 0x040036B0 RID: 14000
			private IntPtr _pLockCookie = IntPtr.Zero;

			// Token: 0x040036B1 RID: 14001
			private string _path;
		}

		// Token: 0x02000C24 RID: 3108
		[Flags]
		public enum EnumCategoriesFlags
		{
			// Token: 0x040036B3 RID: 14003
			Nothing = 0
		}

		// Token: 0x02000C25 RID: 3109
		[Flags]
		public enum EnumSubcategoriesFlags
		{
			// Token: 0x040036B5 RID: 14005
			Nothing = 0
		}

		// Token: 0x02000C26 RID: 3110
		[Flags]
		public enum EnumCategoryInstancesFlags
		{
			// Token: 0x040036B7 RID: 14007
			Nothing = 0
		}

		// Token: 0x02000C27 RID: 3111
		[Flags]
		public enum GetPackagePropertyFlags
		{
			// Token: 0x040036B9 RID: 14009
			Nothing = 0
		}
	}
}
