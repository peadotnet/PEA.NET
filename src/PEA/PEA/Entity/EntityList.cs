using System.Collections.Generic;

namespace Pea.Entity
{
	public class EntityList : IEntityList
	{
		private IList<EntityBase> Entities { get; set; }
		public int Count => Entities.Count;
		public EntityBase this[int index]
		{
			get
			{
				return Entities[index];
			}
		}

		public EntityList(int count)
		{
			Entities = new List<EntityBase>(count);
		}

		public EntityList(ICollection<EntityBase> entities)
		{
			var entityList = new List<EntityBase>(entities.Count);
			entityList.AddRange(entities);
            Entities = entityList;
		}

		public void AddRange(IList<EntityBase> entities)
		{
			for (int i = 0; i < entities.Count; i++)
			{
				Add(entities[i]);
			}
		}

		public void AddRange(EntityList entities)
		{
			AddRange(entities.Entities);
		}

		public void Add(EntityBase entity)
		{
			Entities.Add(entity);
		}

		public void RemoveAt(int index)
		{
			var lastIndex = Entities.Count - 1;
			var lastEntity = Entities[lastIndex];
            Entities[index] = lastEntity;
			Entities.RemoveAt(lastIndex);
		}

		public IEnumerator<EntityBase> GetEnumerator()
		{
			return Entities.GetEnumerator();
		}

        public void Replace(int indexToReplace, EntityBase newEntity)
        {
            Entities[indexToReplace] = newEntity;
        }
    }
}
