using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;

namespace System.Resources
{
	// Token: 0x02000360 RID: 864
	internal interface IResourceGroveler
	{
		// Token: 0x06002BC4 RID: 11204
		ResourceSet GrovelForResourceSet(CultureInfo culture, Dictionary<string, ResourceSet> localResourceSets, bool tryParents, bool createIfNotExists, ref StackCrawlMark stackMark);

		// Token: 0x06002BC5 RID: 11205
		bool HasNeutralResources(CultureInfo culture, string defaultResName);
	}
}
