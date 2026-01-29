using System;
using System.Collections.Generic;

namespace System.Diagnostics.Tracing
{
	// Token: 0x0200041D RID: 1053
	internal sealed class InvokeTypeInfo<ContainerType> : TraceLoggingTypeInfo<!0>
	{
		// Token: 0x0600351D RID: 13597 RVA: 0x000CE218 File Offset: 0x000CC418
		public InvokeTypeInfo(TypeAnalysis typeAnalysis) : base(typeAnalysis.name, typeAnalysis.level, typeAnalysis.opcode, typeAnalysis.keywords, typeAnalysis.tags)
		{
			if (typeAnalysis.properties.Length != 0)
			{
				this.properties = typeAnalysis.properties;
				this.accessors = new PropertyAccessor<!0>[this.properties.Length];
				for (int i = 0; i < this.accessors.Length; i++)
				{
					this.accessors[i] = PropertyAccessor<!0>.Create(this.properties[i]);
				}
			}
		}

		// Token: 0x0600351E RID: 13598 RVA: 0x000CE29C File Offset: 0x000CC49C
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			TraceLoggingMetadataCollector traceLoggingMetadataCollector = collector.AddGroup(name);
			if (this.properties != null)
			{
				foreach (PropertyAnalysis propertyAnalysis in this.properties)
				{
					EventFieldFormat format2 = EventFieldFormat.Default;
					EventFieldAttribute fieldAttribute = propertyAnalysis.fieldAttribute;
					if (fieldAttribute != null)
					{
						traceLoggingMetadataCollector.Tags = fieldAttribute.Tags;
						format2 = fieldAttribute.Format;
					}
					propertyAnalysis.typeInfo.WriteMetadata(traceLoggingMetadataCollector, propertyAnalysis.name, format2);
				}
			}
		}

		// Token: 0x0600351F RID: 13599 RVA: 0x000CE30C File Offset: 0x000CC50C
		public override void WriteData(TraceLoggingDataCollector collector, ref ContainerType value)
		{
			if (this.accessors != null)
			{
				foreach (PropertyAccessor<ContainerType> propertyAccessor in this.accessors)
				{
					propertyAccessor.Write(collector, ref value);
				}
			}
		}

		// Token: 0x06003520 RID: 13600 RVA: 0x000CE344 File Offset: 0x000CC544
		public override object GetData(object value)
		{
			if (this.properties != null)
			{
				List<string> list = new List<string>();
				List<object> list2 = new List<object>();
				for (int i = 0; i < this.properties.Length; i++)
				{
					object data = this.accessors[i].GetData((!0)((object)value));
					list.Add(this.properties[i].name);
					list2.Add(this.properties[i].typeInfo.GetData(data));
				}
				return new EventPayload(list, list2);
			}
			return null;
		}

		// Token: 0x06003521 RID: 13601 RVA: 0x000CE3C4 File Offset: 0x000CC5C4
		public override void WriteObjectData(TraceLoggingDataCollector collector, object valueObj)
		{
			if (this.accessors != null)
			{
				ContainerType containerType = (valueObj == null) ? default(!0) : ((!0)((object)valueObj));
				this.WriteData(collector, ref containerType);
			}
		}

		// Token: 0x0400178E RID: 6030
		private readonly PropertyAnalysis[] properties;

		// Token: 0x0400178F RID: 6031
		private readonly PropertyAccessor<ContainerType>[] accessors;
	}
}
