using System;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200076B RID: 1899
	[Serializable]
	internal sealed class IntSizedArray : ICloneable
	{
		// Token: 0x06005324 RID: 21284 RVA: 0x00124614 File Offset: 0x00122814
		public IntSizedArray()
		{
		}

		// Token: 0x06005325 RID: 21285 RVA: 0x00124638 File Offset: 0x00122838
		private IntSizedArray(IntSizedArray sizedArray)
		{
			this.objects = new int[sizedArray.objects.Length];
			sizedArray.objects.CopyTo(this.objects, 0);
			this.negObjects = new int[sizedArray.negObjects.Length];
			sizedArray.negObjects.CopyTo(this.negObjects, 0);
		}

		// Token: 0x06005326 RID: 21286 RVA: 0x001246AE File Offset: 0x001228AE
		public object Clone()
		{
			return new IntSizedArray(this);
		}

		// Token: 0x17000DC2 RID: 3522
		internal int this[int index]
		{
			get
			{
				if (index < 0)
				{
					if (-index > this.negObjects.Length - 1)
					{
						return 0;
					}
					return this.negObjects[-index];
				}
				else
				{
					if (index > this.objects.Length - 1)
					{
						return 0;
					}
					return this.objects[index];
				}
			}
			set
			{
				if (index < 0)
				{
					if (-index > this.negObjects.Length - 1)
					{
						this.IncreaseCapacity(index);
					}
					this.negObjects[-index] = value;
					return;
				}
				if (index > this.objects.Length - 1)
				{
					this.IncreaseCapacity(index);
				}
				this.objects[index] = value;
			}
		}

		// Token: 0x06005329 RID: 21289 RVA: 0x00124740 File Offset: 0x00122940
		internal void IncreaseCapacity(int index)
		{
			try
			{
				if (index < 0)
				{
					int num = Math.Max(this.negObjects.Length * 2, -index + 1);
					int[] destinationArray = new int[num];
					Array.Copy(this.negObjects, 0, destinationArray, 0, this.negObjects.Length);
					this.negObjects = destinationArray;
				}
				else
				{
					int num2 = Math.Max(this.objects.Length * 2, index + 1);
					int[] destinationArray2 = new int[num2];
					Array.Copy(this.objects, 0, destinationArray2, 0, this.objects.Length);
					this.objects = destinationArray2;
				}
			}
			catch (Exception)
			{
				throw new SerializationException(Environment.GetResourceString("Serialization_CorruptedStream"));
			}
		}

		// Token: 0x04002599 RID: 9625
		internal int[] objects = new int[16];

		// Token: 0x0400259A RID: 9626
		internal int[] negObjects = new int[4];
	}
}
