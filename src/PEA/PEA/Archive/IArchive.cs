using Pea.Entity;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Pea.Archive
{
    public interface IArchive : IReadOnlyList<EntityBase>
    {
        bool TryMerge(EntityBase entity);
        ReadOnlyCollection<EntityBase> Snapshot();
    }
}
