using Pea.Entity;
using Pea.Fitness;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Pea.Archive.Implementation
{
    internal sealed class UnboundedArchive : IArchive
    {
        private IFitnessComparer _comparer;

        private List<EntityBase> _entities;

        public EntityBase this[int index] => _entities[index];

        public int Count => _entities.Count;

        public UnboundedArchive(IFitnessComparer comparer)
        {
            _comparer = comparer;
            _entities = new List<EntityBase>();
        }

        public ReadOnlyCollection<EntityBase> Snapshot()
        {
            return new ReadOnlyCollection<EntityBase>(_entities.ToArray());
        }

        //TODO: iteration parameter => LastChangedIteration
        public bool TryMerge(EntityBase entity)
        {
            bool hasToBeAdded = true;

            for (int i = _entities.Count - 1; i >= 0; i--)
            {
                if (_comparer.AreEquivalent(_entities[i].FitnessValues, entity.FitnessValues))
                {
                    hasToBeAdded = false;
                    break;
                }

                var compareResult = _comparer.Compare(_entities[i], entity);
                if (compareResult == -1)
                {
                    hasToBeAdded = false;
                    break;
                }
                else if (compareResult == 1)
                {
                    _entities.RemoveAt(i);
                }
            }

            if (hasToBeAdded)
            {
                _entities.Add(entity);
            }

            return hasToBeAdded;
        }

        public IEnumerator<EntityBase> GetEnumerator()
        {
            return _entities.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
